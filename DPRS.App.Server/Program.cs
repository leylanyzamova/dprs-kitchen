using DPRS.App.Server.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// 1. DATABASE
// ===============================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ===============================
// 2. CONTROLLERS + JSON CYCLE FIX
// ===============================
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// ===============================
// 3. JWT AUTHENTICATION (EKLENDİ)
// ===============================
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("DPRS_SECRET_KEY_123456")
        )
    };
});

// ===============================
// 4. SWAGGER / OPENAPI
// ===============================
builder.Services.AddOpenApi();

// ===============================
// 5. CORS (REACT İÇİN)
// ===============================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
    );
});

var app = builder.Build();

// ===============================
// 6. STATIC FILES (VITE BUILD)
// ===============================
app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ===============================
// 7. MIDDLEWARE ORDER (ÇOK ÖNEMLİ)
// ===============================
app.UseCors("AllowAll");

app.UseAuthentication();   // ⬅️ JWT OKUMA
app.UseAuthorization();    // ⬅️ [Authorize]

// ===============================
// 8. ROUTING
// ===============================
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();
