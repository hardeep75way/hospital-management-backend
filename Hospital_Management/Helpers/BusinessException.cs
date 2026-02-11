namespace Hospital_Management.Helpers;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
