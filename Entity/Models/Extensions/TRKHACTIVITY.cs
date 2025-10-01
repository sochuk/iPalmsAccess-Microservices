using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TRKHACTIVITY
    {

        private string _typeText = string.Empty;

        [NotMapped]
        public string TYPETEXT
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    value = value.ToLower().Trim();
                    if (value == "harian")
                    {
                        TYPEID = 0;
                        _typeText = "Harian";
                    }
                    else if (value == "borongan")
                    {
                        TYPEID = 1;
                        _typeText = "Borongan";
                    }
                    else if (value == "kontanan")
                    {
                        TYPEID = 2;
                        _typeText = "Kontanan";
                    }
                    else
                        _typeText = string.Empty;
                }

            }
            get => _typeText;
        }

        [NotMapped]
        public string UOM { get; set; }


    }
}
