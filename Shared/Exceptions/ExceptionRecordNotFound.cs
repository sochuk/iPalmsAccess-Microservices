using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Exceptions
{
    public class ExceptionRecordNotFound:BaseException
    {
        public ExceptionRecordNotFound() : base("Data tidak ditemukan")
        {
            _code = 1099;
        }

        public ExceptionRecordNotFound(string message) : base($"Data {message} tidak ditemukan")
        {
            _code = 1099;
        }
    }
}
