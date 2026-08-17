
using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.VisualBasic;
using System.Text;


////////-------------------WebApplicationBuilder------------------------------------------------------------------------------------------------------------------------------------------------------------------

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Added by Saiful
//if (builder.Environment.IsDevelopment())
//{
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "BR3.Api", Version = "v1" });
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
//}


// Adding Authentication  
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
// Adding Jwt Bearer  
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = configuration["JWT:Audience"],
        ValidIssuer = configuration["JWT:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!))
    };
});

// END




//builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<DB_Context>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyConnStr")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>(); // Saiful on 13-Mar-2025

builder.Services.AddControllers().AddJsonOptions(options => { options.JsonSerializerOptions.PropertyNamingPolicy = null; });



builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromSeconds(10);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

// Added by Saiful Islam 
var app = builder.Build();
// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        var swaggerConfig = app.Services.GetRequiredService<IConfiguration>().GetSection("Swagger");
        var title = swaggerConfig.GetValue<string>("Title");
        var version = swaggerConfig.GetValue<string>("Version");
        c.SwaggerEndpoint($"/swagger/{version}/swagger.json", title); // Dynamic title and version
        c.RoutePrefix = "swagger";
    });
//}
//  END


builder.Services.AddCors();

//builder.Services.AddCors(options => {
//    options.AddPolicy("all", builder => builder.AllowAnyOrigin()
//    .AllowAnyHeader()
//    .AllowAnyMethod()
//    .AllowCredentials()
//    );
//});

////////-------------------WebApplication------------------------------------------------------------------------------------------------------------------------------------------------------------------

// Commented by Saiful
//WebApplication app = builder.Build();


//app.UseSwaggerUI(options =>
//{
//	options.DefaultModelsExpandDepth(-1);
//});

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//	IApplicationBuilder Swagger = app.UseSwagger();
//	IApplicationBuilder SwaggerUI = app.UseSwaggerUI();
//	app.UseSwagger();
//	app.UseSwaggerUI();
//}
string mediaFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media_File");

// Create Media folder if it doesn't exist
if (!Directory.Exists(mediaFolderPath))
{
    try
    {
        Directory.CreateDirectory(mediaFolderPath);
        Console.WriteLine("Media folder created successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creating media folder: {ex.Message}");
    }
}
//permission to provide local sources
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Media_File")),
    RequestPath = "/Media_File"
});


app.UseCors(x => x.AllowAnyMethod()
               // .WithOrigins("https://example.com")
               .AllowAnyHeader()
               .SetIsOriginAllowed(origin => true) // allow any origin
               .AllowCredentials());

app.UseRouting();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseSession();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html");

app.Run();