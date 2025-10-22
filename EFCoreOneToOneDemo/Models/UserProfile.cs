using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreOneToOneDemo.Models
{
    public class UserProfile
    {
        public int UserProfileId { get; set; }
        public string? Address { get; set; }

        // Foreign key
        public int UserId { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}
