using Microsoft.AspNetCore.Identity;

namespace Supplements.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string FullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual List<Orders> Orders { get; set; }= new List<Orders>();
        public virtual List<Reviews> Reviews { get; set; } = new List<Reviews>();
        public virtual List<Addresses> Addresses { get; set; }= new List<Addresses>();

    }
}
