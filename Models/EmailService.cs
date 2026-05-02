using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Infinity_Edu.Models;

namespace infinity_Edu_Framework_.Services
{
    public class EmailService
    {
        private readonly string _host = ConfigurationManager.AppSettings["MailjetHost"];
        private readonly int _port = int.Parse(ConfigurationManager.AppSettings["MailjetPort"] ?? "587");
        private readonly string _user = ConfigurationManager.AppSettings["MailjetApiKey"];
        private readonly string _pass = ConfigurationManager.AppSettings["MailjetApiSecret"];
        private readonly string _fromEmail = ConfigurationManager.AppSettings["MailjetFromEmail"];
        private readonly string _fromName = ConfigurationManager.AppSettings["MailjetFromName"];
        private readonly string _adminTo = ConfigurationManager.AppSettings["AdminEmail"];

        private static string ToLocal(DateTime utc) =>
             utc.ToString("dd MMM yyyy");

        public async Task SendContactNotificationAsync(ContactMessage msg)
        {
            using (var client = BuildClient())
            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(_fromEmail, _fromName);
                mail.To.Add(_adminTo);
                mail.Subject = $"[Contact Form] {msg.Subject}";
                mail.IsBodyHtml = true;
                mail.Body = ContactAdminHtml(msg);
                await client.SendMailAsync(mail);
            }
        }

        public async Task SendAutoReplyAsync(ContactMessage msg)
        {
            using (var client = BuildClient())
            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(_fromEmail, _fromName);
                mail.To.Add(new MailAddress(msg.Email, msg.FullName));
                mail.Subject = "We have received your message – Infinity Medical Training";
                mail.IsBodyHtml = true;
                mail.Body = ContactAutoReplyHtml(msg);
                await client.SendMailAsync(mail);
            }
        }


        public async Task SendCareerNotificationAsync(CareerApplication app)
        {
            using (var client = BuildClient())
            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(_fromEmail, _fromName);
                mail.To.Add(_adminTo);
                mail.Subject = $"[Career Application] {app.FirstName} {app.LastName}";
                mail.IsBodyHtml = true;
                mail.Body = CareerAdminHtml(app);

                if (!string.IsNullOrEmpty(app.CVPath) && File.Exists(app.CVPath))
                    mail.Attachments.Add(new Attachment(app.CVPath)
                    {
                        Name = $"CV_{app.FirstName}_{app.LastName}{Path.GetExtension(app.CVPath)}"
                    });

                if (!string.IsNullOrEmpty(app.CoverLetterPath) && File.Exists(app.CoverLetterPath))
                    mail.Attachments.Add(new Attachment(app.CoverLetterPath)
                    {
                        Name = $"CoverLetter_{app.FirstName}_{app.LastName}{Path.GetExtension(app.CoverLetterPath)}"
                    });

                await client.SendMailAsync(mail);
            }
        }

        public async Task SendCareerAutoReplyAsync(CareerApplication app)
        {
            using (var client = BuildClient())
            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(_fromEmail, _fromName);
                mail.To.Add(new MailAddress(app.Email, $"{app.FirstName} {app.LastName}"));
                mail.Subject = "Your application has been received – Infinity Medical Training";
                mail.IsBodyHtml = true;
                mail.Body = CareerAutoReplyHtml(app);
                await client.SendMailAsync(mail);
            }
        }


        private SmtpClient BuildClient() => new SmtpClient(_host, _port)
        {
            Credentials = new NetworkCredential(_user, _pass),
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Timeout = 30000
        };


        private string ContactAdminHtml(ContactMessage msg) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><meta name=""viewport"" content=""width=device-width,initial-scale=1""/></head>
