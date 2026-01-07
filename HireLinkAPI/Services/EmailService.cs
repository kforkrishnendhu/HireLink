namespace HireLinkAPI.Services
{
	public class EmailService : IEmailService
	{
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine("Email sending started..");
            var emailSettings = _configuration.GetSection("EmailSettings");

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["SenderEmail"]));
            // email.To.Add(new MailboxAddress("", to));
            email.To.Add(new MailboxAddress("", "kforkrishnendhu@gmail.com"));
            email.Subject = subject;

            email.Body = new TextPart("html") { Text = body };

            using var smtp = new SmtpClient();
            Console.WriteLine("Connecting to smtp");
            await smtp.ConnectAsync(emailSettings["SmtpServer"], int.Parse(emailSettings["Port"]!), MailKit.Security.SecureSocketOptions.StartTls);
            Console.WriteLine("Authenticating");
            await smtp.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["Password"]);
            Console.WriteLine("Sending email");
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        } 
    }
}

