using Microsoft.EntityFrameworkCore;
using AspNetApiProject.Data;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using AspNetApiProject.Models;
using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Services;
using AspNetApiProject.Services.Interfaces;

using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);


//enable CORS CONFIG
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy
            .AllowAnyOrigin()      // Allows any origin
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

// Add SignalR
builder.Services.AddSignalR();

// Configure Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));





// Configure Identity bcause we did something on default
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = false; // No digit required
    options.Password.RequiredLength = 3; // Minimum length of 3
    options.Password.RequireLowercase = false; // No lowercase required
    options.Password.RequireNonAlphanumeric = false; // No special character required
    options.Password.RequireUppercase = false; // No uppercase required
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();



builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDispatchService, DispatchService>();
builder.Services.AddScoped<IUserSessionService, UserSessionService>();

// hTTPClient for FastAPI communication
builder.Services.AddHttpClient<DispatchService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "AspNetApiProject/1.0");
});


builder.Services.AddAuthentication(options =>
{
    //set authentcation defaults to JwtBearerDefaults
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"])),
        // ValidateIssuerSigningKey = true,
        // ValidateLifetime = true,
        // ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("DispatcherOnly", policy => policy.RequireRole("Dispatcher"));
    options.AddPolicy("EmsOperatorOnly", policy => policy.RequireRole("EmsOperator"));
    //Driver
    options.AddPolicy("DriverOnly", policy => policy.RequireRole("Driver"));



});



var app = builder.Build();

// Seeding removed for now - focus on core functionality first
// You can add hospitals and EMS bases manually through direct DB insert or API endpoints later


// seed the roles using rolemanager
//GetRequiredService is how you obtain an instance from the DI container.

using (var scope = app.Services.CreateScope())
{
    var scopedServicesForSeedingUserRole = scope.ServiceProvider;
    var roleManager = scopedServicesForSeedingUserRole.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    await RoleSeeder.SeedRolesAsync(roleManager);
//https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-9.0
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    var dbContxt = services.GetRequiredService<ApplicationDbContext>();

    // #warning: to use manager and dbContexts into seeder STATIC file, use them as parameter
    await UserSeeder.SeedUsersAsync(userManager, roleManager, dbContxt);
}
// #warning: ALL SEEDING MUST BE PLACED BEFORE after building app BUT BEFORE PIPELINE CONFIG

    


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//use CORS policy
app.UseCors("AllowReactApp");

//map the endpoints on middleware connection
app.UseAuthentication();  // Move this BEFORE MapControllers
app.UseAuthorization();   // Add this too
app.MapControllers();

// Map SignalR hubs
app.MapHub<AspNetApiProject.Hubs.UserActivityHub>("/hubs/useractivity");
app.MapHub<AspNetApiProject.Hubs.DispatchesHub>("/hubs/dispatches");




app.Run();