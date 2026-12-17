
using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.IService;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using FinalProject.Infra.Common;
using FinalProject.Infra.Repository;
using FinalProject.Infra.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

DefaultTypeMap.MatchNamesWithUnderscores = true;
SqlMapper.AddTypeHandler(new OracleBoolHandler());
SqlMapper.AddTypeHandler(new OracleNullableBoolHandler());

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Plants and Gardening Store API",
        Version = "v1",
        Description = "Backend for the plants store. Database is Oracle, opened and run in Oracle SQL Developer."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the token returned by admin login."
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
            Array.Empty<string>()
        }
    });
});

// CORS: Allow Angular frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Dependency Injection
builder.Services.AddScoped<IDbContext, DbContext>();

builder.Services.AddScoped<IPlant_Care_Repository, Plant_Care_Repository>();
builder.Services.AddScoped<IPlant_Care_Service, Plant_Care_Service>();

builder.Services.AddScoped<IPlant_Details_Repository, Plant_Details_Repository>();
builder.Services.AddScoped<IPlant_Details_Service, Plant_Details_Service>();

builder.Services.AddScoped<IPlant_Types_Repository, Plant_Types_Repository>();
builder.Services.AddScoped<IPlant_Types_Service, Plant_Types_Service>();

builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddScoped<ICategory_Repository, Category_Repository>();
builder.Services.AddScoped<ICategory_Service, Category_Service>();

builder.Services.AddScoped<IProduct_Repository, Product_Repository>();
builder.Services.AddScoped<IProduct_Service, Product_Service>();

builder.Services.AddScoped<IProduct_Specs_Repository, Product_Specs_Repository>();
builder.Services.AddScoped<IProduct_Specs_Service, Product_Specs_Service>();

builder.Services.AddScoped<IInventory_Repository, Inventory_Repository>();
builder.Services.AddScoped<IInventory_Service, Inventory_Service>();

builder.Services.AddScoped<ILight_Requirements_Repository, Light_Requirements_Repository>();
builder.Services.AddScoped<ILight_Requirements_Service, Light_Requirements_Service>();

builder.Services.AddScoped<IWatering_Frequencies_Repository, Watering_Frequencies_Repository>();
builder.Services.AddScoped<IWatering_Frequencies_Service, Watering_Frequencies_Service>();

builder.Services.AddScoped<ICustomer_Repository, Customer_Repository>();
builder.Services.AddScoped<ICustomer_Service, Customer_Service>();

builder.Services.AddScoped<IRole_Repository, Role_Repository>();
builder.Services.AddScoped<IRole_Service, Role_Service>();

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        ),
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
});

// Build application
var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Middleware
app.UseCors("AllowAngular");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
