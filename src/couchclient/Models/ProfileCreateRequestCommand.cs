using System;
namespace couchclient.Models
{
    public class ProfileCreateRequestCommand
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string [REDACTED-kv_secret] { get; set; }

        public Profile GetProfile()
        {
            return new Profile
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
