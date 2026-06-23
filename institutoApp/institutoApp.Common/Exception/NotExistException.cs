using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class NotExistException : System.Exception {

        public NotExistException()
        { }

        public NotExistException(string? message) : base(message)
        { }


    }//end CLASS

}//end NAMESPACE