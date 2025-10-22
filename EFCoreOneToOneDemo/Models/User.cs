using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreOneToOneDemo.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Name { get; set; }

        // Navigation property
        public UserProfile? UserProfile { get; set; }
    }
}
