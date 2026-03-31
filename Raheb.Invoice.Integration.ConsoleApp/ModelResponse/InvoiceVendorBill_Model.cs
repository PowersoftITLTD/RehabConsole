using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Raheb.Invoice.Integration.ConsoleApp.ModelResponse
{
    public class InvoiceVendorBill_Model
    {
        public string INVOICE_ID { get; set; }
        public string BILLING_TYPE { get; set; }
        public int INVOICE_NO { get; set; }
        public string VENDORID { get; set; }
        public string VENDOR_SITE { get; set; }
        public string INVOICE_DATE { get; set; }
        public string INVOICE_DUE_DATE { get; set; }
        public string GL_POSTING_DATE { get; set; }
        public string DESCRIPTION { get; set; }
        public string SUBSIDIARY_ID { get; set; }
    }

    public class VENDORBILL
    {
        public string tranid { get; set; }
        public int entity { get; set; }
        public int account { get; set; }
        public decimal exchangerate { get; set; }

        public string custbody_htl_invoice_date { get; set; }
        public string trandate { get; set; }
        public string duedate { get; set; }

        public int approvalstatus { get; set; }
        public int billingaddress { get; set; }
        public int? subsidiary { get; set; }

        public int cseg_htl_hub_name { get; set; }
        public int @class { get; set; }
        public int cseg_htl_projectnam { get; set; }
        public int location { get; set; }
        public int department { get; set; }

        public int custbody_htl_vendor_billprcoesslist { get; set; }
        public string memo { get; set; }

        public VendorBillExpense expense { get; set; }
    }

    public class VendorBillExpense
    {
        public List<VendorBillExpenseItem> items { get; set; }
    }

    public class VendorBillExpenseItem
    {
        public int account { get; set; }
        public decimal amount { get; set; }

        public int department { get; set; }
        public int @class { get; set; }
        public int location { get; set; }

        public int cseg_htl_hub_name { get; set; }
        public int cseg_htl_projectnam { get; set; }

        public bool isbillable { get; set; }
        public bool billableenabled { get; set; }

        public string memo { get; set; }
        public string custcol_in_nature_of_item { get; set; }
        public int custbody_in_gst_pos { get; set; }
        public char custbody_ppl_get_prepayment_flag { get; set; }
    }
}


    