<body style=""margin:0;padding:0;background:#f0f0f0;font-family:'Segoe UI',Helvetica,Arial,sans-serif;"">
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""padding:40px 16px;"">
  <tr><td align=""center"">
    <table width=""580"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border:1px solid #e0e0e0;"">

      <tr>
        <td style=""border-top:3px solid #1a1a1a;padding:32px 40px 24px;"">
          <p style=""margin:0;font-size:11px;font-weight:600;color:#888888;letter-spacing:.1em;text-transform:uppercase;"">Infinity Medical Training</p>
          <h2 style=""margin:8px 0 0;font-size:22px;font-weight:600;color:#1a1a1a;letter-spacing:-.01em;"">New Contact Submission</h2>
        </td>
      </tr>

      <tr><td style=""padding:0 40px;""><div style=""height:1px;background:#e8e8e8;""></div></td></tr>

      <tr>
        <td style=""padding:28px 40px;"">
          <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
            {AdminRow("Full Name", msg.FullName)}
            {AdminRow("Email", msg.Email)}
            {AdminRow("Phone", msg.Phone)}
            {AdminRow("Subject", msg.Subject)}
            {AdminRow("Received", ToLocal(msg.SubmittedAt))}
          </table>

          <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""margin-top:24px;"">
            <tr>
              <td style=""padding-bottom:8px;"">
                <p style=""margin:0;font-size:10px;font-weight:700;color:#888888;letter-spacing:.1em;text-transform:uppercase;"">Message</p>
              </td>
            </tr>
            <tr>
              <td style=""border-left:2px solid #1a1a1a;padding:12px 16px;background:#fafafa;"">
                <p style=""margin:0;font-size:14px;color:#333333;line-height:1.75;"">{msg.Message.Replace("\n", "<br/>")}</p>
              </td>
            </tr>
          </table>
        </td>
      </tr>

      <tr>
        
      </tr>

    </table>
  </td></tr>
</table>
</body>
</html>";

        private string ContactAutoReplyHtml(ContactMessage msg) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><meta name=""viewport"" content=""width=device-width,initial-scale=1""/></head>
<body style=""margin:0;padding:0;background:#f0f0f0;font-family:'Segoe UI',Helvetica,Arial,sans-serif;"">
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""padding:40px 16px;"">
  <tr><td align=""center"">
    <table width=""580"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border:1px solid #e0e0e0;"">

      <tr>
        <td style=""border-top:3px solid #1a1a1a;padding:32px 40px 24px;"">
          <p style=""margin:0;font-size:11px;font-weight:600;color:#888888;letter-spacing:.1em;text-transform:uppercase;"">Infinity Medical Training</p>
          <h2 style=""margin:8px 0 0;font-size:22px;font-weight:600;color:#1a1a1a;letter-spacing:-.01em;"">Thank You for Reaching Out</h2>
        </td>
      </tr>

      <tr><td style=""padding:0 40px;""><div style=""height:1px;background:#e8e8e8;""></div></td></tr>

      <tr>
        <td style=""padding:28px 40px;"">
          <p style=""margin:0 0 16px;font-size:15px;color:#1a1a1a;"">Dear {msg.FullName},</p>
          <p style=""margin:0 0 16px;font-size:14px;color:#555555;line-height:1.75;"">
            We have received your message and will get back to you.
          </p>

          <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""margin:24px 0;border:1px solid #e8e8e8;"">
            <tr><td style=""padding:20px 24px;"">
              <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
                {AdminRow("Subject", msg.Subject)}
                {AdminRow("Sent", ToLocal(msg.SubmittedAt))}
              </table>
            </td></tr>
          </table>

          <p style=""margin:0 0 8px;font-size:14px;color:#555555;line-height:1.75;"">
            For urgent matters, please contact us at
            <a href=""mailto:info@infinity-edu.org"" style=""color:#1a1a1a;text-decoration:underline;"">info@infinity-edu.org</a>
          </p>
          <p style=""margin:24px 0 0;font-size:14px;color:#333333;"">
            Kind regards,<br/>
            <strong>Infinity Medical Training</strong>
          </p>
        </td>
      </tr>

      <tr>
        <td style=""padding:20px 40px;border-top:1px solid #e8e8e8;"">
          <p style=""margin:0;font-size:11px;color:#aaaaaa;"">© {DateTime.UtcNow.Year} Infinity Medical Training · Abu Dhabi, UAE · infinity-edu.org</p>
        </td>
      </tr>

    </table>
  </td></tr>
</table>
</body>
</html>";

        private string CareerAdminHtml(CareerApplication app) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><meta name=""viewport"" content=""width=device-width,initial-scale=1""/></head>
