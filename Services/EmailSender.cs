using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace library_email_func.Services
{
    public class EmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string bodyHtml)
        {
            string smtpHost = _config["SmtpHost"];
            int smtpPort = int.Parse(_config["SmtpPort"]);
            string smtpUser = _config["SmtpUser"];
            string smtpPass = _config["SmtpPass"];
            string fromEmail = _config["FromEmail"];

            using (var client = new SmtpClient(smtpHost, smtpPort))
            {
                client.Credentials = new NetworkCredential(smtpUser, smtpPass);
                client.EnableSsl = true;

                var mail = new MailMessage(fromEmail, to, subject, bodyHtml);
                mail.IsBodyHtml = true;

                await client.SendMailAsync(mail);
            }
        }
    }
}


//SampleActivity local.settings.json
//{
//    "IsEncrypted": false,
//  "Values": {
//        "AzureWebJobsStorage": "UseDevelopmentStorage=true",
//    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
//    "ServiceBusConnection": "",

//    // SMTP Config
//    "SmtpHost": "smtp.gmail.com",
//    "SmtpPort": "587",
//    "SmtpUser": "vedantp9@gmail.com",
//    "SmtpPass": "",
//    "FromEmail": "vedantp9@gmail.com"
//  }
//}
