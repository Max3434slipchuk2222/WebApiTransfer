namespace Core.SMTP;

public static class EmailConfiguration
{
	/// <summary>
	/// Хто відправляє листа
	/// </summary>
	public static string From => Environment.GetEnvironmentVariable("SMTP_FROM") ?? string.Empty;

	/// <summary>
	/// Адреса SMTP сервера
	/// </summary>
	public static string SmtpServer => Environment.GetEnvironmentVariable("SMTP_SERVER") ?? "smtp.ukr.net";

	/// <summary>
	/// Порт на якому працює сервер
	/// </summary>
	public static int Port => int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var port) ? port : 2525;

	/// <summary>
	/// Ім'я користувача для авторизації
	/// </summary>
	public static string UserName => Environment.GetEnvironmentVariable("SMTP_USERNAME") ?? string.Empty;

	/// <summary>
	/// Пароль, який видав сервер
	/// </summary>
	public static string Password => Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? string.Empty;
}
