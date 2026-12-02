using Datos;
using Negocio;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Threading.RateLimiting;
var builder=WebApplication.CreateBuilder(args);
Presentacion.LocalEnv.Load(builder);
builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews(o=>{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.Filters.Add(new Presentacion.FormSecurityResultFilter());
});
builder.Services.AddAntiforgery(o=>{
    o.Cookie.Name="AA01.TallerNorte.Csrf.v3";
    o.Cookie.HttpOnly=true;
    o.Cookie.SecurePolicy=CookieSecurePolicy.Always;
    o.Cookie.SameSite=SameSiteMode.Strict;
    o.Cookie.Path="/";
});
if(builder.Environment.IsDevelopment()){
    builder.Logging.AddFilter("Microsoft.AspNetCore.Mvc.ViewFeatures.Filters",LogLevel.Information);
    builder.Logging.AddFilter("Microsoft.AspNetCore.Antiforgery",LogLevel.Information);
}
builder.Services.AddDbContext<AppDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(o=>{
    o.Stores.MaxLengthForKeys=128; o.User.RequireUniqueEmail=true; o.SignIn.RequireConfirmedEmail=false;
    o.Password.RequiredLength=8; o.Password.RequireDigit=true; o.Password.RequireUppercase=true; o.Password.RequireLowercase=true; o.Password.RequireNonAlphanumeric=false;
    o.Lockout.AllowedForNewUsers=true; o.Lockout.MaxFailedAccessAttempts=5; o.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.Configure<DataProtectionTokenProviderOptions>(o=>o.TokenLifespan=TimeSpan.FromMinutes(30));
builder.Services.ConfigureApplicationCookie(o=>{
    o.LoginPath="/Account/Login"; o.AccessDeniedPath="/Account/Denied"; o.Cookie.Name="AA01.TallerNorte.Auth.v3";
    o.Cookie.HttpOnly=true; o.Cookie.SecurePolicy=CookieSecurePolicy.Always; o.Cookie.SameSite=SameSiteMode.Lax;
    o.ExpireTimeSpan=TimeSpan.FromHours(8); o.SlidingExpiration=false;
    o.Events.OnValidatePrincipal=async ctx=>{
        var manager=ctx.HttpContext.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
        var user=await manager.ValidateSecurityStampAsync(ctx.Principal);
        if(user is null||!user.IsActive){ctx.RejectPrincipal();await ctx.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);}
    };
});
builder.Services.AddRateLimiter(o=>{
    o.RejectionStatusCode=429;
    o.AddPolicy("login",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=40,Window=TimeSpan.FromMinutes(5),QueueLimit=0}));
    o.AddPolicy("recovery",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=5,Window=TimeSpan.FromMinutes(10),QueueLimit=0}));
});
builder.Services.AddScoped<IdentityData>(); builder.Services.AddScoped<SmtpEmailService>(); builder.Services.AddScoped<IEmailService,EmailService>(); builder.Services.AddScoped<AuthService>(); builder.Services.AddScoped<AdminService>();
var app=builder.Build();
if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Account/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.UseRateLimiter();
app.Use(async (ctx,next)=>{ctx.Response.Headers["Referrer-Policy"]="no-referrer";ctx.Response.Headers["X-Content-Type-Options"]="nosniff";ctx.Response.Headers["X-Frame-Options"]="DENY";ctx.Response.OnStarting(()=>{if(!ctx.Response.Headers.ContainsKey("Cache-Control"))ctx.Response.Headers["Cache-Control"]="no-store";return Task.CompletedTask;});await next();});
app.UseAuthentication();app.UseAuthorization();
using(var scope=app.Services.CreateScope()){
    var data=scope.ServiceProvider.GetRequiredService<IdentityData>();
    await data.MigrateAsync();await data.SeedAsync(builder.Configuration["Seed:AdminEmail"],builder.Configuration["Seed:AdminPassword"]);
}
app.MapControllerRoute(name:"default",pattern:"{controller=Home}/{action=Index}/{id?}");app.Run();
