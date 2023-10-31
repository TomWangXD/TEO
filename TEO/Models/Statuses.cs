using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TEO.Models
{
    public static class Statuses
    {
        public const string STATUS_PENDING_NEW = "Pending Approval - New";
        public const string STATUS_APPROVED_NEW = "Approved - New";
        public const string REJECTED = "Rejected - Pending Edit";
        public const string COMPLETED = "Completed";
        public const string ERROR = "Document Error";
        public const string APPROVED = "Approved";
        public const string CLOSED = "Closed";
    }
}
