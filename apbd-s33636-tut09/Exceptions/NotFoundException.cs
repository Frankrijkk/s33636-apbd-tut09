using Microsoft.AspNetCore.Http.HttpResults;

namespace apbd_s33636_tut09.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException()
    {
    }
    public NotFoundException(string message) : base(message)
    {
    }
}