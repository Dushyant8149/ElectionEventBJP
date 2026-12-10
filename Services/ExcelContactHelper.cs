using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using NPOI.SS.UserModel;

namespace ElectionCampaign.Services
{
   
    public class ExcelImportResult
    {
        public DataTable Contacts { get; set; }
        public List<string> SelectedNumbers { get; set; }
        public int ImportedCount { get; set; }
        public int DuplicatesCount { get; set; }
        public int InvalidCount { get; set; }
        public string ErrorMessage { get; set; }
        public bool Success => string.IsNullOrEmpty(ErrorMessage);
    }

    /// <summary>
    /// Parses Excel contact sheets and normalizes mobile numbers for WhatsApp.
    /// </summary>
    public static class ExcelContactHelper
    {
        private static readonly string[] NameColumnAliases =
            { "Name", "FullName", "Full Name", "ContactName", "Contact Name", "MemberName", "Member Name" };

        private static readonly string[] MobileColumnAliases =
            { "MobileNumber", "Mobile Number", "Mobile", "PhoneNumber", "Phone Number", "Phone", "WhatsApp", "WhatsAppNumber", "Contact" };

        public static ExcelImportResult ParseExcel(Stream stream, string defaultCountryCode = "91")
        {
            var result = new ExcelImportResult
            {
                Contacts = CreateContactsTable(),
                SelectedNumbers = new List<string>()
            };

            if (stream == null)
            {
                result.ErrorMessage = "Excel file stream is empty.";
                return result;
            }

            IWorkbook workbook = WorkbookFactory.Create(stream);
            ISheet sheet = workbook.GetSheetAt(0);

            if (sheet == null || sheet.LastRowNum < 1)
            {
                result.ErrorMessage = "Excel file contains no contact records.";
                return result;
            }

            IRow header = sheet.GetRow(0);
            if (header == null)
            {
                result.ErrorMessage = "Excel header row is missing.";
                return result;
            }

            var formatter = new DataFormatter();
            int nameColumn = FindColumnIndex(header, formatter, NameColumnAliases);
            int mobileColumn = FindColumnIndex(header, formatter, MobileColumnAliases);

            if (nameColumn == -1 || mobileColumn == -1)
            {
                result.ErrorMessage = "Required columns: Name and MobileNumber.";
                return result;
            }

            var seenNumbers = new HashSet<string>();

            for (int i = 1; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;

                string name = formatter.FormatCellValue(row.GetCell(nameColumn)).Trim();
                string rawMobile = formatter.FormatCellValue(row.GetCell(mobileColumn)).Trim();

                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(rawMobile))
                    continue;

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(rawMobile))
                {
                    result.InvalidCount++;
                    continue;
                }

                string normalized = NormalizePhoneNumber(rawMobile, defaultCountryCode);
                if (string.IsNullOrEmpty(normalized))
                {
                    result.InvalidCount++;
                    continue;
                }

                if (!seenNumbers.Add(normalized))
                {
                    result.DuplicatesCount++;
                    continue;
                }

                result.Contacts.Rows.Add(name, normalized);
                result.SelectedNumbers.Add(normalized);
                result.ImportedCount++;
            }

            return result;
        }

        public static DataTable CreateContactsTable()
        {
            var table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("MobileNumber", typeof(string));
            return table;
        }

        public static string NormalizePhoneNumber(string rawNumber, string defaultCountryCode = "91")
        {
            string digits = GetDigitsOnly(rawNumber);
            if (string.IsNullOrEmpty(digits))
                return string.Empty;

            // Strip a single leading zero from national format numbers (e.g. 09876543210)
            if (digits.Length == 11 && digits.StartsWith("0", StringComparison.Ordinal))
            {
                digits = digits.Substring(1);
            }

            // Prepend default country code for standard 10-digit local mobile numbers
            string cleanCountry = GetDigitsOnly(defaultCountryCode);
            if (digits.Length == 10 && !string.IsNullOrEmpty(cleanCountry))
            {
                digits = cleanCountry + digits;
            }

            // E.164 digits without '+' must be between 10 and 15 digits
            if (digits.Length < 10 || digits.Length > 15)
                return string.Empty;

            return digits;
        }

        public static string GetDigitsOnly(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return string.Empty;

            return new string(number.Where(char.IsDigit).ToArray());
        }

        private static int FindColumnIndex(IRow header, DataFormatter formatter, string[] aliases)
        {
            for (int i = 0; i < header.LastCellNum; i++)
            {
                ICell cell = header.GetCell(i);
                string value = cell == null ? string.Empty : formatter.FormatCellValue(cell).Trim();

                foreach (string alias in aliases)
                {
                    if (value.Equals(alias, StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }

            // Fallback: match ignoring spaces/underscores
            for (int i = 0; i < header.LastCellNum; i++)
            {
                ICell cell = header.GetCell(i);
                string value = cell == null ? string.Empty : Regex.Replace(formatter.FormatCellValue(cell), @"[\s_]+", "");

                foreach (string alias in aliases)
                {
                    string cleanAlias = Regex.Replace(alias, @"[\s_]+", "");
                    if (value.Equals(cleanAlias, StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }

            return -1;
        }
    }
}
