using Microsoft.AspNetCore.Mvc;

namespace apbd_s33636_tut09.Exceptions;



public class NotGradedException : Exception
{
    public NotGradedException() { }
    public NotGradedException(string message) : base(message) { }
}