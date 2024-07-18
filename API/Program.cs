using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Newtonsoft.Json;
using API;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Server.IISIntegration;
using API.Hubs;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Amazon.S3;
using DAL.Functions;
using Amazon.Runtime;
using Entity;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Win32;
using LOGIC;

var builder = WebApplication.CreateBuilder(args);

ConfigurationManager Configuration = builder.Configuration;
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";



    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                       .AddJwtBearer(options => {
                           options.TokenValidationParameters = new TokenValidationParameters
                           {
                               ValidateIssuer = true,
                               ValidateAudience = true,
                               ValidateLifetime = true,
                               ValidateIssuerSigningKey = true,
                               ValidIssuer = Configuration["Jwt:Issuer"],
                               ValidAudience = Configuration["Jwt:Audience"],
                               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
                           };
                           options.Events = new JwtBearerEvents
                           {
                               OnAuthenticationFailed = context => {
                                   if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                                   {
                                       context.Response.Headers.Add("IS-TOKEN-EXPIRED", "true");
                                   }
                                   return Task.CompletedTask;
                               }
                           };
                       });
// Register NotificationService
//builder.Services.AddSingleton<NotificationService>();

//FirebaseApp.Create(new AppOptions()
//{
//    Credential = GoogleCredential.FromFile("albayaderapp-firebase-adminsdk-i1jhg-22ac6061cf.json"),
//});

builder.Services.AddSingleton<LOGIC.NotificationService>();
FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile("albayaderapp-firebase-adminsdk-i1jhg-22ac6061cf.json"),
});

builder.Services.AddHostedService<TimedHostedService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      builder =>
                      {
                          builder
                          //.AllowAnyOrigin()
                                 .SetIsOriginAllowedToAllowWildcardSubdomains()
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials()
                                .SetIsOriginAllowed((hosts) => true);
                          
                      });
});

// Add services to the container.
builder.Services.AddTransient<ExceptionHandlingMiddleware>();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRazorPages();
//var awsOption = Configuration.GetAWSOptions();
//awsOption.Credentials = new BasicAWSCredentials(Configuration["AWSSettings:AccessKey"], Configuration["AWSSettings:SecretKey"]);
//builder.Services.AddDefaultAWSOptions(awsOption);

builder.Services.AddSignalR();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(300);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseCors(MyAllowSpecificOrigins);



app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
    endpoints.MapControllers();
    endpoints.MapRazorPages();
    endpoints.MapHub<TicketHub>("API/ticketHub");
});
app.MapControllers();


app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
                Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
    RequestPath = "/Uploads"
});
//Enable directory browsing
//app.UseDirectoryBrowser(new DirectoryBrowserOptions
//{
//    FileProvider = new PhysicalFileProvider(
//                Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
//    RequestPath = "/Uploads"
//});




app.Run();
