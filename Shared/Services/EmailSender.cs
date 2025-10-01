using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;

namespace iPalmsAccess.Shared.Services
{
    public interface IEmailSender
    {
        Task<bool> SendEmailAsync(MailMessage message);
        bool SendEmail(MailMessage message);
    }
    public class EmailSender : IEmailSender
    {

        readonly IOptions<AppSetting> _config;
        private SmtpClient _smtpClient;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IOptions<AppSetting> config, ILogger<EmailSender> logger)
        {
            _config = config;
            _smtpClient = new SmtpClient(_config.Value.SmtpHost, _config.Value.SmtpPort);

            string enctyptionKey = _config.Value.ConfigEncrytionKey;
            string smtpUser = _config.Value.SmtpUser, smtpPassword = _config.Value.SmtpPassword;
            if (!string.IsNullOrWhiteSpace(smtpUser))
                smtpUser = PMSEncryption.Decrypt(smtpUser, enctyptionKey);
            if (!string.IsNullOrWhiteSpace(smtpPassword))
                smtpPassword = PMSEncryption.Decrypt(smtpPassword, enctyptionKey);

            if (string.IsNullOrWhiteSpace(smtpUser))
                _smtpClient.UseDefaultCredentials = true;
            else
            {
                _smtpClient.UseDefaultCredentials = false;
                _smtpClient.Credentials = new NetworkCredential(smtpUser, smtpPassword);
            }

            _smtpClient.EnableSsl = _config.Value.SmtpUseSsl;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(MailMessage message)
        {
            bool result = false;
            message.From = new MailAddress(_config.Value.SmtpSenderAddress, _config.Value.SmtpSenderName);
            try
            {
                _logger.LogInformation("[Start]send email to " + message.To[0].Address);
                await _smtpClient.SendMailAsync(message);
                _logger.LogInformation("[Finish]send email to " + message.To[0].Address);
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("[Error]send email to " + message.To[0].Address + ":" + ex.Message);
            }
            return result;
        }


        public bool SendEmail(MailMessage message)
        {
            bool result = false;
            message.From = new MailAddress(_config.Value.SmtpSenderAddress, _config.Value.SmtpSenderName);
            try
            {
                _logger.LogInformation("[Start]send email to " + message.To[0].Address);
                _smtpClient.Send(message);
                _logger.LogInformation("[Finish]send email to " + message.To[0].Address);
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError("[Error]send email to " + message.To[0].Address + ":" + ex.Message);
            }
            return result;
        }
    }
    #region EMAIL SENDER LAMA
    //public interface IEmailSender
    //{
    //    Task<bool> SendEmailAsync(MailMessage message);
    //    bool SendEmail(MailMessage message);
    //    Task<bool> SendEmailAsync(string subject, string body, bool isHtml, List<InternetAddress> to, List<InternetAddress> cc, List<InternetAddress> bcc);

    //    bool SendEmail(string subject, string body, bool isHtml, List<InternetAddress> to, List<InternetAddress> cc, List<InternetAddress> bcc);
    //}
    //public class EmailSender:IEmailSender
    //{

    //    readonly IOptions<AppSetting> _config;
    //    //private SmtpClient _smtpClient;
    //    private MailKit.Net.Smtp.SmtpClient _smtpSender;
    //    private readonly ILogger<EmailSender> _logger;
    //    private string _smtpUser = string.Empty;
    //    private string _smtpPassword = string.Empty;

    //    public EmailSender(IOptions<AppSetting> config, ILogger<EmailSender> logger)
    //    {
    //        _config = config;
    //        //_smtpClient = new SmtpClient(_config.Value.SmtpHost,_config.Value.SmtpPort);
    //        _smtpSender = new MailKit.Net.Smtp.SmtpClient();
    //        _smtpSender.CheckCertificateRevocation = false;
    //        _smtpSender.ServerCertificateValidationCallback = (s, c, h, e) => true;

    //        string enctyptionKey = _config.Value.ConfigEncrytionKey;
    //        _smtpUser = _config.Value.SmtpUser;
    //        _smtpPassword = _config.Value.SmtpPassword;
    //        if (!string.IsNullOrWhiteSpace(_smtpUser))
    //            _smtpUser = PMSEncryption.Decrypt(_smtpUser, enctyptionKey);            
    //        if (!string.IsNullOrWhiteSpace(_smtpPassword))
    //            _smtpPassword = PMSEncryption.Decrypt(_smtpPassword, enctyptionKey);


    //        _logger = logger;
    //    }

    //    //public async Task<bool> SendEmailAsync(MailMessage message)
    //    //{
    //    //    bool result = false;            
    //    //    message.From = new MailAddress(_config.Value.SmtpSenderAddress, _config.Value.SmtpSenderName);
    //    //    try
    //    //    {
    //    //        _logger.LogInformation("[Start]send email to " + message.To[0].Address);
    //    //        await SendEmail2Async(message);
    //    //        _logger.LogInformation("[Finish]send email to " + message.To[0].Address);
    //    //        result = true;
    //    //    }
    //    //    catch(Exception ex) 
    //    //    {
    //    //        _logger.LogError("[Error]send email to " + message.To[0].Address + ":" + ex.Message);
    //    //    }
    //    //    return result;
    //    //}


    //    //public bool SendEmail(MailMessage message)
    //    //{
    //    //    bool result = false;
    //    //    message.From = new MailAddress(_config.Value.SmtpSenderAddress, _config.Value.SmtpSenderName);
    //    //    try
    //    //    {
    //    //        _logger.LogInformation("[Start]send email to " + message.To[0].Address);
    //    //        _smtpClient.Send(message);
    //    //        _logger.LogInformation("[Finish]send email to " + message.To[0].Address);
    //    //        result = true;
    //    //    }
    //    //    catch(Exception ex) 
    //    //    {
    //    //        _logger.LogError("[Error]send email to " + message.To[0].Address + ":" + ex.Message);
    //    //    }
    //    //    return result;
    //    //}


