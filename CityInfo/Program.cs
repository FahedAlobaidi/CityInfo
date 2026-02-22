

using CityInfo.DbContexts;
using CityInfo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Serialization;
using Serilog;

Log.Logger = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.Console().WriteTo.File("logs/cityinfo.txt", rollingInterval: RollingInterval.Day).CreateLogger();

// Create a WebApplicationBuilder instance with command-line arguments.
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
// Add services to the dependency injection container.

// Register controller services for handling HTTP requests.
builder.Services.AddControllers().AddNewtonsoftJson(setupAction =>
{
    setupAction.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
}).ConfigureApiBehaviorOptions(setupAction =>
{
    setupAction.InvalidModelStateResponseFactory = context =>
    {
        var problemDetailsFactory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();

        var validationProblemDetails = problemDetailsFactory.CreateValidationProblemDetails(context.HttpContext, context.ModelState);

        validationProblemDetails.Detail = "See the errors field for details";
        validationProblemDetails.Instance = context.HttpContext.Request.Path;
        validationProblemDetails.Status = StatusCodes.Status422UnprocessableEntity;
        validationProblemDetails.Title = "One or more validations occurred";

        return new UnprocessableEntityObjectResult(validationProblemDetails)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});//to use jsonPatch

// Register services for API endpoint discovery (used by Swagger).
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddProblemDetails();

// Register Swagger generator for API documentation.
builder.Services.AddSwaggerGen();

#if DEBUG
builder.Services.AddTransient<IMailService, LocalMailService>();
#else 
builder.Services.AddTransient<IMailService, ClaudeMailService>();
#endif


builder.Services.AddAuthentication("Bearer").AddJwtBearer(options =>
{
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Authentication:Issuer"],
        ValidAudience = builder.Configuration["Authentication:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(builder.Configuration["Authentication:SecretForKey"]))
    };
}
);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MustBeFromBaghdad", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("city", "Baghdad");
    });
});

builder.Services.AddApiVersioning(setupAction =>
{
    setupAction.ReportApiVersions = true;//this will return a report (t helps other developers (frontend/mobile) discover that a new version (v2.0) exists without asking you.)
    setupAction.AssumeDefaultVersionWhenUnspecified = true;//this will make sure that if ni version is specified on a controller then it will use the default version
    setupAction.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);//this will make all the controllers by default is a version 1
}).AddMvc();//This connects the Versioning Logic to your Controllers. Without this, the settings above sit there doing nothing. It tells the system to start reading the [ApiVersion] attributes on your classes.

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CityInfoContext>(options=>options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICityInfoRepository, CityInfoRepository>();



// Register ProblemDetails middleware for standardized error responses.
// Customize the ProblemDetails response to include extra information.
//builder.Services.AddProblemDetails(options =>
//{
//    // Define custom logic for modifying ProblemDetails responses.
//    options.CustomizeProblemDetails = ctx =>
//    {
//        // Add a custom extension property "additionalInfo".
//        ctx.ProblemDetails.Extensions.Add("additionalInfo", "additional info here");
//        // Add the server machine name to the response.
//        ctx.ProblemDetails.Extensions.Add("server", Environment.MachineName);
//    };
//});

// Build the WebApplication instance from the configured builder.
var app = builder.Build();

// Configure the HTTP request pipeline.

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

// If running in the Development environment, enable Swagger UI and JSON endpoint.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Add routing middleware to match incoming requests to endpoints.
app.UseRouting();

app.UseAuthentication();

// Add authorization middleware to enforce access policies.
app.UseAuthorization();

// Map controller routes to endpoints.
app.MapControllers();

// Start the application and begin listening for HTTP requests.
app.Run();
