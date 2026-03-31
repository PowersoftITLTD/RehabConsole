using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raheb.Invoice.Integration.ConsoleApp.ModelResponse
{
    public class Vendor_Invoice_GetDetails
    {
        public string INVOICE_ID { get; set; }
        public string BILLING_TYPE { get; set; }
        public string INVOICE_NO { get; set; }
        public int VENDORID { get; set; }
        public string VENDOR_SITE { get; set; }
        public string INVOICE_DATE { get; set; }
        public string INVOICE_DUE_DATE { get; set; }
        public string GL_POSTING_DATE { get; set; }
        public string DESCRIPTION { get; set; }
        public int? SUBSIDIARY_ID { get; set; }
        public string PROJECT_NAME { get; set; }
        public string INVENTORY_LOCATOR { get; set; }
        public int DEPARTMENT { get; set; }
        public int LINE_NUM { get; set; }
        public string LINE_DESCRIPTION { get; set; }
        public int EXPENSE_ACCOUNT_CODE { get; set; }
        public decimal AMOUNT { get; set; }
        public string INDIA_TAX_HSN_SAC_CODE { get; set; }
        public string CHECK_FAVOUR_NAME { get; set; }
        public string FROM_DATE { get; set; }
        public string TO_DATE { get; set; }
        public string Approval_Status { get; set; }
        public decimal? Tax_Percentage { get; set; }
        public int pocketid { get; set; }
        public int Companyid { get; set; }
        public int locid { get; set; }
        public int hubid { get; set; }

        // Extra Fields for Invoice Payment
        //public string Attribute1 { get; set; }
        //public string Attribute2 { get; set; }
        //public string Attribute3 { get; set; }
        //public string Attribute4 { get; set; }
        //public string Attribute5 { get; set; }

    }
    public class InvoicePayment_Model
    {
        public int InvoicePaymentID { get; set; }          // NOT NULL

        public int? OtherInvoiceID { get; set; }

        public string InvoiceNo { get; set; }
        public string DocumentNo { get; set; }

        public DateTime? Date { get; set; }

        public decimal? Amount { get; set; }

        public int? ApprovalStatusID { get; set; }

        public string Description { get; set; }

        public string Batch { get; set; }

        public string ChequeNo { get; set; }
        public string VoucherNo { get; set; }

        public DateTime? ChequeDate { get; set; }

        public decimal? ChequeAmount { get; set; }

        public string BankName { get; set; }

        public string Remark { get; set; }

        public string CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }

        public bool? IsActive { get; set; }

        public long? CheckID { get; set; }
        public long? ImportInvoiceID { get; set; }

        public int? NetSuiteID { get; set; }
        public string NetSuiteInvoiceNo { get; set; }
        public DateTime? NetSuiteInvoiceDate { get; set; }
    }


    public class InvoicePayment_Log
    {

        public int Mkey { get; set; }          // NOT NULL
        public string Status { get; set; }
        public string Message { get; set; }
        public string ActionName { get; set; }
        public string MethodName { get; set; }
        public int InvoicePaymentID { get; set; }          // NOT NULL

        public int? OtherInvoiceID { get; set; }

        public string InvoiceNo { get; set; }
        public string DocumentNo { get; set; }

        public DateTime? Date { get; set; }

        public decimal? Amount { get; set; }

        public int? ApprovalStatusID { get; set; }

        public string Description { get; set; }

        public string Batch { get; set; }

        public string ChequeNo { get; set; }
        public string VoucherNo { get; set; }

        public DateTime? ChequeDate { get; set; }

        public decimal? ChequeAmount { get; set; }

        public string BankName { get; set; }

        public string Remark { get; set; }

        public string CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }

        public bool? IsActive { get; set; }

        public long? CheckID { get; set; }
        public long? ImportInvoiceID { get; set; }

        public int? NetSuiteID { get; set; }
        public string NetSuiteInvoiceNo { get; set; }
        public DateTime? NetSuiteInvoiceDate { get; set; }
    }
}
