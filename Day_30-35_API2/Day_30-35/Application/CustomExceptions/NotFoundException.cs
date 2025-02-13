using Microsoft.AspNetCore.Http;

namespace Application.CustomExceptions
{
    public class NotFoundException : Exception
    {
        public int StatusCode = StatusCodes.Status404NotFound;
        public string ErrorMessage = "404 Not found";

        public NotFoundException(string message) : base(message) 
        {
            
        }
    }
}
