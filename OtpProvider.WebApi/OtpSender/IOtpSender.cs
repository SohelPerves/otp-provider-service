namespace OtpProvider.WebApi.OtpSender
{
    public interface IOtpSender
    {
        Task SendOtpAsync(
            string destination,
            string message);
    }
}