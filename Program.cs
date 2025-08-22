using DotNetEnv;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Text;

// ---- Carrega .env de forma robusta ----
Env.Load(Path.Combine(AppContext.BaseDirectory, ".env"));
// ===== Config =====
string csvPath = args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("CSV_FILE_PATH") ?? "";
string username = Environment.GetEnvironmentVariable("GMAIL_USERNAME") ?? "";
string appPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD") ?? "";
string fromName = Environment.GetEnvironmentVariable("FROM_NAME") ?? "Remetente";
string defaultBody = Environment.GetEnvironmentVariable("DEFAULT_BODY") ?? "Olá! Este é um envio automático.";
string attachmentPath = Environment.GetEnvironmentVariable("ATTACHMENT_PATH") ?? "";

// Validações básicas
if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(appPassword))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Defina GMAIL_USERNAME e GMAIL_APP_PASSWORD nas variáveis de ambiente (ou .env).");
    Console.ResetColor();
    return;
}
if (!File.Exists(csvPath))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Arquivo CSV não encontrado: {csvPath}");
    Console.ResetColor();
    return;
}

// Lê CSV (email,subject)
var rows = new List<(string Email, string Subject)>();
using (var sr = new StreamReader(csvPath, Encoding.UTF8))
{
    string? header = sr.ReadLine(); // pula cabeçalho
    while (!sr.EndOfStream)
    {
        var line = sr.ReadLine();
        if (string.IsNullOrWhiteSpace(line) || line.IndexOf("--") > -1) continue;

        // split simples por vírgula; se precisar de CSV complexo, use CsvHelper
        var parts = line.Split(';');
        if (parts.Length < 2) continue;

        var email = parts[0].Trim();
        var subject = string.Join(";", parts.Skip(1)).Trim(); // caso subject contenha vírgula
        if (IsValidEmail(email))
            rows.Add((email, subject));
        else
            Console.WriteLine($"Email inválido ignorado: {email}");
    }
}

Console.WriteLine($"Total a enviar: {rows.Count}");

int sent = 0, failed = 0;

// Abre 1 conexão e reutiliza para reduzir latência (Gmail: smtp.gmail.com:587 TLS)
using (var smtp = new SmtpClient())
{
    try
    {
        await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(username, appPassword);

        foreach (var item in rows)
        {
            try
            {
                var message = BuildMessage(
                    fromName: fromName,
                    fromEmail: username,
                    toEmail: item.Email,
                    subject: item.Subject,
                    textBody: defaultBody,
                    htmlBody: $"<p>{defaultBody}</p>",
                    pathAttachment: attachmentPath
                );

                await smtp.SendAsync(message);
                sent++;
                Console.WriteLine($"OK -> {item.Email} | {item.Subject}");

                // Throttle leve para evitar rate limit (ajuste se necessário)
                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                failed++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"FALHA -> {item.Email} | {item.Subject} | {ex.Message}");
                Console.ResetColor();
                // backoff simples
                await Task.Delay(1500);
            }
        }

        await smtp.DisconnectAsync(true);
    }
    catch (Exception exOuter)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Erro na conexão/autenticação SMTP: {exOuter.Message}");
        Console.ResetColor();
        return;
    }
}

Console.WriteLine($"Concluído. Enviados: {sent}, Falhas: {failed}");

// ===== helpers =====
static MimeMessage BuildMessage(string fromName, string fromEmail, string toEmail, string subject, string textBody, string htmlBody, string? pathAttachment = null)
{
    var msg = new MimeMessage();
    msg.From.Add(new MailboxAddress(fromName, fromEmail));
    msg.To.Add(MailboxAddress.Parse(toEmail));
    msg.Subject = subject;

    var builder = new BodyBuilder
    {
        TextBody = textBody,
        HtmlBody = htmlBody
    };

    if (!string.IsNullOrWhiteSpace(pathAttachment) && File.Exists(pathAttachment))
    {
        builder.Attachments.Add(pathAttachment);
    }

    msg.Body = builder.ToMessageBody();
    return msg;
}

static bool IsValidEmail(string email)
{
    try
    {
        var addr = MailboxAddress.Parse(email);
        return !string.IsNullOrWhiteSpace(addr.Address);
    }
    catch { return false; }
}