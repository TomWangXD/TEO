using NPOI.SS.Formula.Functions;
using TEO.Pages;

namespace TEO.Models
{
    public static class ApprovalSteps
    {
        public const string PLANNERS = "Planners";
        public const string EQUALITY = "Equality";
        public const string ENGINEERING = "Engineering";
        public const string R_AND_D = "R&D";

        public static IEnumerable<string> GetApprovalSteps()
        {
            return new List<string>
            {
                PLANNERS,
                EQUALITY,
                ENGINEERING,
                R_AND_D
            };
        }
    }
}
