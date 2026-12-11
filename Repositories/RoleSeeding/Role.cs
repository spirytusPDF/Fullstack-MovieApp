using Microsoft.AspNetCore.Identity;

namespace Repositories.RoleSeeding
{
    public class Role : IdentityRole<Guid>
    {
        public string? Description { get; set; }
    }
}
