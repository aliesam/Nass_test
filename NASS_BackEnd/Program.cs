
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebSockets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NASS_BackEnd;
using NASS_BackEnd.Controllers;
using NASS_BackEnd.Data;
using NASS_BackEnd.Models;
 
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;
using System.Text;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<RevokedTokenStore>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();
var key = "wwwwwwwwwwwwwwwwwwwwwwwddddddddddddddddddddddddddddddwwwwwwwwwwwwwwwwwwwwwwwwwwww1222222222222222wqd4q56w4d65qw47d65847qw6d5q6wd6q";
 
builder.Services.AddHttpContextAccessor();

builder.Services.AddSwaggerGen(c =>
{

    c.SwaggerDoc("v1", new OpenApiInfo { Title = "NASS BackEnd", Version = "1.0.0" });

    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Description = """Standard Authorization header using the Bearer scheme. Example: "bearer {token}" """,
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
 
});

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {

        ValidateIssuerSigningKey = true,
        ValidateIssuer = false,
        ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key))
    };
    x.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var jti = context.Principal.FindFirst("jti")?.Value;
            if (jti != null)
            {
                var store = context.HttpContext.RequestServices.GetRequiredService<RevokedTokenStore>();
                if (await store.IsRevokedAsync(jti))
                {
                    context.Fail("Token has been revoked");
                }
            }
        }
    };
});
builder.Services.AddHttpClient("yourServerName").ConfigurePrimaryHttpMessageHandler(_ => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; }

});



builder.Services.AddCors(options =>
{
    options.AddPolicy("foo",
    builder =>
    {
        // Not a permanent solution, but just trying to isolate the problem
        builder.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
 
var config = builder.Configuration;
var encryptedConnectionString = config["ConnectionStrings:DefaultConnection1"];
var decryptedConnectionString = EncryptionHelper.Encrypt(encryptedConnectionString);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(encryptedConnectionString));
//builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings:DefaultConnection").Value));
//builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{

    app.UseSwagger();
     app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
     app.UseSwaggerUI();
}

app.MapGet("/", (ApplicationDbContext db) =>
{
    var usersadmin = db.Users.Where(a => a.Username == "admin").ToList();
    if (usersadmin.Count <= 0)
    {
        var emp = new User();
        emp.Username = "admin";
        emp.Email = "aliesam62@gmail.com";
        emp.PasswordHash = Hash_.HashPassword("123admin");

        db.Users.Add(emp);

        db.SaveChanges();

    }
    return Results.Ok();
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("foo");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseDeveloperExceptionPage();
app.MapRazorPages();



app.Run();
