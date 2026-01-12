using System.ComponentModel.DataAnnotations.Schema;

namespace Supplements.Models
{
    public class Addresses
    {
        public int Id { get; set; }

        public string City { get; set; }
        public string Street { get; set; }
        public string BuildingNumber { get; set; }
        public string ApartmentNumber { get; set; }

        public string PhoneNumber { get; set; }

        public bool IsDefault { get; set; }

        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }
    }
}
