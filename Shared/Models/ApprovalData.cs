using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Models
{
    public class ApprovalData
    {

        public string ActivityID { get; set; }
        public string UIMenu { get; set; }
        public string ActionCode { get; set; }
        public string ApprovalNote { get; set; }

        public bool NewRecord { get; set; }

        public string WFFlag { get; set; }

        public bool SendNotifToNextApprovers { get; set; }
        public bool SendNotifToPrevApprovers { get; set; }
        public bool SendNotifToOwner { get; set; }

        public ApprovalData()
        {

            WFFlag = string.Empty;
            ActivityID = string.Empty;
            ApprovalNote = string.Empty;
            ActionCode = string.Empty;
        }
    }
}
