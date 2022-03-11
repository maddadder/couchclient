using System;
namespace couchclient.Models
{
    public class Profile
    {
        public Guid Pid { get; set; }
        public string __T {get;set;}
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        private string _password;
        public string [REDACTED-kv_secret] {
            get
            {
                return _password;
            }
            set
            {
                _password = BCrypt.Net.BCrypt.Hash[REDACTED-kv_secret](value);
            }
         }
    }
}
