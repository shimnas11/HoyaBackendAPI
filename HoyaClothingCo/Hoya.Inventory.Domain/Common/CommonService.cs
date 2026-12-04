using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoya.Inventory.Domain.Common
{
    public static class CommonService
    {
        public static string GenerateInvoiceRef(string type)
        {
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");

            var randomPart = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();

            return $"{type}-{datePart}-{randomPart}";
        }
        public static class PerformanceDateRange
        {
            public static (DateTime Start, DateTime End) GetRange(
                string period,
                int? year)

            {
                var today = DateTime.Today;

                return period.ToLowerInvariant() switch
                {
                    "3months" => (
                        today.AddMonths(-3),
                        today.AddDays(1)),

                    "6months" => (
                        today.AddMonths(-6),
                        today.AddDays(1)),

                    "yearly" => GetFinancialYear(year ?? GetCurrentFinancialYear()),

                    _ => throw new ArgumentException("Invalid period.")
                };
            }

            private static (DateTime Start, DateTime End) GetFinancialYear(int year)
            {
                // FY26 = 01-Apr-2025 through 31-Mar-2026
                return (
                    new DateTime(year , 4, 1),
                    new DateTime(year+1, 4, 1));
            }

            private static int GetCurrentFinancialYear()
            {
                var today = DateTime.Today;
                return today.Month >= 4 ? today.Year : today.Year;
            }
        }
    }
}
