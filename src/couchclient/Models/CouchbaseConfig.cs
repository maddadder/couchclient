using System;
namespace couchclient.Models
{
    public class CouchbaseConfig
    {
	    public string BucketName { get; set; }
		public string CollectionName { get; set; }
		public string ScopeName { get; set; }
	    public string RestEndpoint { get; set; }

        public string ConnectionString { get; set; }	
	    public string Username { get; set; }
	    public string [REDACTED-kv_secret] { get; set; }
    }
}
