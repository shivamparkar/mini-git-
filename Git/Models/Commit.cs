using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Git.Models
{
    public class Commit
    {
        public string Id;              
        public string Message;          
        public DateTime Timestamp;
        public Dictionary<string, string> Files; // filename → content hash

        public Commit(string id, string message, Dictionary<string, string> files)
        {
            Id = id;
            Message = message;
            Timestamp = DateTime.Now;
            Files = new Dictionary<string, string>(files);
        }
    }
}
