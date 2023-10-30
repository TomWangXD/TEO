using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TEO.Models
{
    public static class Statuses
    {
        public const string NEW = "New TEO";
        public const string SUBMITTED = "Submitted";
        public const string PENDING_ENGINEERING = "Pending Approval - Engineering";
        public const string PENDING_PRODUCTION = "Pending Approval - Production";
        public const string PENDING_R_AND_D = "Pending Approval - R&D";
        public const string PENDING_QUALITY = "Pending Approval - Quality";

        public const string APPROVED_ENGINEERING = "Approved - Engineering";
        public const string APPROVED_PRODUCTION = "Approved - Production";
        public const string APPROVED_R_AND_D = "Approved - R&D";
        public const string APPROVED_QUALITY = "Approved - Quality";

        public const string CLOSED = "Closed";
        public const string COMPLETE = "Complete";
        public const string APPROVED = "Approved";
        public const string REJECTED = "Rejected";
        public const string ACTIVE = "Active";
    }
}
