
using Database.Context;
using Database.Model;

namespace Business.Service
{
    public class RoleService
    {
        private readonly JobPortalContext jobPortalContext = new();
        public Result Add(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
                return new Result(false, "Role name is required!");

            if (jobPortalContext.Roles.Any(x => x.RoleName == role.RoleName.Trim()))
                return new Result(false, "Role already exists!");

            role.RoleName = role.RoleName.Trim();
            role.IsActive = true;

            jobPortalContext.Roles.Add(role);

            return Result.DBCommit(
                jobPortalContext,
                "Save Successfully!",
                null,
                role
            );
        }

        public Result Update(Role role)
        {
            Role? existingRole = jobPortalContext.Roles
                .FirstOrDefault(x => x.RoleId == role.RoleId);

            if (existingRole == null)
                return new Result(false, "Role not found!");

            if (string.IsNullOrWhiteSpace(role.RoleName))
                return new Result(false, "Role name is required!");

            if (jobPortalContext.Roles.Any(
                x => x.RoleName == role.RoleName.Trim() &&
                     x.RoleId != role.RoleId))
                return new Result(false, "Role already exists!");

            existingRole.RoleName = role.RoleName.Trim();
            existingRole.IsActive = role.IsActive;

            return Result.DBCommit(
                jobPortalContext,
                "Updated Successfully!",
                null,
                existingRole
            );
        }

        public Result List()
        {
            try
            {
                var roles = jobPortalContext.Roles.ToList();
                return new Result(true, "Success", roles);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }

        public Result Single(int Id)
        {
            try
            {
                var role = jobPortalContext.Roles
                    .FirstOrDefault(x => x.RoleId == Id);

                if (role == null)
                    return new Result(false, "Role not found!");

                return new Result(true, "Success", role);
            }
            catch (Exception ex)
            {
                return new Result(false, ex.Message);
            }
        }
    }
}
