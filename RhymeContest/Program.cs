using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Components;
using RhymeContest.Components.Account;
using RhymeContest.Data;
using RhymeContest.Data.Entities;
using RhymeContest.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDevExpressBlazor(options =>
{
    options.SizeMode = DevExpress.Blazor.SizeMode.Medium;
});

builder.Services.AddHttpClient<WeatherForecastService>();
builder.Services.AddScoped<PoetryContestService>();
builder.Services.AddScoped<DxThemesService>();
builder.Services.AddMvc();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddScoped<PoetryContestService>();
builder.Services.AddScoped<ContestWorkService>();
builder.Services.AddScoped<ContestVotingService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sql => sql.EnableRetryOnFailure())
    .EnableSensitiveDataLogging());

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AllowAnonymous();

app.MapAdditionalIdentityEndpoints();

/// убрать потом
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!db.PoetryContests.Any())
    {
        var user = db.Users.FirstOrDefault();

        if (user != null)
        {
            db.PoetryContests.Add(new PoetryContest
            {
                ModeratorId = user.Id,
                ContestNumber = 1,
                Title = "Первый конкурс стихов",
                Description = "Тестовый конкурс",
                Status = PoetryContestStatus.Draft,
                BeginAtUtc = DateTime.UtcNow,
                SubmissionEndsAtUtc = DateTime.UtcNow.AddDays(7),
                VotingBeginsAtUtc = DateTime.UtcNow.AddDays(7),
                VotingEndsAtUtc = DateTime.UtcNow.AddDays(9),
                TotalVotesPerVoter = 10
            });

            db.SaveChanges();
        }
    }
}
/// убрать потом

app.Run();
