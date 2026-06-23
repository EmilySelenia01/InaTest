using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class InvalidFormatException : System.Exception {

        public InvalidFormatException()
        { }

        public InvalidFormatException(string? message) : base(message)
        { }


    }//end CLASS

}//end NAMESPACE
