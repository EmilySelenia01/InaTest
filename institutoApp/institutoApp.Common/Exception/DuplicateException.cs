using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class DuplicateException : System.Exception {
      
        public DuplicateException()
        {}

        public DuplicateException(string? message) : base(message)
        {}


    }//end CLASS

}//end NAMESPACE
