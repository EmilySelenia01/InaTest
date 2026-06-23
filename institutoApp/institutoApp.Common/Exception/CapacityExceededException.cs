using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Exception
{
    public class CapacityExceededException : System.Exception {
        
        public CapacityExceededException()
        {}

        public CapacityExceededException(string? message) : base(message)
        {}


    }//end CLASS

}//end NAMESPACE