    //    public async Task<bool> SendEmailAsync(MailMessage message)
    //    {

    //        int trialCount = 0;
    //        while (trialCount <= 3)
    //        {
    //            trialCount++;
    //            try
    //            {

    //                var mail = new MimeMessage();

    //                #region Sender / Receiver
    //                // Sender
    //                mail.From.Add(new MailboxAddress(Encoding.ASCII, _config.Value.SmtpSenderName, _config.Value.SmtpSenderAddress));
    //                mail.Sender = new MailboxAddress(Encoding.ASCII, _config.Value.SmtpSenderName, _config.Value.SmtpSenderAddress);

    //                // Receiver
    //                foreach (var mailAddress in message.To)
    //                    mail.To.Add(new MailboxAddress(Encoding.ASCII, mailAddress.DisplayName, mailAddress.Address));
    //                #endregion



    //                #region Content

    //                // Add Content to Mime Message
    //                var body = new BodyBuilder();
    //                mail.Subject = message.Subject;
    //                body.HtmlBody = message.Body;
    //                mail.Body = body.ToMessageBody();

    //                #endregion

    //                #region Send Mail

    //                if (!_smtpSender.IsConnected)
    //                {
    //                    if (_config.Value.SmtpUseSsl)
    //                    {

    //                        await _smtpSender.ConnectAsync(_config.Value.SmtpHost, _config.Value.SmtpPort, SecureSocketOptions.SslOnConnect);
    //                    }
    //                    else
    //                    {
    //                        await _smtpSender.ConnectAsync(_config.Value.SmtpHost, _config.Value.SmtpPort,SecureSocketOptions.StartTls);
    //                    }
    //                }

    //                if (!_smtpSender.IsAuthenticated)
    //                {
    //                    if (!string.IsNullOrWhiteSpace(_smtpUser) && !string.IsNullOrWhiteSpace(_smtpPassword))
    //                    {
    //                        await _smtpSender.AuthenticateAsync(_smtpUser, _smtpPassword);
    //                    }
    //                }
    //                await _smtpSender.SendAsync(mail);
    //                trialCount = 9999;
    //                #endregion
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError("[Error]send email to " + message.To[0].Address + ":" + ex.Message);
    //            }

    //        }

    //        if (_smtpSender.IsConnected) await _smtpSender.DisconnectAsync(true);
    //        return true;


    //    }

    //    public bool SendEmail(MailMessage message)
    //    {
    //        return SendEmailAsync(message).GetAwaiter().GetResult();
    //    }
    //    public async Task<bool> SendEmailAsync(string subject, string body, bool isHtml, List<InternetAddress> to, List<InternetAddress> cc, List<InternetAddress> bcc)
    //    {
    //        int trialCount = 0;
    //        while (trialCount <= 3)
    //        {
    //            trialCount++;

    //            try
    //            {
    //                var mail = new MimeMessage { Subject = subject };


    //                #region Sender / Receiver
    //                // Sender
    //                mail.From.Add(new MailboxAddress(Encoding.ASCII, _config.Value.SmtpSenderName, _config.Value.SmtpSenderAddress));
    //                mail.Sender = new MailboxAddress(Encoding.ASCII, _config.Value.SmtpSenderName, _config.Value.SmtpSenderAddress);


    //                // Receiver
    //                if (to != null && to.Any())
    //                {
    //                    mail.To.AddRange(to);
    //                }
    //                if (cc != null && cc.Any())
    //                {
    //                    mail.Cc.AddRange(cc);
    //                }
    //                if (bcc != null && bcc.Any())
    //                {
    //                    mail.Bcc.AddRange(bcc);
    //                }


    //                #endregion



    //                #region Content

    //                // Add Content to Mime Message
    //                var bodyBuilder = new BodyBuilder();

    //                if (isHtml)
    //                    bodyBuilder.HtmlBody = body;
    //                else
    //                    bodyBuilder.TextBody = body;
    //                mail.Body = bodyBuilder.ToMessageBody();

    //                #endregion

    //                #region Send Mail


    //                if (!_smtpSender.IsConnected)
    //                {
    //                    if (_config.Value.SmtpUseSsl)
    //                    {

    //                        await _smtpSender.ConnectAsync(_config.Value.SmtpHost, _config.Value.SmtpPort, SecureSocketOptions.SslOnConnect);
    //                    }
    //                    else
    //                    {
    //                        await _smtpSender.ConnectAsync(_config.Value.SmtpHost, _config.Value.SmtpPort);
    //                    }
    //                }
    //                if (!_smtpSender.IsAuthenticated)
    //                {
    //                    if (!string.IsNullOrWhiteSpace(_smtpUser) && !string.IsNullOrWhiteSpace(_smtpPassword))
    //                    {
    //                        await _smtpSender.AuthenticateAsync(_smtpUser, _smtpPassword);
    //                    }
    //                }

    //                await _smtpSender.SendAsync(mail);

    //                trialCount = 9999;
    //                #endregion
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError("[Error]send email : " + ex.Message);
    //            }
    //        }
    //        if (_smtpSender.IsConnected) await _smtpSender.DisconnectAsync(true);
    //        return true;
    //    }


    //    public bool SendEmail(string subject, string body, bool isHtml, List<InternetAddress> to, List<InternetAddress> cc, List<InternetAddress> bcc)
    //    {

    //        return SendEmailAsync(subject,body,isHtml,to,cc,bcc).GetAwaiter().GetResult();
    //    }
    //}
    #endregion
}
