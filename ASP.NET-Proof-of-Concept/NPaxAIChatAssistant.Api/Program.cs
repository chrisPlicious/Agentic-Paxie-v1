using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.DocumentRepo;
using System.Text;
using NPaxAIChatAssistant.Api.TokensGenerator;
using NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo;
using NPaxAIChatAssistant.Api.Repositories.ProviderRepo;
using Microsoft.AspNetCore.DataProtection;
using NPaxAIChatAssistant.Api.DataSeeder;
using NPaxAIChatAssistant.Api.Services.AccountProvider;
using NPaxAIChatAssistant.Api.Services.Encryption;
using NPaxAIChatAssistant.Api.Repositories.EncryptionRepo;
using NPaxAIChatAssistant.Api.Services.Document;
using NPaxAIChatAssistant.Api.Repositories.DocumentTagRepo;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using NPaxAIChatAssistant.Api.Repositories.ProviderModelPricingRepo;
using NPaxAIChatAssistant.Api.Services.Costing;
using NPaxAIChatAssistant.Api.Repositories.EmbeddingLogRepo;
using NPaxAIChatAssistant.Api.Repositories.QueryLogRepo;
using NPaxAIChatAssistant.Api.Repositories.FeatureFlagRepo;
using NPaxAIChatAssistant.Api.Services.FeatureFlag;
using NPaxAIChatAssistant.Api.Repositories.FeedbackRepo;
using NPaxAIChatAssistant.Api.Services.Feedback;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
#region service initialization
builder.Services.AddScoped<IDocumentServices, DocumentServices>();
builder.Services.AddScoped<IAccountProviderService, AccountProviderService>();
builder.Services.AddScoped<IEncryptionService, EncryptionService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<ICostingService, CostingService>();
builder.Services.AddScoped<IFeatureFlagService, FeatureFlagService>();
#endregion

#region repository initialization
builder.Services.AddScoped<IEncryptionRepository, EncryptionRepository>();
builder.Services.AddScoped<IAccountProviderRepository, AccountProviderRepository>();
builder.Services.AddScoped<IProviderRepository, ProviderRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<ITokenGenerator, TokenGenerator>();
builder.Services.AddScoped<IDocumentTagRepository, DocumentTagRepository>();
builder.Services.AddScoped<IQueryLogRepository, QueryLogRepository>();
builder.Services.AddKeyedScoped<IGenericRepository<ProviderModelPricingMaster>, GenericRepository<ProviderModelPricingMaster>>(nameof(ProviderModelPricingMaster));
builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();
builder.Services.AddScoped<IProviderModelPricingRepository, ProviderModelPricingRepository>();
builder.Services.AddScoped<IEmbeddingLogRepository, EmbeddingLogRepository>();
builder.Services.AddScoped<IFeatureFlagRepository, FeatureFlagRepository>();
builder.Services.AddKeyedScoped<IGenericRepository<AgentSystemPrompt>, GenericRepository<AgentSystemPrompt>>(nameof(AgentSystemPrompt));
#endregion


#region cors initialization
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", p =>
    {
        p.WithOrigins("http://localhost:5173", "https://www.n-pax.com")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();    
    });
});
#endregion

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Named HttpClient for the Python AI service (used by DocumentsController to trigger ingestion)
builder.Services.AddHttpClient("python-ai", c =>
{
    c.BaseAddress = new Uri("http://python-ai:8000");
    c.Timeout = TimeSpan.FromMinutes(5);
});

#region DbContext Initialiation
builder.Services.AddDbContext<AppDbContext>(b =>
{
    //b.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    b.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    b.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});


builder.Services.AddDbContext<NpaxIdentityContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("IdentityConnection"));
});

builder.Services.AddDbContext<NpaxUserIdentityContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("UserIdentityConnection"));
});
#endregion

#region authentication configuration
builder.Services.AddAuthentication(b =>
{
    b.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    b.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    b.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    b.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(b =>
{
    var issuer = builder.Configuration["Jwt:Issuer"];
    var audience = builder.Configuration["Jwt:Audience"];
    var secret = builder.Configuration["Jwt:Secret"];

    string theIssue = issuer is null ? nameof(issuer) : audience is null ? nameof(audience) : secret is null ? nameof(secret) : "N/A";
    if (issuer is null || audience is null || secret is null)
        throw new ApplicationException($"JWT - {theIssue} is null");
    b.SaveToken = true;
    b.RequireHttpsMetadata = false;
    b.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidIssuer = issuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!))
    };

    b.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.ContainsKey("jwt-auth"))
            {
                context.Token = context.Request.Cookies["jwt-auth"];
            }
            return Task.CompletedTask;
        }
    };
});
#endregion

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddIdentity<Admin, IdentityRole<int>>()
    .AddEntityFrameworkStores<NpaxIdentityContext>()
    .AddDefaultTokenProviders();

builder.Services.AddIdentityCore<User>()
    .AddEntityFrameworkStores<NpaxUserIdentityContext>()
    .AddDefaultTokenProviders();


#region applicationg using
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Apply pending EF Core migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// data seeder in the case of no data
app.EnsurePopulated();

app.UseCors("DevCors");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
#endregion