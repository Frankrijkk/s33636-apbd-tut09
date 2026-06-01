namespace apbd_s33636_tut09.Exceptions;

public class InvalidUrlException : Exception
{
    InvalidUrlException() { }
    public InvalidUrlException(string message) : base(message) { }
    public InvalidUrlException(string message, Exception inner) : base(message, inner) { }
}