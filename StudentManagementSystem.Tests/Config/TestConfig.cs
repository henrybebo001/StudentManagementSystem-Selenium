using Microsoft.Extensions.Configuration;

namespace StudentManagementSystem.Tests.Config;

public static class TestConfig
{
    private static readonly Microsoft.Extensions.Configuration.IConfiguration AppConfiguration =
        new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddUserSecrets("1d19109f-3f0e-4be5-a7e9-bf164804043b")
            .Build();

    public static string BaseUrl => Environment.GetEnvironmentVariable("BASE_URL") ?? "https://localhost:7214";
    public static string Username => Environment.GetEnvironmentVariable("TEST_USERNAME") ?? AppConfiguration["Authentication:Username"] ?? string.Empty;
    public static string Password => Environment.GetEnvironmentVariable("TEST_PASSWORD") ?? AppConfiguration["Authentication:Password"] ?? string.Empty;
    public static bool Headless => bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), out var value) && value;
}
