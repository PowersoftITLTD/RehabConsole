using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raheb.Invoice.Integration.ConsoleApp.ModelResponse
{
    public class CommonResponseObject
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; } // You can make Data generic if needed
    }

    public class SuiteQlResponse
    {
        public List<Link> links { get; set; }
        public int count { get; set; }
        public bool hasMore { get; set; }
        public List<VendorBillTransaction> items { get; set; }
        public int offset { get; set; }
        public int totalResults { get; set; }
    }
    public class VendorBillTransaction
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string transactionnumber { get; set; }
    }
    public class Link
    {
        public string rel { get; set; }
        public string href { get; set; }
    }


    public class SuiteQlReturnResponse
    {
        public string id { get; set; }
        public string transactionnumber { get; set; }
      
    }
}
