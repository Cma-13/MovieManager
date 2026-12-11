using MovieManager.Web.Data;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Sinks.Grafana.Loki;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 0. Serilog — replaces the default logging provider entirely. Configured
//    from the "Serilog" section of appsettings.json (see that file). Every
//    existing ILogger<T> in the app (like the one already sitting unused in
//    HomeController) automatically routes through this from now on — no
//    controller code has to change to start using it.
// ---------------------------------------------------------------------------
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(); // always log to the console too, so `dotnet run` still shows logs live

    // Only ship to Grafana Loki if a URL is actually configured. This means
    // the app runs fine with zero Grafana setup — Loki logging switches on
    // automatically the moment you fill in appsettings.json.
    var lokiUrl = context.Configuration["Serilog:LokiUrl"];
    if (!string.IsNullOrWhiteSpace(lokiUrl))
    {
        var lokiUser = context.Configuration["Serilog:LokiUser"];
        var lokiApiKey = context.Configuration["Serilog:LokiApiKey"];

        configuration.WriteTo.GrafanaLoki(
            lokiUrl,
            credentials: !string.IsNullOrWhiteSpace(lokiUser)
                ? new LokiCredentials { Login = lokiUser, Password = lokiApiKey ?? string.Empty }
                : null,
            labels: new[] { new LokiLabel { Key = "app", Value = "moviemanager" } });
    }
});

// ---------------------------------------------------------------------------
// 1. Services (the dependency-injection container)
// ---------------------------------------------------------------------------

// MVC (Razor views) + API controllers in the same app.
// A GLOBAL [Authorize] filter is attached here so every controller and every
// action requires a signed-in user UNLESS it (or its controller) is marked
// [AllowAnonymous]. This is what makes "no login, straight to the dashboard"
// impossible: even a brand-new controller you add later is locked by default,
// and you opt individual pages OUT of auth rather than opting them in.
builder.Services.AddControllersWithViews(options =>
{
    var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

// EF Core with the SQL Server provider. The connection string lives in
// appsettings.json, so switching database is a config change, not a code change.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity: user accounts, password hashing, and cookie sign-in.
// AddDefaultTokenProviders is needed for password-reset/2FA tokens even though
// this project doesn't use email confirmation. Password rules are relaxed
// below because this is coursework, not a production login system.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Where the cookie-auth middleware sends an unauthenticated browser.
// This is the actual mechanism behind "show the login page, not the dashboard":
// [Authorize] rejects the request, and this setting turns that rejection into
// a redirect to /Account/Login instead of a bare 401.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;

    // For requests to /api/* an HTML redirect is useless to a JSON client
    // (Swagger, curl, Postman). Return a plain 401 instead so the caller can
    // detect "not logged in" rather than receiving an HTML login page as if
    // it were the response body.
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// Our own services. AddScoped = one instance per HTTP request, which matches
// the lifetime of the DbContext they depend on.
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IActorService, ActorService>();
builder.Services.AddScoped<ICharacterService, CharacterService>();
builder.Services.AddScoped<IStatsService, StatsService>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// 2. Create/upgrade the database, seed sample data, and seed a default login
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(context); // calls Database.Migrate() then inserts sample rows

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    await DbSeeder.SeedDefaultUserAsync(userManager);
}

// ---------------------------------------------------------------------------
// 3. HTTP request pipeline (order matters)
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Logs one structured line per request automatically — method, path,
// status code, and how long it took. This alone is most of what you'd
// want a Grafana dashboard to show, and it required writing zero log
// calls anywhere in the app.
app.UseSerilogRequestLogging();

app.UseRouting();

// Authentication BEFORE authorization: authentication figures out WHO is
// asking (reads the cookie); authorization then decides whether that person
// is ALLOWED to see this page. Swapping this order silently breaks login.
app.UseAuthentication();
app.UseAuthorization();

// Attribute-routed API controllers ([Route("api/movies")] etc.)
app.MapControllers();

// Convention-routed MVC controllers (Razor views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
