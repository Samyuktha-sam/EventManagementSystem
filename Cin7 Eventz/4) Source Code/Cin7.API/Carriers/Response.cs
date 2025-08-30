using System;

namespace Cin7.API
{
    public class Response<T>
    {
        #region " Properties "

        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        #endregion 

        #region " Constructors "

        public Response() 
        { 

        }

        public Response(T Data)
        {
            Success = true;
            Message = "The operation was completed successfully.";
            this.Data = Data;
        }

        public Response(Exception Ex)
        {
            Success = false;
            Message = Ex.Message;
        }

        #endregion
    }
}