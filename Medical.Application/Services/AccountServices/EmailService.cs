using Medical.Application.Interfaces.IAccountServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.AccountServices
{
    public class EmailService : IEmailService
    {
        public async Task SendAsync(string to, string subject, string body)
        {
            var mail = new MailMessage("noreply@medical.com", to, subject, body);

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("walidmahermamdoohhassan@gmail.com", "oryq jqnn dsko ubiw\r\n"),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
