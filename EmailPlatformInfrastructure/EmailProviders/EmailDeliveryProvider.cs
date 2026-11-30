
using System.Text.RegularExpressions;
using EmailPlatform.Application.Interfaces;
using EmailPlatform.Application.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EmailPlatform.Infrastructure.EmailProviders;

public class EmailDeliveryProvider : IEmailProvider
{
    private readonly EmailDeliveryOptions _options;
    private readonly ILogger<EmailDeliveryProvider> _logger;
    private readonly IStalwartWebhookEventRepository _stalwartWebhookEventRepository;

    public EmailDeliveryProvider(
        IOptions<EmailDeliveryOptions> options,
        ILogger<EmailDeliveryProvider> logger,
        IStalwartWebhookEventRepository stalwartWebhookEventRepository)
    {
        _options = options.Value;
        _logger = logger;
        _stalwartWebhookEventRepository = stalwartWebhookEventRepository;
    }

    public string Name => "emaildelivery";

    public async Task<EmailSendResult> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient();

        try
        {
            var mimeMessage = new MimeMessage();

            var fromAddress = string.IsNullOrWhiteSpace(message.From)
                ? _options.FromAddress
                : message.From;

            mimeMessage.From.Add(
                new MailboxAddress(_options.FromName, fromAddress));

            mimeMessage.To.Add(MailboxAddress.Parse(message.To));
            mimeMessage.Subject = message.Subject;

            if (!string.IsNullOrWhiteSpace(message.TransactionalTag))
            {
                mimeMessage.Headers.Add(
                    "X-Transactional-Tag",
                    message.TransactionalTag);
            }

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = message.HtmlBody,
                TextBody = message.TextBody
            };

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            // TEMPORARY: Bypass certificate validation for testing only.
            client.ServerCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                SecureSocketOptions.SslOnConnect,
                cancellationToken);

            await client.AuthenticateAsync(
                _options.Username,
                _options.Password,
                cancellationToken);

            // Stalwart's SMTP response may contain the queue ID.
            var smtpResponse = await client.SendAsync(
                mimeMessage,
                cancellationToken);

            _logger.LogInformation(
                "Stalwart SMTP response for EmailJob {EmailJobId}: {Response}",
                message.EmailJobId,
                smtpResponse);

            string? queueId = TryExtractQueueId(smtpResponse);

            if (!string.IsNullOrWhiteSpace(queueId))
            {
                try
                {
                    // Persist the relationship through the repository.
                    await _stalwartWebhookEventRepository.AddSubmissionAsync(
                        message.EmailJobId,
                        queueId,
                        cancellationToken);

                    _logger.LogInformation(
                        "Stalwart QueueId {QueueId} linked to EmailJob {EmailJobId}",
                        queueId,
                        message.EmailJobId);
                }
                catch (Exception ex)
                {
                    // SMTP already accepted the email. Do not report a send
                    // failure here, because the caller might retry and send
                    // the same email again.
                    _logger.LogError(
                        ex,
                        "Email was accepted by Stalwart, but saving its queue tracking record failed. " +
                        "QueueId={QueueId}, EmailJobId={EmailJobId}",
                        queueId,
                        message.EmailJobId);
                }
            }
            else
            {
                _logger.LogWarning(
                    "Email was accepted by Stalwart, but its QueueId could not be extracted. " +
                    "EmailJobId={EmailJobId}, SMTP response={Response}",
                    message.EmailJobId,
                    smtpResponse);
            }

            await client.DisconnectAsync(
                true,
                cancellationToken);

            return new EmailSendResult
            {
                Success = true,
                IsAccepted = true,
                ProviderMessageId = queueId ?? mimeMessage.MessageId
            };
        }
        catch (SmtpCommandException ex)
        {
            _logger.LogError(
                ex,
                "EmailDelivery SMTP command failed. " +
                "EmailJobId={EmailJobId}, StatusCode={StatusCode}",
                message.EmailJobId,
                ex.StatusCode);

            return new EmailSendResult
            {
                Success = false,
                IsTransient = IsTransient(ex.StatusCode),
                ErrorCode = ex.StatusCode.ToString(),
                ErrorMessage = ex.Message
            };
        }
        catch (SmtpProtocolException ex)
        {
            _logger.LogError(
                ex,
                "EmailDelivery SMTP protocol failed. EmailJobId={EmailJobId}",
                message.EmailJobId);

            return new EmailSendResult
            {
                Success = false,
                IsTransient = true,
                ErrorCode = "SMTP_PROTOCOL_ERROR",
                ErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "EmailDelivery SMTP unexpected error. EmailJobId={EmailJobId}",
                message.EmailJobId);

            return new EmailSendResult
            {
                Success = false,
                IsTransient = true,
                ErrorCode = "SMTP_ERROR",
                ErrorMessage = ex.Message
            };
        }
    }

    private static string? TryExtractQueueId(string smtpResponse)
    {
        if (string.IsNullOrWhiteSpace(smtpResponse))
            return null;

        // Expected format must be confirmed against the actual Stalwart
        // response logged above.
        var match = Regex.Match(
            smtpResponse,
            @"Message queued with id\s+<?([0-9a-fA-F]+)>?",
            RegexOptions.IgnoreCase);

        if (!match.Success)
            return null;

        var queueIdHex = match.Groups[1].Value;

        try
        {
            // Convert hexadecimal SMTP queue ID to the decimal format
            // used by the Stalwart webhook payload.
            return Convert.ToUInt64(queueIdHex, 16).ToString();
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    private static bool IsTransient(SmtpStatusCode statusCode)
    {
        return statusCode switch
        {
            SmtpStatusCode.ServiceNotAvailable => true,
            SmtpStatusCode.MailboxBusy => true,
            SmtpStatusCode.MailboxUnavailable => true,
            SmtpStatusCode.TransactionFailed => true,
            _ => false
        };
    }
}
