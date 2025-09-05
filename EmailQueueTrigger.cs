using System.Text.Json;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using library_email_func.Models;
using library_email_func.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace library_email_func
{
    public class EmailQueueTrigger
    {
        private readonly ILogger<EmailQueueTrigger> _logger;
        private readonly EmailSender _emailSender;

        public EmailQueueTrigger(ILogger<EmailQueueTrigger> logger, EmailSender emailSender)
        {
            _logger = logger;
            _emailSender = emailSender;
        }

        [Function(nameof(EmailQueueTrigger))]
        public async Task Run(
            [ServiceBusTrigger("email-requests", Connection = "ServiceBusConnection")]
            ServiceBusReceivedMessage message,
            ServiceBusMessageActions messageActions)
        {
            try
            {
                string body = message.Body.ToString();
                //_logger.LogInformation("Received message: {body}", body);

                // Deserialize into EmailRequest
                var emailRequest = JsonSerializer.Deserialize<EmailRequest>(body);

                if (emailRequest != null)
                {
                    await _emailSender.SendEmailAsync(emailRequest.To, emailRequest.Subject, emailRequest.BodyHtml);
                    _logger.LogInformation("Email sent to {to}", emailRequest.To);
                }

                // Complete message after successful processing
                await messageActions.CompleteMessageAsync(message);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error processing Service Bus message {id}", message.MessageId);

                // Optionally dead-letter instead of abandon
                await messageActions.DeadLetterMessageAsync(message,null, "ProcessingFailed", ex.Message);
            }
        }
    }
}
