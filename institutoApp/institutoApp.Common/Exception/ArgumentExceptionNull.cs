using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class ArgumentExceptionNull : System.Exception {

        public ArgumentExceptionNull()
        { }

        public ArgumentExceptionNull(string? message) : base(message)
        { }


    }//end CLASS

}//end NAMESPACE
