namespace TestGemini.Models;

public sealed class DatabaseConfig
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1433;
    public string DatabaseName { get; set; } = "TestGemini";
    public string Username { get; set; } = "sa";
    public string Password { get; set; } = "";

    public string ToConnectionString() =>
        $"Server={Host},{Port};Database={DatabaseName};User Id={Username};Password={Password};TrustServerCertificate=True;MultipleActiveResultSets=True;";

    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(Host)
        && !string.IsNullOrWhiteSpace(DatabaseName)
        && !string.IsNullOrWhiteSpace(Username)
        && !string.IsNullOrWhiteSpace(Password);
}
