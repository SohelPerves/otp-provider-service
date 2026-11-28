using WebApi.Practice.Services;

namespace OtpProvider.WebApi.OtpSender
{
    public class EmailOtpSender : IOtpSender
    {
        private readonly IEmailService _emailService;

        public EmailOtpSender(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task SendOtpAsync(
            string destination,
            string message)
        {
            await _emailService.SendEmailAsync(
                destination,
                "Your OTP Code",
                message);
        }
    }
}