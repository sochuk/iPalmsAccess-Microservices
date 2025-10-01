using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Exceptions
{
    public class ExceptionConfiguration:BaseException
    {
        public ExceptionConfiguration(string configkey) : base($"Konfigurasi ({configkey}) tidak valid, silakan hubungi IT Helpdesk")
        {
            _code = 8001;
        }
    }
}
