using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Repository.Entities
{
    /// <summary>
    /// Extended Identity user with additional profile information
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        // Full name computed property
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
