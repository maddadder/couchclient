using System;
using System.ComponentModel.DataAnnotations;

namespace couchclient.Models
{
    public class NewUserProfile
    {
        [Required]
        public Guid Pid { get; set; }
        public string __T {get;set;}
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [EmailAddress]
        public string PreferredUsername { get; set; }
        private string _password;
        [Required]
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
        public bool ReceiveEmailNotificationFromSms { get; set; }
        public bool EmailIsVerified { get; set; }
        public DateTime Created { get;set; }
        public DateTime Modified { get;set; }
    }
}
