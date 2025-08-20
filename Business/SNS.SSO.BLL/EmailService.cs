using Microsoft.AspNet.Identity;
using SNS.AUD.Config;
using SNS.Utils.Encryption;
using System.IO;
using System.Threading.Tasks;

namespace SNS.SSO.BLL
{
    public class EmailService : IIdentityMessageService
    {
        protected static EmailServiceConfig Config;


        public EmailService(string path)
        {
            Config = EmailServiceConfig.GetConfiguration(Path.Combine(path, "SNS.AUD.config"));
        }

        public Task SendAsync(IdentityMessage message)
        {
            System.Net.Mail.SmtpClient client =
                new System.Net.Mail.SmtpClient(Config.SmtpClient);

            client.Port = Config.Port;
            client.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = Config.UseDefaultCredentials;

            if (!client.UseDefaultCredentials)
            {
                System.Net.NetworkCredential credentials =
                    new System.Net.NetworkCredential(
                        RijndaelEncript.Decrypt(Config.CredentialUserName),
                        RijndaelEncript.Decrypt(Config.CredentialPassword));
                client.Credentials = credentials;
            }

            client.EnableSsl = Config.EnableSsl;

            // Create the message:
            var mail = new System.Net.Mail.MailMessage(Config.ReplyAddress, message.Destination);
            mail.IsBodyHtml = true;
            mail.Subject = message.Subject;
            mail.Body = message.Body;

            // Send:
            return client.SendMailAsync(mail);
        }

    }
}
