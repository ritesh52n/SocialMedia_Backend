using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Repository.Entity
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }          

        public string Email { get; set; }         

        public string PasswordHash { get; set; }  

        public string? PhoneNumber { get; set; }

        public string? ProfilePicture { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
