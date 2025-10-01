using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Shared.Exceptions
{
    public class BaseException : Exception
    {
        protected int _code { get; set; }

        public int Code { get { return _code; } }
        public BaseException() : base()
        {
            _code = -1;
        }

        public BaseException(string message) : base(message)
        {
            _code = -1;
        }

        public BaseException(string message, int code) : base(message)
        {
            _code = code;
        }

        

        public BaseException(Exception exception):base(GetAllExceptionMessage(exception))
        {   
        }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static string GetAllExceptionMessage(Exception ex)
        {
            if (ex.InnerException == null)
                return ex.Message;
            else
                return ex.Message + "\r\n" + GetAllExceptionMessage(ex.InnerException);
        }
    }
}
