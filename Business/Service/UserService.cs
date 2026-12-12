
using Business.FormModel;
using Database.Context;
using Database.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Business.Service
{
    public class UserService
    {
        private readonly JobPortalContext jobPortalContext = new();

        private readonly PasswordHasher<User> passwordHasher = new();

        // Registration
        public Result Registration(UserForm user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.FullName))
                    return new Result(false, "Name is required!");

                if (string.IsNullOrWhiteSpace(user.Email))
                    return new Result(false, "Email is required!");

                if (string.IsNullOrWhiteSpace(user.Password))
                    return new Result(false, "Password is required!");

                string email = user.Email.Trim().ToLowerInvariant();

                string emailPattern = email.Replace("!", "!!")
                                            .Replace("%", "!%")
                                            .Replace("_", "!_");

                if (jobPortalContext.Users.Any(
                    x => EF.Functions.ILike(x.UserEmail, emailPattern, "!")))
                    return new Result(false, "Email already registered!");

                // 1 = Admin, 2 = Employee, 3 = JobSeeker
                int roleId = user.RoleId == 0 ? 3 : user.RoleId;

                if (roleId != 2 && roleId != 3)
                    return new Result(false, "Invalid registration role!");

                if (!jobPortalContext.Roles.Any(
                    x => x.RoleId == roleId && x.IsActive))
                    return new Result(false, "Role not found or inactive!");

                User userInfo = new()
                {
                    UserName = user.FullName.Trim(),
                    UserEmail = email,
                    RoleId = roleId,
                    IsActive = true,
                    CreatedBy = user.CreatedBy,
                    UpdatedBy = user.UpdatedBy,
                    UpdatedDate = DateTime.UtcNow
                };

                userInfo.PasswordHash = passwordHasher.HashPassword(
                    userInfo, user.Password);

                jobPortalContext.Users.Add(userInfo);

                var data = new
                {
                    userInfo.UserId,
                    userInfo.UserName,
                    userInfo.UserEmail,
                    userInfo.RoleId,
                    userInfo.IsActive
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Registered Successfully!",
                    null,
                    data);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Login
        public Result Login(UserLoginForm user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.Email) ||
                    string.IsNullOrWhiteSpace(user.Password))
                    return new Result(false, "Email and Password are required!");

                string email = user.Email.Trim().ToLowerInvariant();

                string emailPattern = email.Replace("!", "!!")
                                            .Replace("%", "!%")
                                            .Replace("_", "!_");

                User? userInfo = jobPortalContext.Users.FirstOrDefault(
                    x => EF.Functions.ILike(x.UserEmail, emailPattern, "!"));

                if (userInfo == null)
                    return new Result(false, "Register First!");

                if (!userInfo.IsActive)
                    return new Result(false, "Your account is inactive!");

                if (string.IsNullOrWhiteSpace(userInfo.PasswordHash))
                    return new Result(false, "Password not configured!");

                var result = passwordHasher.VerifyHashedPassword(
                    userInfo,
                    userInfo.PasswordHash,
                    user.Password);

                if (result == PasswordVerificationResult.Failed)
                    return new Result(false, "Incorrect Password!");

                if (result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    userInfo.PasswordHash = passwordHasher.HashPassword(
                        userInfo, user.Password);

                    jobPortalContext.SaveChanges();
                }

                var data = new
                {
                    userInfo.UserId,
                    userInfo.UserName,
                    userInfo.UserEmail,
                    userInfo.RoleId,
                    userInfo.IsActive
                };

                return new Result(true, "Login Successfully!", data);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Update
        public Result Update(UserForm user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.UserId))
                    return new Result(false, "User ID is required!");

                User? userInfo = jobPortalContext.Users.FirstOrDefault(
                    x => x.UserId == user.UserId);

                if (userInfo == null)
                    return new Result(false, "User not found!");

                if (string.IsNullOrWhiteSpace(user.FullName) ||
                    string.IsNullOrWhiteSpace(user.Email))
                    return new Result(false, "Name and Email are required!");

                string email = user.Email.Trim().ToLowerInvariant();

                string emailPattern = email.Replace("!", "!!")
                                            .Replace("%", "!%")
                                            .Replace("_", "!_");

                if (jobPortalContext.Users.Any(
                    x => EF.Functions.ILike(x.UserEmail, emailPattern, "!") &&
                         x.UserId != user.UserId))
                    return new Result(false, "Email already registered!");

                userInfo.UserName = user.FullName.Trim();
                userInfo.UserEmail = email;
                userInfo.UpdatedBy = user.UpdatedBy;
                userInfo.UpdatedDate = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(user.Password))
                {
                    userInfo.PasswordHash = passwordHasher.HashPassword(
                        userInfo, user.Password);
                }

                var data = new
                {
                    userInfo.UserId,
                    userInfo.UserName,
                    userInfo.UserEmail,
                    userInfo.RoleId,
                    userInfo.IsActive
                };

                return Result.DBCommit(
                    jobPortalContext,
                    "Updated Successfully!",
                    null,
                    data);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // List
        public Result List()
        {
            try
            {
                var users = jobPortalContext.Users
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.UserId,
                        x.UserName,
                        x.UserEmail,
                        x.RoleId,
                        x.IsActive
                    })
                    .ToList();

                return new Result(true, "Success", users);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        // Single
        public Result Single(string Id)
        {
            try
            {
                var user = jobPortalContext.Users
                    .AsNoTracking()
                    .Where(x => x.UserId == Id)
                    .Select(x => new
                    {
                        x.UserId,
                        x.UserName,
                        x.UserEmail,
                        x.RoleId,
                        x.IsActive
                    })
                    .FirstOrDefault();

                if (user == null)
                    return new Result(false, "User not found!");

                return new Result(true, "Success", user);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
