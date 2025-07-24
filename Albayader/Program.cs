using AlbayaderWeb.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Add localization and set resource path
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// 2️⃣ Add MVC with view and data annotation localization
builder.Services
    .AddControllersWithViews()
    .AddRazorRuntimeCompilation()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// 3️⃣ Register Razor Pages and HTTP client
builder.Services.AddHttpClient<ManageqrcodeModel>();
builder.Services.AddRazorPages();

// 4️⃣ Register session services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(3);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 5️⃣ Configure supported cultures
var supportedCultures = new List<CultureInfo>
{
    new CultureInfo("en"),
    new CultureInfo("ar")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Enable query string switching (?culture=ar)
    options.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
});


var app = builder.Build();

// 6️⃣ Enable session
app.UseSession();

// 7️⃣ Setup global error handler
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// 8️⃣ Standard middleware
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 9️⃣ Enable localization middleware
var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(locOptions.Value);

app.UseAuthorization();

// 10️⃣ Routes
app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

// 11️⃣ Disable static file caching
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Cache-Control"] = "no-cache, no-store";
        ctx.Context.Response.Headers["Pragma"] = "no-cache";
        ctx.Context.Response.Headers["Expires"] = "-1";
    }
});

app.MapRazorPages();

app.Run();
