
using DAL.DBContext;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

 
builder.Services.AddSwaggerGen();


//builder.Services.AddDbContext<DB_Context>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<DB_Context>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), b => b.MigrationsAssembly(typeof(DB_Context).Assembly.FullName)));



builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddControllers().AddJsonOptions(options => { options.JsonSerializerOptions.PropertyNamingPolicy = null; });



builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

//builder.Services.AddSession(options =>
//{
//	options.IdleTimeout = TimeSpan.FromSeconds(10);
//	options.Cookie.HttpOnly = true;
//	options.Cookie.IsEssential = true;
//});

builder.Services.AddSession(options =>
{
	options.Cookie.Name = ".AdventureWorks.Session";
	options.IdleTimeout = TimeSpan.FromSeconds(10);
	options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication().AddCookie();


//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
//{
//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters()
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidAudience = builder.Configuration["Jwt:Audience"],
//        ValidIssuer = builder.Configuration["Jwt:Issuer"],
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
//    };
//});



//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll",
//        builder =>
//        {
//            builder
//            .AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader()
//            .AllowCredentials();
//        });
//});

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll",
//        builder => builder.AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader());
//});

//builder.Services.AddCors(options =>
//           {
//               options.AddPolicy("CorsPolicy",
//                   builder => builder
//                   .AllowAnyOrigin()
//                   .AllowAnyMethod()
//                   .AllowAnyHeader()
//                   );

//               options.AddPolicy("signalr",
//                   builder => builder
//                   .AllowAnyMethod()
//                   .AllowAnyHeader()

//                   .AllowCredentials()
//                   .SetIsOriginAllowed(hostName => true));
//           });


builder.Services.AddCors();




WebApplication app = builder.Build();


app.UseSwaggerUI(options =>
{
    options.DefaultModelsExpandDepth(-1);
});



// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    IApplicationBuilder Swagger = app.UseSwagger();
//    IApplicationBuilder SwaggerUI = app.UseSwaggerUI();

//    app.UseSwagger();
//    app.UseSwaggerUI();
//}


app.UseSwagger();
app.UseSwaggerUI();


app.UseStaticFiles();
app.UseRouting();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.UseSession();


//app.UseCors("CorsPolicy");


app.UseCors(x => x.AllowAnyMethod()
               // .WithOrigins("https://example.com")
               .AllowAnyHeader()
               .SetIsOriginAllowed(origin => true) // allow any origin
               .AllowCredentials());



app.Run();