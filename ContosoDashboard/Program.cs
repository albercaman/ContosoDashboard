using Microsoft.EntityFrameworkCore;
using ContosoDashboard.Data;
using ContosoDashboard.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddAntiforgery();

// Add authentication state provider for Blazor
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Configure Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Mock Authentication (Cookie-based for training purposes)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Add authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Employee", policy => policy.RequireRole("Employee", "TeamLead", "ProjectManager", "Administrator"));
    options.AddPolicy("TeamLead", policy => policy.RequireRole("TeamLead", "ProjectManager", "Administrator"));
    options.AddPolicy("ProjectManager", policy => policy.RequireRole("ProjectManager", "Administrator"));
    options.AddPolicy("Administrator", policy => policy.RequireRole("Administrator"));
});

// Register application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.Configure<LocalFileStorageOptions>(
    builder.Configuration.GetSection(LocalFileStorageOptions.SectionName));
builder.Services.AddSingleton<IFileValidator, FileValidator>();
builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

// Add HttpContextAccessor for accessing user claims
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated(); // For development - use migrations in production
        context.Database.ExecuteSqlRaw("""
            IF OBJECT_ID(N'[dbo].[Documents]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Documents] (
                    [DocumentId] int NOT NULL IDENTITY,
                    [Title] nvarchar(255) NOT NULL,
                    [Description] nvarchar(2000) NULL,
                    [Category] int NOT NULL,
                    [OwnerUserId] int NOT NULL,
                    [OriginalFileName] nvarchar(255) NOT NULL,
                    [StoredRelativePath] nvarchar(1024) NOT NULL,
                    [FileExtension] nvarchar(10) NOT NULL,
                    [ContentType] nvarchar(255) NOT NULL,
                    [FileSizeBytes] bigint NOT NULL,
                    [UploadedAtUtc] datetime2 NOT NULL,
                    CONSTRAINT [PK_Documents] PRIMARY KEY ([DocumentId]),
                    CONSTRAINT [FK_Documents_Users_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [dbo].[Users] ([UserId]) ON DELETE CASCADE
                );
                CREATE INDEX [IX_Documents_OwnerUserId_UploadedAtUtc] ON [dbo].[Documents] ([OwnerUserId], [UploadedAtUtc]);
            END
            """);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    // Use HSTS even in development for training purposes
    app.UseHsts();
}

// Add security headers
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    
    // Content Security Policy for Blazor Server
    context.Response.Headers["Content-Security-Policy"] = 
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.jsdelivr.net; " +
        "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
        "font-src 'self' https://cdn.jsdelivr.net; " +
        "img-src 'self' data: https:; " +
        "connect-src 'self' wss: ws:;";
    
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.MapGet("/documents/{documentId:int}/download", async (
    int documentId,
    HttpContext httpContext,
    IDocumentService documentService,
    CancellationToken cancellationToken) =>
{
    var ownerUserId = GetOwnerUserId(httpContext);
    if (ownerUserId is null)
        return Results.Unauthorized();

    var download = await documentService.DownloadAsync(documentId, ownerUserId.Value, cancellationToken);
    if (download is null)
        return Results.NotFound();

    httpContext.Response.Headers.CacheControl = "no-store";
    httpContext.Response.Headers["X-Content-Type-Options"] = "nosniff";
    return Results.File(
        download.Content,
        download.Document.ContentType,
        download.Document.OriginalFileName,
        enableRangeProcessing: false);
}).RequireAuthorization();

app.MapDelete("/documents/{documentId:int}", async (
    int documentId,
    HttpContext httpContext,
    IDocumentService documentService,
    CancellationToken cancellationToken) =>
{
    var ownerUserId = GetOwnerUserId(httpContext);
    if (ownerUserId is null)
        return Results.Unauthorized();

    var deleted = await documentService.DeleteAsync(documentId, ownerUserId.Value, cancellationToken);
    return deleted ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

app.Run();

static int? GetOwnerUserId(HttpContext httpContext)
{
    var value = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.TryParse(value, out var ownerUserId) ? ownerUserId : null;
}
