using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Security.Claims;
using System.Text;
using WebApplication1.Constants;
using WebApplication2;
using WebApplication2.Backery.Services.Services;
using WebApplication2.Properties.Data;
using WebApplication2.Properties.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "",
        Version = "v1",
        Description = "ASP.NET 8 REST API",
        Contact = new OpenApiContact
        {
            Name = "Imie Nazwisko",
            Url = new Uri("https://github.com/projekt")
        }
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] { }
        }
    });
});


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("Logs/logs-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddIdentityCore<User>(options => { })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager<SignInManager<User>>();


builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = ClaimTypes.Role
        };
    });


builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100 MB
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.Service();


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.GetPendingMigrations().Any())
        db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var newRole = new IdentityRole(roleName);
            if (roleName == "Admin")
                newRole.Id = RoleConstants.AdminRoleId;

            await roleManager.CreateAsync(newRole);
        }
    }

    foreach (var user in userManager.Users.ToList())
    {
        if (!(await userManager.GetRolesAsync(user)).Any())
            await userManager.AddToRoleAsync(user, "User");
    }

    var resources = new[]
    {
        "Users", "Ads", "Categories", "Subcategories", "Comments", "Ratings",
        "Messages", "Notifications", "AdModerations", "UserModerations",
        "ReportedContents", "AdminAuditLogs", "AdminsSessions", "Roles", "Permissions"
    };
    var actions = new[] { "Read", "Write", "Delete" };

    foreach (var resource in resources)
    {
        foreach (var action in actions)
        {
            var permissionExists = await db.Permissions.AnyAsync(p => p.Resource == resource && p.Action == action);
            if (!permissionExists)
                db.Permissions.Add(new Permission { Resource = resource, Action = action });
        }
    }
    await db.SaveChangesAsync();

    var adminRoleId = RoleConstants.AdminRoleId;
    var allPermissionIds = await db.Permissions.Select(p => p.PermissionId).ToListAsync();
    var adminPermissionIds = await db.RolePermissions
        .Where(rp => rp.RoleId == adminRoleId)
        .Select(rp => rp.PermissionId)
        .ToListAsync();

    foreach (var permissionId in allPermissionIds.Except(adminPermissionIds))
        db.RolePermissions.Add(new RolePermission { RoleId = adminRoleId, PermissionId = permissionId });

    await db.SaveChangesAsync();

    const string adminEmail = "admin@bakery.com";
    const string adminPassword = "Admin1234!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            LockoutEnabled = false
        };
        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(adminUser, "Admin");
    }
    else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();