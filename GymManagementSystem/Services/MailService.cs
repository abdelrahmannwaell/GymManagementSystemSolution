using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.Settings;
using GymManagementSystemOnline.Templates;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using IMailService = GymManagementSystemOnline.Services.Contract.IMailService;

namespace GymManagementSystemOnline.Services
{
    public class MailService : IMailService
    {
        private readonly MailSettings _Settings;
        public MailService(IOptions<MailSettings> options)
        {
            _Settings = options.Value;
            
        }
        public async Task SendEmail(Email email)
        {
            //1-Build Email Message [from-to-body-subject]

            //Mime Message :multi purpose mail extensions
            var mail = new MimeMessage();
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.From.Add(new MailboxAddress(_Settings.DisplayName,_Settings.Email));
            mail.Subject = email.Subject;
            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };

            //2-smtp.gmail.com :connect-authenticate-sendEmail-disconnect [dispose]

            //2.1-Create object
            using var smtp = new SmtpClient();

            //2.2-Connect email sending server
            await smtp.ConnectAsync(_Settings.Host, _Settings.Port,  MailKit.Security.SecureSocketOptions.StartTls);


            //2.3-Authenticate 
            await smtp.AuthenticateAsync(_Settings.Email, _Settings.Password);

            //2.4 Send Email

            await smtp.SendAsync(mail);

            //2.5 Disconnect email sending server
            await smtp.DisconnectAsync(true);

        }
    }
}
