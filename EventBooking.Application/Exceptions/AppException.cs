namespace EventBooking.Application;

public class AppException(int code, string message) : Exception(message)
{
    public int Code { get; } = code;
}
