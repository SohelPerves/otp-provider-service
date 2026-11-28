namespace OtpProvider.WebApi.OtpSender
{
    public class SmsOtpSender : IOtpSender
    {
        public Task SendOtpAsync(
            string destination,
            string message)
        {
            Console.WriteLine(
                $"[SMS] OTP sent to {destination}: {message}");

            return Task.CompletedTask;
        }
    }
}