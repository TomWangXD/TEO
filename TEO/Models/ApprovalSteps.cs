using NPOI.SS.Formula.Functions;
using TEO.Pages;

namespace TEO.Models
{
    public static class ApprovalSteps
    {
        public const string PRODUCTION = "Production";
        public const string QUALITY = "Quality";
        public const string ENGINEERING = "Engineering";
        public const string R_AND_D = "R&D";

        public static IEnumerable<string> GetApprovalSteps()
        {
            return new List<string>
            {
                PRODUCTION,
                QUALITY,
                ENGINEERING,
                R_AND_D
            };
        }
    }
}
