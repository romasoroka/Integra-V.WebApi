using Integra_V.Application.Emails.Commands;
using Integra_V.Application.Services.Abstractions;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Integra_V.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(SendRequestCommand request)
        {
            var smtpSettings = _config.GetSection("SmtpSettings");

            var host = smtpSettings["Host"];
            var port = int.Parse(smtpSettings["Port"]);
            var username = smtpSettings["Username"];
            var password = smtpSettings["Password"];
            var toEmail = smtpSettings["ToEmail"];

            var subject = $"Нова заявка від {request.FirstName} {request.LastName}";

            var productsSection = string.Empty;

            if (request.ProductNames != null && request.ProductNames.Any())
            {
                var productsList = string.Join("", request.ProductNames.Select(p => $"<li style='margin-bottom:4px;'>{p}</li>"));
                productsSection = $@"
                            <h4 style='margin-top:20px;color:#333;'>Обрані товари:</h4>
                            <ul style='padding-left:20px;margin:0;'>{productsList}</ul>";
                                }

                                var body = $@"
                    <html>
                    <head>
                      <meta charset='UTF-8'>
                    </head>
                    <body style='font-family:Segoe UI, Arial, sans-serif; background-color:#f7f7f7; padding:20px;'>
                      <div style='max-width:600px; margin:0 auto; background-color:#ffffff; padding:20px; border-radius:8px; box-shadow:0 2px 5px rgba(0,0,0,0.1);'>
                        <h2 style='color:#2c3e50; text-align:center;'>Нове повідомлення з форми контакту</h2>
                        <p style='font-size:16px;'><strong>👤 Ім'я та прізвище:</strong> {request.FirstName} {request.LastName}</p>
                        <p style='font-size:16px;'><strong>📞 Телефон:</strong> {request.Phone}</p>
                        <p style='font-size:16px;'><strong>📧 Email:</strong> {request.Email}</p>
                        <p style='font-size:16px;'><strong>💬 Повідомлення:</strong></p>
                        <div style='background:#f1f1f1; padding:10px 15px; border-radius:5px; font-size:15px;'>{request.Message}</div>
                        {productsSection}
                        <hr style='margin-top:30px; border:none; border-top:1px solid #ddd;'/>
                        <p style='font-size:13px; color:#888; text-align:center;'>Це автоматичне повідомлення з вашого сайту</p>
                      </div>
                    </body>
                    </html>";

            using var smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(username),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
    }
