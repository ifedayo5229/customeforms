using System;
using System.Collections.Generic;
using CustomerForms.Core.Utilities;
using System.Net;

namespace CustomerForms.Core.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message) : base(message)
        {
            httpStatusCode = HttpStatusCode.BadRequest;
            Code = ResponseCodes.BadReqeust;
        }
    }
}
