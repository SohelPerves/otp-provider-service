namespace WebApi.Practice.Services
{
    public abstract class BaseEmailService : IEmailService
    {
        public async Task SendEmailAsync(
            string to,
            string subject,
            string body)
        {
            var formattedBody = FormatBody(body);

            Log(to, subject);

            await SendAsync(to, subject, formattedBody);
        }

        protected abstract Task SendAsync(
            string to,
            string subject,
            string formattedBody);

        protected virtual string FormatBody(string body)
        {
            return $"[Formatted Email Body]: {body}";
        }

        protected void Log(string to, string subject)
        {
            Console.WriteLine(
                $"[Email Log] Sending to {to} with subject: {subject}");
        }
    }
}