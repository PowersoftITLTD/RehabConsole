using Dapper;
using Raheb.Invoice.Integration.ConsoleApp.ModelResponse;
using RestSharp;
using RestSharp.Authenticators;
using RestSharp.Authenticators.OAuth;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace Raheb.Invoice.Integration.ConsoleApp
{
    public class Program
    {
         public static async Task Main(string[] args)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string UserId = ConfigurationManager.AppSettings["AdminUserName"];
            //string UserName = ConfigurationManager.AppSettings["UserName"];
            //string storeprocedure = "[dbo].[GetAllActiveStatusDetails]";
            var responseobject = new InvoicePayment_Log();
            string storeProcedure = "[dbo].[Sp_Vendor_Invoice_GetDetails]";
            List<Vendor_Invoice_GetDetails> invoiceList = new List<Vendor_Invoice_GetDetails>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(storeProcedure, connection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                DateTime date = DateTime.UtcNow;
                //string fromApprovalDate = Convert.ToString(date);       //DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                command.Parameters.AddWithValue("@FromApprovalDate", date);
                try
                {
                    Console.WriteLine("\nQuery data example:");
                    Console.WriteLine("=========================================\n");
                    // Open the connection
                    connection.Open();
                    // Execute the command and get a SqlDataReader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Loop through the results and populate the model
                        while (reader.Read())
                        {
                            Vendor_Invoice_GetDetails invoice = new Vendor_Invoice_GetDetails
                            {
                                INVOICE_ID = reader.IsDBNull(reader.GetOrdinal("INVOICE_ID")) ? string.Empty : Convert.ToString(reader["INVOICE_ID"]),
                                BILLING_TYPE = reader.IsDBNull(reader.GetOrdinal("BILLING_TYPE")) ? string.Empty : Convert.ToString(reader["BILLING_TYPE"]),
                                INVOICE_NO = reader.IsDBNull(reader.GetOrdinal("INVOICE_NO")) ? string.Empty : Convert.ToString(reader["INVOICE_NO"]),
                                VENDORID = reader.IsDBNull(reader.GetOrdinal("VENDORID")) ? 0 : Convert.ToInt32(reader["VENDORID"]),
                                VENDOR_SITE = reader.IsDBNull(reader.GetOrdinal("VENDOR_SITE")) ? string.Empty : Convert.ToString(reader["VENDOR_SITE"]),
                                INVOICE_DATE = reader.IsDBNull(reader.GetOrdinal("INVOICE_DATE")) ? string.Empty : Convert.ToString(reader["INVOICE_DATE"]),
                                INVOICE_DUE_DATE = reader.IsDBNull(reader.GetOrdinal("INVOICE_DUE_DATE")) ? string.Empty : Convert.ToString(reader["INVOICE_DUE_DATE"]),
                                GL_POSTING_DATE = reader.IsDBNull(reader.GetOrdinal("GL_POSTING_DATE")) ? string.Empty : Convert.ToString(reader["GL_POSTING_DATE"]),
                                DESCRIPTION = reader.IsDBNull(reader.GetOrdinal("DESCRIPTION")) ? string.Empty : Convert.ToString(reader["DESCRIPTION"]),
                                SUBSIDIARY_ID = reader.IsDBNull(reader.GetOrdinal("SUBSIDIARY_ID")) ? 0 : Convert.ToInt32(reader["SUBSIDIARY_ID"]),
                                PROJECT_NAME = reader.IsDBNull(reader.GetOrdinal("PROJECT_NAME")) ? string.Empty : Convert.ToString(reader["PROJECT_NAME"]),
                                INVENTORY_LOCATOR = reader.IsDBNull(reader.GetOrdinal("INVENTORY_LOCATOR")) ? string.Empty : Convert.ToString(reader["INVENTORY_LOCATOR"]),
                                DEPARTMENT = reader.IsDBNull(reader.GetOrdinal("DEPARTMENT")) ? 0 : Convert.ToInt32(reader["DEPARTMENT"]),
                                LINE_NUM = reader.IsDBNull(reader.GetOrdinal("LINE_NUM")) ? 0 : Convert.ToInt32(reader["LINE_NUM"]),
                                LINE_DESCRIPTION = reader.IsDBNull(reader.GetOrdinal("LINE_DESCRIPTION")) ? string.Empty : Convert.ToString(reader["LINE_DESCRIPTION"]),
                                EXPENSE_ACCOUNT_CODE = reader.IsDBNull(reader.GetOrdinal("EXPENSE_ACCOUNT_CODE")) ? 0 : Convert.ToInt32(reader["EXPENSE_ACCOUNT_CODE"]),
                                AMOUNT = reader.IsDBNull(reader.GetOrdinal("AMOUNT")) ? 0 : Convert.ToInt32(reader["AMOUNT"]),
                                INDIA_TAX_HSN_SAC_CODE = reader.IsDBNull(reader.GetOrdinal("INDIA_TAX_HSN_SAC_CODE")) ? string.Empty : Convert.ToString(reader["INDIA_TAX_HSN_SAC_CODE"]),
                                CHECK_FAVOUR_NAME = reader.IsDBNull(reader.GetOrdinal("CHECK_FAVOUR_NAME")) ? string.Empty : Convert.ToString(reader["CHECK_FAVOUR_NAME"]),
                                FROM_DATE = reader.IsDBNull(reader.GetOrdinal("FROM_DATE")) ? string.Empty : Convert.ToString(reader["FROM_DATE"]),
                                TO_DATE = reader.IsDBNull(reader.GetOrdinal("TO_DATE")) ? string.Empty : Convert.ToString(reader["TO_DATE"]),
                                Approval_Status = reader.IsDBNull(reader.GetOrdinal("Approval_Status")) ? string.Empty : Convert.ToString(reader["Approval_Status"]),
                                Tax_Percentage = reader.IsDBNull(reader.GetOrdinal("Tax_Percentage")) ? '\0' : Convert.ToChar(reader["Tax_Percentage"]),
                                pocketid = reader.IsDBNull(reader.GetOrdinal("pocketid")) ? 0 : Convert.ToInt32(reader["pocketid"]),
                                Companyid = reader.IsDBNull(reader.GetOrdinal("Companyid")) ? 0 : Convert.ToInt32(reader["Companyid"]),
                                locid = reader.IsDBNull(reader.GetOrdinal("locid")) ? 0 : Convert.ToInt32(reader["locid"]),
                                hubid = reader.IsDBNull(reader.GetOrdinal("hubid")) ? 0 : Convert.ToInt32(reader["hubid"]),

                                // Extra Fields for Invoice Payment

                                //Attribute1 = reader.IsDBNull(reader.GetOrdinal("Attribute1")) ? string.Empty : Convert.ToString(reader["Attribute1"]),
                                //Attribute2 = reader.IsDBNull(reader.GetOrdinal("Attribute2")) ? string.Empty : Convert.ToString(reader["Attribute2"]),
                                //Attribute3 = reader.IsDBNull(reader.GetOrdinal("Attribute3")) ? string.Empty : Convert.ToString(reader["Attribute3"]),
                                //Attribute4 = reader.IsDBNull(reader.GetOrdinal("Attribute4")) ? string.Empty : Convert.ToString(reader["Attribute4"]),
                                //Attribute5 = reader.IsDBNull(reader.GetOrdinal("Attribute5")) ? string.Empty : Convert.ToString(reader["Attribute5"]),
                            };
                            invoiceList.Add(invoice);
                        }
                    }
                    Console.WriteLine($"Successfully retrieved {invoiceList.Count} records from the database.");

                    if (invoiceList.Count > 0)
                    {
                        foreach (var payment in invoiceList)
                        {
                                try
                                {
                                    if (payment.INVOICE_NO != null)
                                    {
                                        var result = await postInvoice_VendorBill(payment);
                                        if (result.Contains("Successfully"))
                                        {
                                        Console.WriteLine("Successfully Insert Data In Netsuite");
                                        }
                                        else
                                        {
                                        Console.WriteLine("Failed Insert Record In NetSuite ");
                                        }
                                    }
                                    else
                                    {
                                    responseobject = await MapVendor_InvoiceGetDetail_Model_To_log(payment);
                                    responseobject.CreatedBy = UserId;
                                    responseobject.CreatedAt = DateTime.UtcNow;
                                    responseobject.Status = "Error";
                                    responseobject.ActionName = "postInvoice_VendorBill";
                                    responseobject.Message = $"Failed posted Invoice Vendot Bill Due to InvoiceNo Doesnot Exist For This OrderID {payment.INVOICE_ID}";
                                    responseobject.MethodName = "Rehab.Invoice.Integration Console Application";
                                    var failresponseobject = await InsertInvoicePaymentLog(responseobject);
                                    Console.WriteLine("No Data Available For This OrderID");
                                    }
                                }
                                catch (Exception ex)
                                {
                                   responseobject = await MapVendor_InvoiceGetDetail_Model_To_log(payment);
                                   responseobject.CreatedBy = UserId;
                                   responseobject.CreatedAt = DateTime.UtcNow;
                                   responseobject.Status = "Error";
                                   responseobject.ActionName = "postInvoice_VendorBill";
                                   responseobject.Message = $"Failed posted Invoice Vendot Bill Due to Some Issue For This OrderID {payment.INVOICE_ID}";
                                   responseobject.MethodName = "Rehab.Invoice.Integration Console Application";
                                   var failresponseobject = await InsertInvoicePaymentLog(responseobject);
                                   ///Console.WriteLine("No Data Available For This OrderID" + lastresponseStatus.OrderId);
                                   Console.WriteLine("No Data Available For This OrderID");
                                }
                        }
                    }
                    else
                    {
                        responseobject.CreatedBy = UserId;
                        responseobject.CreatedAt = DateTime.UtcNow;
                        responseobject.Status = "Success";
                        responseobject.ActionName = "Sp_Vendor_Invoice_GetDetails : Getting No Data Available";
                        responseobject.Message = $"Data Not Available After invoiceList Doesnot Have Any DAta";
                        responseobject.MethodName = "Rehab.Invoice.Integration Console Application";
                        var failresponseobject = await InsertInvoicePaymentLog(responseobject);
                        Console.WriteLine("No Data Available For This OrderID");
                        Console.WriteLine("Data Not Available");
                    }
                }
                catch (Exception ex)
                {
                    responseobject.CreatedBy = UserId;
                    responseobject.CreatedAt = DateTime.UtcNow;
                    responseobject.Status = "Error";
                    responseobject.ActionName = "Sp_Vendor_Invoice_GetDetails : Getting Error in try And Catch Part";
                    responseobject.Message = $"Error occurred while posting data: {ex.Message}";
                    responseobject.MethodName = "Rehab.Invoice.Integration Console Application";
                    var failresponseobject = await InsertInvoicePaymentLog(responseobject);
                    Console.WriteLine($"Error occurred while posting data: {ex.Message}");
                    Console.WriteLine($"Error encountered: {ex.Message}. Please check the connection and data.");
                }
            }
        }

        public static async Task<string> postInvoice_VendorBill(Vendor_Invoice_GetDetails payment_Log_Details)
        {
            var leadslogDetails= new InvoicePayment_Log();
            string consumer_key = ConfigurationManager.AppSettings["consumer_key"];
            string consumer_secret = ConfigurationManager.AppSettings["consumer_secret"];
            string access_token = ConfigurationManager.AppSettings["access_token"];
            string token_secret = ConfigurationManager.AppSettings["token_secret"];
            string URL1 = ConfigurationManager.AppSettings["URL"];
            string Realm = ConfigurationManager.AppSettings["Realm"];
            string userName = ConfigurationManager.AppSettings["AdminUserName"];
            string strResponse = string.Empty;

            string invoiceId_Split = payment_Log_Details.INVOICE_ID;
            string[] parts = invoiceId_Split.Split('-');
            int invoiceId = Convert.ToInt32(parts[1]);
            var invoice_paymentObj = new InvoicePayment_Model
            {
                OtherInvoiceID = invoiceId,
                InvoiceNo = payment_Log_Details.INVOICE_NO,
                DocumentNo = payment_Log_Details.INVOICE_NO,
                Date = Convert.ToDateTime(payment_Log_Details.INVOICE_DATE),
                Amount = payment_Log_Details.AMOUNT,
                ApprovalStatusID = null,
                Description = payment_Log_Details.DESCRIPTION,
                Batch = null,
                ChequeNo = null,
                VoucherNo = null,
                ChequeDate = null,
                ChequeAmount = null,
                BankName = null,
                Remark = null,
                CreatedBy = userName,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = null,
                IsActive = true,
                CheckID = null,
                ImportInvoiceID = null,
                NetSuiteID = null,
                NetSuiteInvoiceNo = null,
                NetSuiteInvoiceDate = null,
            };
            try
            {
                Console.WriteLine("Initiating post process for vendor Bill...");
                var authenticator = OAuth1Authenticator.ForAccessToken(consumer_key, consumer_secret, access_token, token_secret, OAuthSignatureMethod.HmacSha256);
                authenticator.Realm = Realm;
                var options = new RestClientOptions()
                {
                    Authenticator = authenticator,
                    ThrowOnAnyError = true
                };
                RestResponse response = default;
                RestRequest request = default;
                var client = new RestClient(options);
                request = new RestRequest(URL1, Method.Post);

                
               
                payment_Log_Details.SUBSIDIARY_ID = payment_Log_Details.Companyid;
                payment_Log_Details.VENDORID = 15231;
               
                var vendorbill = new VENDORBILL
                {
                    tranid = payment_Log_Details.INVOICE_NO,
                    entity = payment_Log_Details.VENDORID,
                    account = 6675,
                    exchangerate = 1.0m,

                    custbody_htl_invoice_date = DateTime.Parse(payment_Log_Details.INVOICE_DATE).ToString("yyyy-MM-dd"),       // "2026-01-14",   // invoice Date 
                    trandate = DateTime.Parse(payment_Log_Details.INVOICE_DATE).ToString("yyyy-MM-dd"),   //"2026-01-14", // Invoice Date
                    duedate = DateTime.Parse(payment_Log_Details.INVOICE_DUE_DATE).ToString("yyyy-MM-dd"),   // "2026-01-14",  // Due Date 
                    approvalstatus = 2,
                    billingaddress = 189411,    // Dynamic Value
                    subsidiary = payment_Log_Details.SUBSIDIARY_ID,
                    cseg_htl_hub_name = payment_Log_Details.hubid,
                    @class = 203,
                    cseg_htl_projectnam = payment_Log_Details.pocketid,
                    location = payment_Log_Details.locid,
                    department = 132,

                    custbody_htl_vendor_billprcoesslist = 8,
                    memo = payment_Log_Details.DESCRIPTION,
                    expense = new VendorBillExpense
                    {
                        items = new List<VendorBillExpenseItem>
                          {
                              new VendorBillExpenseItem
                              {
                                  account = 5272,
                                  amount = payment_Log_Details.AMOUNT,
                                  department = 132,
                                  @class = 203,
                                  location = payment_Log_Details.locid,
                                  cseg_htl_hub_name = payment_Log_Details.hubid,
                                  cseg_htl_projectnam = payment_Log_Details.pocketid,

                                  isbillable = false,
                                  billableenabled = false,
                                  custbody_in_gst_pos= 27 ,
                                  custbody_ppl_get_prepayment_flag= 'T',
                                  custcol_in_nature_of_item= "3",
                                  memo = payment_Log_Details.DESCRIPTION
                              }
                          }
                    }
                };

                try
                {
                         string jsonBody = JsonConvert.SerializeObject(vendorbill, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                        //string jsonBody1 = System.Text.Json.JsonSerializer.Serialize(vendorbill, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                        request.AddBody(vendorbill);
                        request.AddHeader("Content-Type", "application/json");
                        request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                        response = client.PostAsync(request).Result;
                    if (response.IsSuccessStatusCode == true)
                    {
                        Console.WriteLine("Posting Vendor Bill to NetSuite...");
                        var responseData = await TriggerInvoiceVendor_Details_By_InvoiceId(invoice_paymentObj.InvoiceNo);
                        if (!string.IsNullOrEmpty(responseData.id))
                        {
                            Console.WriteLine("Posting END Bank Details based on Subsidiary ID.");
                            invoice_paymentObj.NetSuiteID = Convert.ToInt32(responseData.id);
                            invoice_paymentObj.NetSuiteInvoiceNo = responseData.transactionnumber;
                            var resobj = await InsertInvoicePayment(invoice_paymentObj);
                            if (resobj.Contains("Success"))
                            {
                                leadslogDetails = await MapInvoicePayment_Model_To_log(invoice_paymentObj);
                                leadslogDetails.Status = "Success";
                                leadslogDetails.ActionName = "Insert Invoice Payment";
                                leadslogDetails.Message = $"Successfully Insert Invoice payment Details for {invoice_paymentObj.InvoiceNo}";
                                leadslogDetails.MethodName = "Rehab.Invoice.Integration Console Application";
                                var responseobject = await InsertInvoicePaymentLog(leadslogDetails);
                                strResponse = "Successfully Insert Data";
                            }
                            else
                            {
                                Console.WriteLine($"No rows were updated. {invoice_paymentObj.InvoiceNo}");
                            }
                            Console.WriteLine($"Successfully posted Vendor Bill Invoice : {invoice_paymentObj.InvoiceNo}");
                        }
                        else
                        {
                            leadslogDetails = await MapInvoicePayment_Model_To_log(invoice_paymentObj);
                            leadslogDetails.Status = "Success";
                            leadslogDetails.ActionName = "Insert Invoice Payment Failed";
                            leadslogDetails.Message = $"Failed  Due to NetSuite Api post Vendor BIll APi to NetSuite for {payment_Log_Details.INVOICE_ID}. Response: {response?.Content}";
                            leadslogDetails.MethodName = "Rehab.Invoice.Integration Console Application";
                            var failresponseobject = await InsertInvoicePaymentLog(leadslogDetails);
                            Console.WriteLine($"Failed to post Vendor BIll APi for {payment_Log_Details.INVOICE_ID}. Response: {response?.Content}");
                            strResponse = "Insert Failed";
                        }
                        
                    }
                    else
                    {
                        leadslogDetails = await MapInvoicePayment_Model_To_log(invoice_paymentObj);
                        leadslogDetails.Status = "Error";
                        leadslogDetails.ActionName = "Insert Invoice Payment Failed";
                        leadslogDetails.Message = $"NetSuite Api No Data Available for {payment_Log_Details.INVOICE_ID}. Response: {response?.Content}";
                        leadslogDetails.MethodName = "Rehab.Invoice.Integration Console Application";
                        var failresponseobject = await InsertInvoicePaymentLog(leadslogDetails);
                        Console.WriteLine($"Failed to post Vendor BIll APi for {payment_Log_Details.INVOICE_ID}. Response: {response?.Content}");
                        strResponse = "Insert Failed";
                    }
                    Console.WriteLine("All Vendor Bill Headers posted successfully.");
                    //return strResponse;
                }
                catch (Exception ex)
                {
                    leadslogDetails = await MapInvoicePayment_Model_To_log(invoice_paymentObj);
                    leadslogDetails.Status = "Error";
                    leadslogDetails.ActionName = "postLeadNartureInput_hdr";
                    leadslogDetails.Message = $"Failed to post LeadNartureInput for {payment_Log_Details.INVOICE_ID}. Response: {ex.Message}";
                    leadslogDetails.MethodName = "Rehab.Invoice.Integration Console Application";
                    var failresponseobject = await InsertInvoicePaymentLog(leadslogDetails);
                    Console.WriteLine($"Error occurred while posting data: {ex.Message}");
                    strResponse = "Insert Failed";
                }
                return strResponse;

            }
            catch (Exception ex)
            {
                leadslogDetails = await MapInvoicePayment_Model_To_log(invoice_paymentObj);
                leadslogDetails.Status = "Error";
                leadslogDetails.ActionName = "postLeadNartureInput_hdr";
                leadslogDetails.Message = $"Failed to post LeadNartureInput for {payment_Log_Details.INVOICE_ID}. Response: {ex.Message}";
                leadslogDetails.MethodName = "Rehab.Invoice.Integration Console Application";
                var failresponseobject = await InsertInvoicePaymentLog(leadslogDetails);
                //Console.WriteLine($"Error occurred while posting data: {ex.Message}");
                Console.WriteLine($"Error encountered: {ex.Message}. Please check the connection and data.");
                throw;
            }
        }

        public static async Task<string> InsertInvoicePayment(InvoicePayment_Model log)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    var parameters = new DynamicParameters();
                    // Required
                    //parameters.Add("@InvoicePaymentID", log.InvoicePaymentID);
                    // Optional / Nullable fields
                    parameters.Add("@OtherInvoiceID", log.OtherInvoiceID);
                    parameters.Add("@InvoiceNo", string.IsNullOrEmpty(log.InvoiceNo) ? null : log.InvoiceNo);
                    parameters.Add("@DocumentNo", string.IsNullOrEmpty(log.DocumentNo) ? null : log.DocumentNo);
                    parameters.Add("@Date", log.Date);
                    parameters.Add("@Amount", log.Amount);
                    parameters.Add("@ApprovalStatusID", log.ApprovalStatusID);
                    parameters.Add("@Description", string.IsNullOrEmpty(log.Description) ? null : log.Description);
                    parameters.Add("@Batch", string.IsNullOrEmpty(log.Batch) ? null : log.Batch);
                    parameters.Add("@ChequeNo", string.IsNullOrEmpty(log.ChequeNo) ? null : log.ChequeNo);
                    parameters.Add("@VoucherNo", string.IsNullOrEmpty(log.VoucherNo) ? null : log.VoucherNo);
                    parameters.Add("@ChequeDate", log.ChequeDate);
                    parameters.Add("@ChequeAmount", log.ChequeAmount);
                    parameters.Add("@BankName", string.IsNullOrEmpty(log.BankName) ? null : log.BankName);
                    parameters.Add("@Remark", string.IsNullOrEmpty(log.Remark) ? null : log.Remark);
                    parameters.Add("@CreatedBy", string.IsNullOrEmpty(log.CreatedBy) ? null : log.CreatedBy);
                    parameters.Add("@CreatedAt", log.CreatedAt);
                    parameters.Add("@ModifiedBy", string.IsNullOrEmpty(log.ModifiedBy) ? null : log.ModifiedBy);
                    parameters.Add("@ModifiedAt", log.ModifiedAt);
                    parameters.Add("@IsActive", log.IsActive);
                    parameters.Add("@CheckID", log.CheckID);
                    parameters.Add("@ImportInvoiceID", log.ImportInvoiceID);
                    parameters.Add("@NetSuiteID", log.NetSuiteID);
                    parameters.Add("@NetSuiteInvoiceNo", string.IsNullOrEmpty(log.NetSuiteInvoiceNo) ? null : log.NetSuiteInvoiceNo);
                    parameters.Add("@NetSuiteInvoiceDate", log.NetSuiteInvoiceDate);
                    // Output
                    parameters.Add("@ResponseMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    await connection.ExecuteAsync(
                    "[dbo].[Usp_InsertInvoicePayment]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                    );

                    return parameters.Get<string>("@ResponseMessage");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting InvoicePayment log", ex);
            }
        }
        public static async Task<string> InsertInvoicePaymentLog(InvoicePayment_Log log)
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["DefaultConnection"].ConnectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    parameters.Add("@Status", log.Status);
                    parameters.Add("@Message", log.Message);
                    parameters.Add("@ActionName", log.ActionName);
                    parameters.Add("@MethodName", log.MethodName);
                    parameters.Add("@InvoicePaymentID", log.InvoicePaymentID);
                    parameters.Add("@OtherInvoiceID", log.OtherInvoiceID);
                    parameters.Add("@InvoiceNo", string.IsNullOrEmpty(log.InvoiceNo) ? null : log.InvoiceNo);
                    parameters.Add("@DocumentNo", string.IsNullOrEmpty(log.DocumentNo) ? null : log.DocumentNo);
                    parameters.Add("@PaymentDate", log.Date);
                    parameters.Add("@Amount", log.Amount);
                    parameters.Add("@ApprovalStatusID", log.ApprovalStatusID);
                    parameters.Add("@Description", string.IsNullOrEmpty(log.Description) ? null : log.Description);
                    parameters.Add("@Batch", string.IsNullOrEmpty(log.Batch) ? null : log.Batch);
                    parameters.Add("@ChequeNo", string.IsNullOrEmpty(log.ChequeNo) ? null : log.ChequeNo);
                    parameters.Add("@VoucherNo", string.IsNullOrEmpty(log.VoucherNo) ? null : log.VoucherNo);
                    parameters.Add("@ChequeDate", log.ChequeDate);
                    parameters.Add("@ChequeAmount", log.ChequeAmount);
                    parameters.Add("@BankName", string.IsNullOrEmpty(log.BankName) ? null : log.BankName);
                    parameters.Add("@Remark", string.IsNullOrEmpty(log.Remark) ? null : log.Remark);
                    parameters.Add("@CreatedBy", string.IsNullOrEmpty(log.CreatedBy) ? null : log.CreatedBy);
                    parameters.Add("@CheckID", log.CheckID);
                    parameters.Add("@ImportInvoiceID", log.ImportInvoiceID);
                    parameters.Add("@NetSuiteID", log.NetSuiteID);
                    parameters.Add("@NetSuiteInvoiceNo", string.IsNullOrEmpty(log.NetSuiteInvoiceNo) ? null : log.NetSuiteInvoiceNo);
                    parameters.Add("@NetSuiteInvoiceDate", log.NetSuiteInvoiceDate);
                    parameters.Add("@ResponseMessage", dbType: DbType.String,
                        direction: ParameterDirection.Output, size: 500);

                    await connection.ExecuteAsync(
                        "[dbo].[Usp_InsertInvoicePaymentLog]",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return parameters.Get<string>("@ResponseMessage");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting InvoicePayment log", ex);
            }
        }
        public static async Task<InvoicePayment_Log>MapInvoicePayment_Model_To_log(InvoicePayment_Model invoicePayment)
        {
            try
            {
                var log = new InvoicePayment_Log
                {
                    InvoicePaymentID = invoicePayment.InvoicePaymentID,
                    OtherInvoiceID = invoicePayment.OtherInvoiceID,
                    InvoiceNo = invoicePayment.InvoiceNo,
                    DocumentNo = invoicePayment.DocumentNo,
                    Date = invoicePayment.Date,
                    Amount = invoicePayment.Amount,
                    ApprovalStatusID = invoicePayment.ApprovalStatusID,
                    Description = invoicePayment.Description,
                    Batch = invoicePayment.Batch,
                    ChequeNo = invoicePayment.ChequeNo,
                    VoucherNo = invoicePayment.VoucherNo,
                    ChequeDate = invoicePayment.ChequeDate,
                    ChequeAmount = invoicePayment.ChequeAmount,
                    BankName = invoicePayment.BankName,
                    Remark = invoicePayment.Remark,
                    CreatedBy = invoicePayment.CreatedBy,
                    CreatedAt = invoicePayment.CreatedAt,
                    ModifiedBy = invoicePayment.ModifiedBy,
                    ModifiedAt = invoicePayment.ModifiedAt,
                    IsActive = invoicePayment.IsActive,
                    CheckID = invoicePayment.CheckID,
                    ImportInvoiceID = invoicePayment.ImportInvoiceID,
                    NetSuiteID = invoicePayment.NetSuiteID,
                    NetSuiteInvoiceNo = invoicePayment.NetSuiteInvoiceNo,
                    NetSuiteInvoiceDate = invoicePayment.NetSuiteInvoiceDate
                };
                return log;
            }
            catch (Exception ex)
            {
                throw new Exception("Error mapping InvoicePayment_Model to InvoicePayment_Log", ex);
            }
        }
        public static async Task<InvoicePayment_Log> MapVendor_InvoiceGetDetail_Model_To_log(Vendor_Invoice_GetDetails invoicePayment)
        {
            try
            {
                var log = new InvoicePayment_Log
                {
                    //InvoicePaymentID = invoicePayment.InvoicePaymentID,
                    OtherInvoiceID = Convert.ToInt32(invoicePayment.INVOICE_ID),
                    InvoiceNo = invoicePayment.INVOICE_NO,
                    DocumentNo = invoicePayment.INVOICE_NO,
                    Date =Convert.ToDateTime( invoicePayment.INVOICE_DUE_DATE),
                    Amount = invoicePayment.AMOUNT,
                    //ApprovalStatusID = Convert.ToInt32(invoicePayment.Approval_Status),
                    ApprovalStatusID = 2,
                    Description = invoicePayment.DESCRIPTION,
                    //Batch = invoicePayment.Batch,
                    //ChequeNo = invoicePayment.ChequeNo,
                    /// VoucherNo = invoicePayment.VoucherNo,
                    //ChequeDate = invoicePayment.ChequeDate,
                    //ChequeAmount = invoicePayment.ChequeAmount,
                    //BankName = invoicePayment.BankName,
                    //Remark = invoicePayment.Remark,
                    //CreatedBy = /DateTime.UtcNow,
                    //CreatedAt = invoicePayment.CreatedAt,
                    //ModifiedBy = invoicePayment.ModifiedBy,
                    //ModifiedAt = invoicePayment.ModifiedAt,
                    IsActive = true,
                    //CheckID = invoicePayment.CheckID,
                    //ImportInvoiceID = invoicePayment.ImportInvoiceID,
                    //NetSuiteID = invoicePayment.NetSuiteID,
                    //NetSuiteInvoiceNo = invoicePayment.NetSuiteInvoiceNo,
                    //NetSuiteInvoiceDate = invoicePayment.NetSuiteInvoiceDate
                };
                return log;
            }
            catch (Exception ex)
            {
                throw new Exception("Error mapping InvoicePayment_Model to InvoicePayment_Log", ex);
            }
        }


        public static async Task<SuiteQlReturnResponse> TriggerInvoiceVendor_Details_By_InvoiceId(string invoiceNo)
        {
            var responseObject = new CommonResponseObject();
            string consumerKey = ConfigurationManager.AppSettings["consumer_key"];
            string consumerSecret = ConfigurationManager.AppSettings["consumer_secret"];
            string accessToken = ConfigurationManager.AppSettings["access_token"];
            string tokenSecret = ConfigurationManager.AppSettings["token_secret"];
            string realm = ConfigurationManager.AppSettings["Realm"];
            string url = ConfigurationManager.AppSettings["SuiteUrl"];
            var result = new SuiteQlReturnResponse();
            var authenticator = OAuth1Authenticator.ForAccessToken(
                consumerKey,
                consumerSecret,
                accessToken,
                tokenSecret,
                OAuthSignatureMethod.HmacSha256
            );

            // ✅ Realm goes in Authorization (NOT header)
            authenticator.Realm = realm;

            var client = new RestClient(new RestClientOptions
            {
                Authenticator = authenticator,
                ThrowOnAnyError = false
            });

            var request = new RestRequest(url, Method.Post);

            // ✅ Same headers as curl
            request.AddHeader("Prefer", "transient");
            request.AddHeader("Content-Type", "application/json");

            string payload = GetVendorBillByTranId_Query(invoiceNo);
            request.AddStringBody(payload, DataFormat.Json);
            Console.WriteLine(payload);
            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
                Console.WriteLine("✅ API Success");
                Console.WriteLine(response.Content);
                var nsResponse = JsonConvert.DeserializeObject<SuiteQlResponse>(response.Content);
                //var result = nsResponse.items.Select(x => new BankDetails_By_Subsidiary
                 result = nsResponse.items.Select(x => new SuiteQlReturnResponse
                {
                    id = x.id,
                    transactionnumber = x.transactionnumber
                }).FirstOrDefault();

                //responseObject.Status = "Success";
                //responseObject.Message = " API Get SuccessFully";
                //responseObject.Data = result;
            }
            else
            {
                Console.WriteLine("❌ API Failed");
                Console.WriteLine($"Status: {response.StatusCode}");
                result.id = null;
                result.transactionnumber = null;
                //Console.WriteLine(response.Content);
                //responseObject.Status = "Error";
                //responseObject.Message = $"Status: {response.StatusCode}, Content: {response.Content}";
                //responseObject.Data = null;
            }
            return result;
        }

        public static string GetVendorBillByTranId_Query(string tranId)
        {
            Console.WriteLine("Getting Vendor Bill ID and Transaction Number...");

            string sql = $@"
                            SELECT 
                                id, 
                                transactionnumber 
                            FROM Transaction 
                            WHERE type = 'VendBill'
                              AND tranid = '{tranId}'
                          ";

            // ✅ Wrap SQL in JSON (MANDATORY for SuiteQL)
            return $@"{{ ""q"": ""{sql.Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ")}"" }}";
        }


    }
}
