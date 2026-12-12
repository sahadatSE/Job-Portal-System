
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Business.Service
{
    public class PaymentService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        private readonly JobPortalContext jobPortalContext = new();

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private string BaseUrl
        {
            get
            {
                bool sandbox = !bool.TryParse(
                    configuration["SSLCommerz:UseSandbox"],
                    out bool value
                ) || value;

                return sandbox
                    ? "https://sandbox.sslcommerz.com"
                    : "https://securepay.sslcommerz.com";
            }
        }

        private string GetSetting(string key)
        {
            return configuration[$"SSLCommerz:{key}"]
                ?? string.Empty;
        }

        // Initiate Payment
        public async Task<Result> InitiatePayment(
            string subscriptionId,
            string userId,
            string customerCity,
            string customerPostcode)
        {
            Payment? payment = null;

            try
            {
                if (string.IsNullOrWhiteSpace(subscriptionId))
                    return new Result(false, "Subscription ID is required!");

                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                if (string.IsNullOrWhiteSpace(customerCity))
                    return new Result(false, "Customer city is required!");

                if (string.IsNullOrWhiteSpace(customerPostcode))
                    return new Result(false, "Postcode is required!");

                string storeId = GetSetting("StoreId");
                string storePassword = GetSetting("StorePassword");

                if (string.IsNullOrWhiteSpace(storeId) ||
                    string.IsNullOrWhiteSpace(storePassword))
                    return new Result(false, "SSLCommerz credentials are missing!");

                string successUrl = GetSetting("SuccessUrl");
                string failUrl = GetSetting("FailUrl");
                string cancelUrl = GetSetting("CancelUrl");
                string ipnUrl = GetSetting("IpnUrl");

                if (string.IsNullOrWhiteSpace(successUrl) ||
                    string.IsNullOrWhiteSpace(failUrl) ||
                    string.IsNullOrWhiteSpace(cancelUrl) ||
                    string.IsNullOrWhiteSpace(ipnUrl))
                    return new Result(false, "Payment callback URLs are missing!");

                // Check Subscription
                Subscription? subscription = jobPortalContext.Subscriptions
                    .Include(x => x.SubscriptionPlan)
                    .FirstOrDefault(
                        x => x.SubscriptionId == subscriptionId &&
                             x.UserId == userId
                    );

                if (subscription == null)
                    return new Result(false, "Subscription not found!");

                if (subscription.Status != "Pending")
                    return new Result(false, "Subscription is not pending!");

                if (subscription.SubscriptionPlan == null ||
                    !subscription.SubscriptionPlan.IsActive)
                    return new Result(false, "Subscription plan is unavailable!");

                decimal amount = subscription.SubscriptionPlan.Price;

                if (amount < 10 || amount > 500000)
                    return new Result(false, "Invalid payment amount!");

                // Check User
                User? user = jobPortalContext.Users.FirstOrDefault(
                    x => x.UserId == userId && x.IsActive
                );

                if (user == null)
                    return new Result(false, "User not found or inactive!");

                // Check Profile
                Profile? profile = jobPortalContext.Profiles
                    .FirstOrDefault(x => x.UserId == userId);

                if (profile == null)
                    return new Result(false, "Complete your profile first!");

                string address = profile.PresentAddress
                    ?? profile.PermanentAddress
                    ?? string.Empty;

                if (string.IsNullOrWhiteSpace(address) ||
                    string.IsNullOrWhiteSpace(profile.Phone))
                    return new Result(false, "Complete your address and phone number!");

                // Check Existing Payment
                payment = jobPortalContext.Payments.FirstOrDefault(
                    x => x.SubscriptionId == subscriptionId
                );

                if (payment != null)
                {
                    if (payment.PaymentStatus == "Paid")
                        return new Result(false, "Subscription already paid!");

                    if (payment.PaymentStatus == "Pending" ||
                        payment.PaymentStatus == "OnHold")
                        return new Result(false, "A payment is already pending!");

                    // Allow retry after failed or cancelled payment
                    payment.TransactionId =
                        "JPS" + Guid.NewGuid().ToString("N")[..27];

                    payment.Amount = amount;
                    payment.PaymentStatus = "Pending";
                    payment.PaymentMethod = null;
                    payment.PaymentSender = null;
                    payment.PaymentReference = null;
                    payment.PaidAt = null;
                    payment.VerifiedBy = null;
                    payment.VerifiedAt = null;
                }
                else
                {
                    payment = new Payment
                    {
                        PaymentId = Guid.NewGuid().ToString(),

                        TransactionId =
                            "JPS" + Guid.NewGuid().ToString("N")[..27],

                        Amount = amount,

                        PaymentStatus = "Pending",

                        SubscriptionId = subscriptionId
                    };

                    jobPortalContext.Payments.Add(payment);
                }

                // Save Payment Before Gateway Request
                jobPortalContext.SaveChanges();

                // SSLCommerz Request
                var postData = new Dictionary<string, string>
                {
                    ["store_id"] = storeId,
                    ["store_passwd"] = storePassword,

                    ["total_amount"] = amount.ToString(
                        "0.00",
                        CultureInfo.InvariantCulture
                    ),

                    ["currency"] = "BDT",

                    ["tran_id"] = payment.TransactionId,

                    ["success_url"] = successUrl,
                    ["fail_url"] = failUrl,
                    ["cancel_url"] = cancelUrl,
                    ["ipn_url"] = ipnUrl,

                    ["product_name"] =
                        subscription.SubscriptionPlan.PlanName,

                    ["product_category"] = "subscription",
                    ["product_profile"] = "non-physical-goods",
                    ["shipping_method"] = "NO",

                    ["cus_name"] = profile.FullName,
                    ["cus_email"] = user.UserEmail,

                    ["cus_add1"] = address.Length > 50
                        ? address[..50]
                        : address,

                    ["cus_city"] = customerCity,
                    ["cus_postcode"] = customerPostcode,
                    ["cus_country"] = "Bangladesh",
                    ["cus_phone"] = profile.Phone
                };

                using var content = new FormUrlEncodedContent(postData);

                using HttpResponseMessage response = await httpClient.PostAsync(
                    $"{BaseUrl}/gwprocess/v4/api.php",
                    content
                );

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("SSLCommerz connection failed!");

                SessionResponse? gateway =
                    JsonSerializer.Deserialize<SessionResponse>(
                        responseText,
                        jsonOptions
                    );

                if (gateway == null ||
                    gateway.Status != "SUCCESS" ||
                    string.IsNullOrWhiteSpace(gateway.GatewayPageURL))
                {
                    payment.PaymentStatus = "Failed";
                    jobPortalContext.SaveChanges();

                    return new Result(
                        false,
                        gateway?.FailedReason ?? "Payment session creation failed!"
                    );
                }

                return new Result(
                    true,
                    "Payment session created successfully!",
                    new
                    {
                        payment.PaymentId,
                        payment.TransactionId,
                        gateway.GatewayPageURL
                    }
                );
            }
            catch (Exception ex)
            {
                if (payment != null &&
                    payment.PaymentStatus == "Pending")
                {
                    payment.PaymentStatus = "Failed";
                    jobPortalContext.SaveChanges();
                }

                return new Result(false, ex.Message);
            }
        }

        // Validate Payment
        public async Task<Result> ValidatePayment(
            string transactionId,
            string validationId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(transactionId) ||
                    string.IsNullOrWhiteSpace(validationId))
                    return new Result(false, "Invalid transaction information!");

                Payment? payment = jobPortalContext.Payments
                    .Include(x => x.Subscription)
                    .ThenInclude(x => x!.SubscriptionPlan)
                    .FirstOrDefault(
                        x => x.TransactionId == transactionId
                    );

                if (payment == null)
                    return new Result(false, "Payment not found!");

                if (payment.PaymentStatus == "Paid")
                    return new Result(true, "Payment already completed!");

                if (payment.PaymentStatus != "Pending")
                    return new Result(false, "Payment is not pending!");

                string storeId = GetSetting("StoreId");
                string storePassword = GetSetting("StorePassword");

                string validationUrl =
                    $"{BaseUrl}/validator/api/validationserverAPI.php" +
                    $"?val_id={Uri.EscapeDataString(validationId)}" +
                    $"&store_id={Uri.EscapeDataString(storeId)}" +
                    $"&store_passwd={Uri.EscapeDataString(storePassword)}" +
                    "&format=json";

                using HttpResponseMessage response =
                    await httpClient.GetAsync(validationUrl);

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return new Result(false, "Payment validation failed!");

                ValidationResponse? gateway =
                    JsonSerializer.Deserialize<ValidationResponse>(
                        responseText,
                        jsonOptions
                    );

                if (gateway == null ||
                    (gateway.Status != "VALID" &&
                     gateway.Status != "VALIDATED"))
                    return new Result(false, "SSLCommerz payment is not valid!");

                // Verify Transaction ID
                if (gateway.TransactionId != payment.TransactionId)
                    return new Result(false, "Transaction ID mismatch!");

                // Verify Validation ID
                if (gateway.ValidationId != validationId)
                    return new Result(false, "Validation ID mismatch!");

                // Verify Amount
                if (!decimal.TryParse(
                    gateway.Amount,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal gatewayAmount) ||
                    gatewayAmount != payment.Amount)
                    return new Result(false, "Payment amount mismatch!");

                // Verify Currency
                if (gateway.CurrencyType != "BDT")
                    return new Result(false, "Payment currency mismatch!");

                // Risk Check
                if (gateway.RiskLevel == "1")
                {
                    payment.PaymentStatus = "OnHold";
                    payment.PaymentReference = validationId;

                    jobPortalContext.SaveChanges();

                    return new Result(
                        true,
                        "Payment received but held for SSLCommerz risk verification."
                    );
                }

                Subscription? subscription = payment.Subscription;

                if (subscription == null ||
                    subscription.SubscriptionPlan == null)
                    return new Result(false, "Subscription information not found!");

                int durationDays =
                    subscription.SubscriptionPlan.DurationDays;

                if (durationDays <= 0)
                    return new Result(false, "Invalid subscription duration!");

                // Automatic Payment Confirmation
                DateTime now = DateTime.UtcNow;

                payment.PaymentStatus = "Paid";
                payment.PaymentReference = validationId;
                payment.PaymentMethod = gateway.CardType;
                payment.PaymentSender = gateway.CardNo;
                payment.PaidAt = now;

                // Automatic Subscription Activation
                subscription.StartDate = now;
                subscription.EndDate = now.AddDays(durationDays);
                subscription.Status = "Active";

                subscription.JobPostUsed = 0;
                subscription.AiMatchUsed = 0;
                subscription.AiEvaluationUsed = 0;

                subscription.LastUsageReset = now;

                jobPortalContext.SaveChanges();

                return new Result(
                    true,
                    "Payment Successful! Subscription Activated!",
                    new
                    {
                        payment.PaymentId,
                        payment.TransactionId,
                        payment.Amount,
                        payment.PaymentStatus,
                        subscription.SubscriptionId,
                        subscription.StartDate,
                        subscription.EndDate,
                        subscription.Status
                    }
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Handle IPN Notification
        public async Task<Result> HandleIpn(
            string transactionId,
            string validationId,
            string status)
        {
            try
            {
                if (status == "VALID")
                {
                    return await ValidatePayment(
                        transactionId,
                        validationId
                    );
                }

                if (status == "FAILED")
                    return MarkUnsuccessful(transactionId, "Failed");

                if (status == "CANCELLED")
                    return MarkUnsuccessful(transactionId, "Cancelled");

                return new Result(false, "Unknown payment status!");
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Mark Failed or Cancelled
        public Result MarkUnsuccessful(
            string transactionId,
            string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(transactionId))
                    return new Result(false, "Transaction ID is required!");

                if (status != "Failed" && status != "Cancelled")
                    return new Result(false, "Invalid payment status!");

                Payment? payment = jobPortalContext.Payments
                    .FirstOrDefault(
                        x => x.TransactionId == transactionId
                    );

                if (payment == null)
                    return new Result(false, "Payment not found!");

                if (payment.PaymentStatus == "Paid")
                    return new Result(true, "Payment already completed!");

                if (payment.PaymentStatus != "Pending")
                    return new Result(false, "Payment already processed!");

                payment.PaymentStatus = status;

                return Result.DBCommit(
                    jobPortalContext,
                    "Payment status updated!",
                    null,
                    payment.PaymentId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Payment List (Admin)
        public Result List()
        {
            try
            {
                var payments = jobPortalContext.Payments
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.PaymentId,
                        x.TransactionId,
                        x.Amount,
                        x.PaymentMethod,
                        x.PaymentStatus,
                        x.PaidAt,
                        x.SubscriptionId,
                        x.Subscription!.User!.UserName,
                        x.Subscription!.User!.UserEmail,
                        x.Subscription!.SubscriptionPlan!.PlanName
                    })
                    .ToList();

                return new Result(true, "Success", payments);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Payment
        public Result Single(string paymentId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentId) ||
                    string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "Payment ID and User ID are required!");

                var payment = jobPortalContext.Payments
                    .AsNoTracking()
                    .Where(x =>
                        x.PaymentId == paymentId &&
                        x.Subscription!.UserId == userId
                    )
                    .Select(x => new
                    {
                        x.PaymentId,
                        x.TransactionId,
                        x.Amount,
                        x.PaymentMethod,
                        x.PaymentStatus,
                        x.PaidAt,
                        x.Subscription!.SubscriptionPlan!.PlanName
                    })
                    .FirstOrDefault();

                if (payment == null)
                    return new Result(false, "Payment not found!");

                return new Result(true, "Success", payment);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // User Payment History
        public Result MyPayments(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new Result(false, "User ID is required!");

                var payments = jobPortalContext.Payments
                    .AsNoTracking()
                    .Where(x => x.Subscription!.UserId == userId)
                    .Select(x => new
                    {
                        x.PaymentId,
                        x.TransactionId,
                        x.Amount,
                        x.PaymentMethod,
                        x.PaymentStatus,
                        x.PaidAt,
                        x.Subscription!.SubscriptionPlan!.PlanName
                    })
                    .ToList();

                return new Result(true, "Success", payments);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // SSLCommerz Session Response
        private class SessionResponse
        {
            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("GatewayPageURL")]
            public string? GatewayPageURL { get; set; }

            [JsonPropertyName("failedreason")]
            public string? FailedReason { get; set; }
        }

        // SSLCommerz Validation Response
        private class ValidationResponse
        {
            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("tran_id")]
            public string? TransactionId { get; set; }

            [JsonPropertyName("val_id")]
            public string? ValidationId { get; set; }

            [JsonPropertyName("amount")]
            public string? Amount { get; set; }

            [JsonPropertyName("currency_type")]
            public string? CurrencyType { get; set; }

            [JsonPropertyName("risk_level")]
            public string? RiskLevel { get; set; }

            [JsonPropertyName("card_type")]
            public string? CardType { get; set; }

            [JsonPropertyName("card_no")]
            public string? CardNo { get; set; }
        }
    }
}
