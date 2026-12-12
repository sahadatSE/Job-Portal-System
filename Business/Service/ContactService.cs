
using System.ComponentModel.DataAnnotations;
using Database.Context;
using Database.Model;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class ContactService
    {
        private readonly JobPortalContext jobPortalContext = new();

        // Allowed Status
        private static readonly string[] AllowedStatuses =
        [
            "New",
            "Read",
            "Replied",
            "Closed"
        ];

        // Send Contact Message
        public Result SendMessage(Contact contact)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contact.Name))
                    return new Result(false, "Name is required!");

                if (string.IsNullOrWhiteSpace(contact.Email))
                    return new Result(false, "Email is required!");

                if (!new EmailAddressAttribute().IsValid(contact.Email))
                    return new Result(false, "Invalid email address!");

                if (string.IsNullOrWhiteSpace(contact.Subject))
                    return new Result(false, "Subject is required!");

                if (string.IsNullOrWhiteSpace(contact.Message))
                    return new Result(false, "Message is required!");

                // Create Contact
                Contact contactInfo = new()
                {
                    ContactId = Guid.NewGuid().ToString(),

                    Name = contact.Name.Trim(),

                    Email = contact.Email.Trim(),

                    Subject = contact.Subject.Trim(),

                    Message = contact.Message.Trim(),

                    Status = "New"
                };

                jobPortalContext.Contacts.Add(contactInfo);

                var data = new
                {
                    contactInfo.ContactId,
                    contactInfo.Name,
                    contactInfo.Email,
                    contactInfo.Subject,
                    contactInfo.Status
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Message Sent Successfully!",
                    null,
                    data
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Contact Message List
        public Result List()
        {
            try
            {
                var contacts = jobPortalContext.Contacts
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.ContactId,
                        x.Name,
                        x.Email,
                        x.Subject,
                        x.Message,
                        x.Status
                    })
                    .ToList();

                return new Result(true, "Success", contacts);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single Contact Message
        public Result Single(string Id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return new Result(false, "Contact ID is required!");

                var contact = jobPortalContext.Contacts
                    .AsNoTracking()
                    .Where(x => x.ContactId == Id)
                    .Select(x => new
                    {
                        x.ContactId,
                        x.Name,
                        x.Email,
                        x.Subject,
                        x.Message,
                        x.Status
                    })
                    .FirstOrDefault();

                if (contact == null)
                    return new Result(false, "Contact message not found!");

                return new Result(true, "Success", contact);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update Contact Status
        public Result UpdateStatus(string contactId, string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contactId))
                    return new Result(false, "Contact ID is required!");

                if (string.IsNullOrWhiteSpace(status))
                    return new Result(false, "Status is required!");

                string? selectedStatus = AllowedStatuses.FirstOrDefault(
                    x => x.Equals(
                        status.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (selectedStatus == null)
                    return new Result(false, "Invalid contact status!");

                Contact? contact = jobPortalContext.Contacts
                    .FirstOrDefault(x => x.ContactId == contactId);

                if (contact == null)
                    return new Result(false, "Contact message not found!");

                contact.Status = selectedStatus;

                return Result.DBCommit(
                    jobPortalContext,
                    "Contact Status Updated Successfully!",
                    null,
                    contact.ContactId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Delete Contact Message
        public Result Delete(string contactId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contactId))
                    return new Result(false, "Contact ID is required!");

                Contact? contact = jobPortalContext.Contacts
                    .FirstOrDefault(x => x.ContactId == contactId);

                if (contact == null)
                    return new Result(false, "Contact message not found!");

                jobPortalContext.Contacts.Remove(contact);

                return Result.DBCommit(
                    jobPortalContext,
                    "Contact Message Deleted Successfully!",
                    null,
                    contact.ContactId
                );
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
