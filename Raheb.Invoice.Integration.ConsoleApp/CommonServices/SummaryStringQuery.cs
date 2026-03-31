using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raheb.Invoice.Integration.ConsoleApp.CommonServices
{
    public class SummaryStringQuery
    {
        public static string GetBankAccountDetailbySubsidiaryid_Query_L3(int subsidiaryId)
        {
            Console.WriteLine(" Getting Vendor Bill InvoiceID And InvoiceNo...");

            string sql = $@"
             SELECT
                 BUILTIN.DF(a.subsidiary) AS subsidiary,
                 a.subsidiary AS subid,
                 a.custrecordbank_project,
                 a.projectid,
                 a.displaynamewithhierarchy,
                 a.custrecord_htl_bank_account_number,
                 a.accounttype,
                 a.lastrecodate,
                 TO_CHAR(NVL(a.total, 0)) AS account_bal,
                 TO_CHAR(
                     NVL(
                         (
                             SELECT custrecord_closing_bal
                             FROM customrecordbank_reconcililation_balance bk
                             WHERE bk.custrecord_bank = a.id
                               AND bk.custrecord_sub = a.subsidiary
                               AND bk.custrecord_date = (
                                   SELECT MAX(ibk.custrecord_date)
                                   FROM customrecordbank_reconcililation_balance ibk
                                   WHERE ibk.custrecord_bank = a.id
                                     AND ibk.custrecord_sub = a.subsidiary
                                     AND ibk.custrecord_date <= CURRENT_DATE
                               )
                         ),
                         0
                     )
                 ) AS closing_bal
             FROM (
                 SELECT
                     AccountSubsidiaryMap.subsidiary,
                     account.id,
                     account.custrecord_htl_bank_account_number,
                     account.description,
                     displayNameWithHierarchy,
                     SUM(TransactionAccountingLine.debit) AS debitamt,
                     SUM(TransactionAccountingLine.credit) AS creditamt,
                     SUM(
                         NVL(TransactionAccountingLine.debit, 0)
                         - NVL(TransactionAccountingLine.credit, 0)
                     ) AS total,
                     MAX(cleareddate) AS lastrecodate,
                     custrecord_account_account_title AS accounttype,
                     BUILTIN.DF(custrecordbank_project) AS custrecordbank_project,
                     custrecordbank_project AS projectid
                 FROM account
                 LEFT JOIN TransactionAccountingLine
                     ON account.id = TransactionAccountingLine.account
                 LEFT JOIN transaction
                     ON transaction.id = TransactionAccountingLine.transaction
                 LEFT JOIN transactionline
                     ON transactionline.transaction = transaction.id
                    AND transactionline.id = TransactionAccountingLine.transactionline
                 LEFT JOIN AccountSubsidiaryMap
                     ON AccountSubsidiaryMap.account = account.id
                 WHERE accttype = 'Bank'
                   AND TO_DATE(transaction.trandate) <= TO_DATE(CURRENT_DATE)
                   AND recordtype <> 'periodendjournal'
                 GROUP BY
                     account.id,
                     displayNameWithHierarchy,
                     AccountSubsidiaryMap.subsidiary,
                     account.custrecord_htl_bank_account_number,
                     account.description,
                     custrecord_account_account_title,
                     BUILTIN.DF(custrecordbank_project),
                     custrecordbank_project
             ) a
             WHERE a.subsidiary = {subsidiaryId}
             ORDER BY 1, 3";

            // ✅ Wrap SQL in JSON (MANDATORY for SuiteQL)
            return $@"{{ ""q"": ""{sql.Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ")}"" }}";
        }
    }
}
