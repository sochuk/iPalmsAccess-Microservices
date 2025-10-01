using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Exceptions
{
    public class ExceptionNoAuthorization : BaseException
    {
        public ExceptionNoAuthorization() : base("Anda tidak memiliki otorisasi ")
        {
            _code = 3001;
        }

        public ExceptionNoAuthorization(string txt) : base("Anda tidak memiliki otorisasi " + txt)
        {
            _code = 3001;
        }

    }
    public class ExceptionNoActionAccess:BaseException
    {
        public ExceptionNoActionAccess(string action) : base("Anda tidak memiliki otorisasi untuk melakukan " + action)
        {
            _code = 3002;
        }
    }

    public class ExceptionNoMenuAccess : BaseException
    {
        public ExceptionNoMenuAccess(string menu) : base("Anda tidak memiliki otorisasi untuk mengakses menu " + menu)
        {
            _code = 3003;
        }
    }

    public class ExceptionNoReportAccess : BaseException
    {
        public ExceptionNoReportAccess(string report) : base("Anda tidak memiliki otorisasi untuk mengakses  report " + report)
        {
            _code = 3004;
        }
    }

    public class ExceptionNoDivisionAccess : BaseException
    {
        public ExceptionNoDivisionAccess(string divisi) : base("Anda tidak memiliki access ke divisi " + divisi)
        {

        }
    }

    public class ExceptionNoUnitAccess : Exception
    {
        public ExceptionNoUnitAccess(string unit) : base("Anda tidak memiliki access ke unit " + unit)
        {

        }
    }
}