<body style=""margin:0;padding:0;background:#f0f0f0;font-family:'Segoe UI',Helvetica,Arial,sans-serif;"">
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""padding:40px 16px;"">
  <tr><td align=""center"">
    <table width=""580"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border:1px solid #e0e0e0;"">

      <tr>
        <td style=""border-top:3px solid #1a1a1a;padding:32px 40px 24px;"">
          <p style=""margin:0;font-size:11px;font-weight:600;color:#888888;letter-spacing:.1em;text-transform:uppercase;"">Infinity Medical Training</p>
          <h2 style=""margin:8px 0 0;font-size:22px;font-weight:600;color:#1a1a1a;letter-spacing:-.01em;"">New Career Application</h2>
        </td>
      </tr>

      <tr><td style=""padding:0 40px;""><div style=""height:1px;background:#e8e8e8;""></div></td></tr>

      <tr>
        <td style=""padding:28px 40px;"">
          <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
            {AdminRow("Full Name", $"{app.FirstName} {app.LastName}")}
            {AdminRow("Email", app.Email)}
            {AdminRow("Phone", app.Phone)}
            {AdminRow("Gender", app.Gender)}
            {AdminRow("Marital Status", app.MaritalStatus)}
            {AdminRow("Submitted", ToLocal(app.SubmittedAt))}
          </table>

          
        </td>
      </tr>

      <tr>
       
      </tr>

    </table>
  </td></tr>
</table>
</body>
</html>";

        private string CareerAutoReplyHtml(CareerApplication app) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><meta name=""viewport"" content=""width=device-width,initial-scale=1""/></head>
<body style=""margin:0;padding:0;background:#f0f0f0;font-family:'Segoe UI',Helvetica,Arial,sans-serif;"">
<table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""padding:40px 16px;"">
  <tr><td align=""center"">
    <table width=""580"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border:1px solid #e0e0e0;"">

      <tr>
        <td style=""border-top:3px solid #1a1a1a;padding:32px 40px 24px;"">
          <p style=""margin:0;font-size:11px;font-weight:600;color:#888888;letter-spacing:.1em;text-transform:uppercase;"">Infinity Medical Training</p>
          <h2 style=""margin:8px 0 0;font-size:22px;font-weight:600;color:#1a1a1a;letter-spacing:-.01em;"">Application Received</h2>
        </td>
      </tr>

      <tr><td style=""padding:0 40px;""><div style=""height:1px;background:#e8e8e8;""></div></td></tr>

      <tr>
        <td style=""padding:28px 40px;"">
          <p style=""margin:0 0 16px;font-size:15px;color:#1a1a1a;"">Dear {app.FirstName} {app.LastName},</p>
          <p style=""margin:0 0 16px;font-size:14px;color:#555555;line-height:1.75;"">
            Thank you for your interest in joining Infinity Medical Training. We have successfully received your application and attached documents.
          </p>
          <p style=""margin:0 0 16px;font-size:14px;color:#555555;line-height:1.75;"">
            Our HR team will carefully review your profile. Should your qualifications align with our current openings.
          </p>
          <p style=""margin:0 0 24px;font-size:14px;color:#555555;line-height:1.75;"">
            If you have any questions in the meantime, please do not hesitate to reach us at
            <a href=""mailto:info@infinity-edu.org"" style=""color:#1a1a1a;text-decoration:underline;"">info@infinity-edu.org</a>
          </p>
          <p style=""margin:0;font-size:14px;color:#333333;"">
            Sincerely,<br/>
            <strong>HR Department</strong><br/>
            Infinity Medical Training
          </p>
        </td>
      </tr>

      <tr>
        <td style=""padding:20px 40px;border-top:1px solid #e8e8e8;"">
          <p style=""margin:0;font-size:11px;color:#aaaaaa;"">© {DateTime.UtcNow.Year} Infinity Medical Training · Abu Dhabi, UAE · infinity-edu.org</p>
        </td>
      </tr>

    </table>
  </td></tr>
</table>
</body>
</html>";


        private string AdminRow(string label, string value) => $@"
<tr>
  <td style=""padding:8px 0;border-bottom:1px solid #f0f0f0;width:130px;vertical-align:top;"">
    <p style=""margin:0;font-size:11px;font-weight:600;color:#888888;letter-spacing:.07em;text-transform:uppercase;"">{label}</p>
  </td>
  <td style=""padding:8px 0 8px 16px;border-bottom:1px solid #f0f0f0;vertical-align:top;"">
    <p style=""margin:0;font-size:14px;color:#1a1a1a;"">{value}</p>
  </td>
</tr>";
    }
}