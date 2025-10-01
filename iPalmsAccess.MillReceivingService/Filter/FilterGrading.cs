using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared;
using iPalmsAccess.Shared.Base;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Shared.Utilities;
using System.Linq.Expressions;

namespace iPalmsAccess.MillReceivingService.Filter
{
    public class FilterGrading: BaseFilter<TGRADING>
    {
        public string Id { get; set; } = string.Empty;
        private List<string> _Ids = new List<string>();
        public List<string> Ids
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Id))
                    return _Ids;
                if (StandardUtility.IsEmptyList(_Ids))
                    return new List<string> { Id };
                return _Ids.Union(new List<string> { Id }).Distinct().ToList();
            }
            set { _Ids = value; }
        }

        public DateTime StartDate { get; set; } = new DateTime();
        public DateTime EndDate { get; set; } = new DateTime();

        public string DivisionID { get; set; } = string.Empty;

        private List<string> _divisionIDs = new List<string>();
        public List<string> DivisionIDs
        {
            get
            {
                if (string.IsNullOrWhiteSpace(DivisionID))
                    return _divisionIDs;
                if (StandardUtility.IsEmptyList(_divisionIDs))
                    return new List<string> { DivisionID };
                return _divisionIDs.Union(new List<string> { DivisionID }).Distinct().ToList();
            }
            set { _divisionIDs = value; }
        }

        public string UnitID { get; set; } = string.Empty;
        private List<string> _unitIDs = new List<string>();
        public List<string> UnitIDs
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UnitID))
                    return _unitIDs;
                if (StandardUtility.IsEmptyList(_unitIDs))
                    return new List<string> { UnitID };
                return _unitIDs.Union(new List<string> { UnitID }).Distinct().ToList();
            }
            set { _unitIDs = value; }
        }

        public string RecordStatus { get; set; } = string.Empty;
        private List<string> _recordStatuses = new List<string>();
        public List<string> RecordStatuses
        {
            get
            {
                if (string.IsNullOrWhiteSpace(RecordStatus))
                    return _recordStatuses;
                if (StandardUtility.IsEmptyList(_recordStatuses))
                    return new List<string> { RecordStatus };
                return _recordStatuses.Union(new List<string> { RecordStatus }).Distinct().ToList();
            }
            set { _recordStatuses = value; }
        }

        public override Expression<Func<TGRADING, bool>> BuildEntityPredicate()
        {
            var criteria = base.BuildEntityPredicate();

            if (!StandardUtility.IsEmptyList(Ids))
                criteria = criteria.And(d => Ids.Contains(d.SPBNO));
            
            if (!StandardUtility.IsEmptyList(RecordStatuses))
                criteria = criteria.And(d => RecordStatuses.Contains(d.STATUS));
            else
                criteria = criteria.And(d => d.STATUS.Equals(Constants.TransactionStatusApproved));

            DateTime nullDate = new DateTime(),
                startDate = StartDate,
                endDate = EndDate;

            if (startDate == nullDate && endDate == nullDate)
            {
                //Default Last Month
                startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                endDate = startDate.AddMonths(1).AddDays(-1);
            }
            else if (StartDate == nullDate)
            {
                startDate = EndDate;
                endDate = EndDate;
            }
            else if (EndDate == nullDate)
            {
                startDate = StartDate;
                endDate = StartDate;
            }
            else
            {
                startDate = StartDate;
                endDate = EndDate;
            }

            criteria = criteria.And(d => d.DATE.Date >= startDate.Date && d.DATE.Date <= endDate.Date);

            if (!string.IsNullOrWhiteSpace(SearchTerm))
                criteria = criteria.And(d => d.SPBNO.Contains(SearchTerm)
                                        || d.ID.Contains(SearchTerm));

            return criteria;
        }
    }
}
