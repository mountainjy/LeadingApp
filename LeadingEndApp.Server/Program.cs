using LeadingEndApp.Server.Filters;
using LeadingEndApp.Server.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 读取配置
var config = builder.Configuration;
var jwtSetting = config.GetSection("Jwt");
var secretKey = Encoding.UTF8.GetBytes(jwtSetting["SecretKey"]!);

// 注册控制器
builder.Services.AddControllers();

// 注册Swagger接口文档
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 注册跨域
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 注册JWT认证
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSetting["Issuer"],
            ValidAudience = jwtSetting["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(secretKey)
        };
    });

// 注册权限过滤器、存储过程工具类
builder.Services.AddScoped<PermissionFilter>();
builder.Services.AddScoped<SqlProcHelper>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 开发环境启用Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");        // 跨域
app.UseAuthentication();        // JWT认证
app.UseAuthorization();         // 授权校验

app.MapControllers();

app.Run();
/*
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
*/