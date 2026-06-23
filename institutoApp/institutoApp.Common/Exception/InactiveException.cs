using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class InactiveException : System.Exception {

        public InactiveException()
        { }

        public InactiveException(string? message) : base(message)
        { }


    }//end CLASS

}//end NAMESPACE