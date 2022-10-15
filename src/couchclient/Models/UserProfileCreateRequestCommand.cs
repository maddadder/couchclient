using System;
using System.ComponentModel.DataAnnotations;

namespace couchclient.Models
{
    public class UserProfileCreateRequestCommand
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string [REDACTED-kv_secret] { get; set; }

        public NewUserProfile GetProfile()
        {
            return new NewUserProfile
            {
		        Pid = new Guid(),
                __T = "up",
                FirstName = this.FirstName,
                LastName = this.LastName,
                Email = this.Email,
                [REDACTED-kv_secret]
            };
        }
    }
}
