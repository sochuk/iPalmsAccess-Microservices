using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class WPJOURNAL
    {
        public string Doc_Date_SAP 
        { 
            get 
            {
                DateTime date = DateTime.Now;
                if (DateTime.TryParseExact(Doc_Date,"yyyyMMdd", CultureInfo.InvariantCulture,DateTimeStyles.None, out date))
                {
                    return $"{date:dd.MM.yyyy}";
                }
                return string.Empty;
            } 
        }
        public string Posting_Date_SAP 
        {
            get
            {
                DateTime date = DateTime.Now;
                if (DateTime.TryParseExact(Posting_Date, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return $"{date:dd.MM.yyyy}";
                }
                return string.Empty;
            }
        }


    }
}
