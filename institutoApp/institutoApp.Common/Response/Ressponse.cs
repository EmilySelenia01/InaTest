using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Common.Response
{
    public class Ressponse<T>{
        public T Data { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool Success { get; set; }


    }//end CLASS

}//end NAMESPACE
