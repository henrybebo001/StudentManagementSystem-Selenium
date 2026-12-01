
using StudentManagementSystem.Services;
using Supabase.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Get Supabase configuration.
var supabaseUrl = builder.Configuration["Supabase:Url"];
var supabaseKey = builder.Configuration["Supabase:Key"];

// Validate Supabase URL.
if (string.IsNullOrWhiteSpace(supabaseUrl))
{
    throw new InvalidOperationException(
        "Supabase URL is not configured."
    );
}

// Validate Supabase API Key.
if (string.IsNullOrWhiteSpace(supabaseKey))
{
    throw new InvalidOperationException(
        "Supabase API key is not configured."
    );
}

// Validate URL format and HTTPS protocol.
if (!Uri.TryCreate(supabaseUrl, UriKind.Absolute, out var uri) ||
    uri.Scheme != Uri.UriSchemeHttps)
{
    throw new InvalidOperationException(
        "Supabase URL must be a valid HTTPS URL."
    );
}

// Register Supabase client.
builder.Services.AddSupabase(
    supabaseUrl: supabaseUrl,
    supabaseKey: supabaseKey
);

// Configure cookie authentication.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.Cookie.Name = "StudentManagementAuth";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Configure authorization.
builder.Services.AddAuthorization();

// Register application services.
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
