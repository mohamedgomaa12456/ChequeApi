using Microsoft.AspNetCore.Identity;

namespace ChequeApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
