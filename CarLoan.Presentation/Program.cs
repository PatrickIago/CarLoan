using CarLoan.Application.Auth;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Application.Contract.Pagamentos.Interfaces;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Application.Contract.Veiculos;
using CarLoan.Infra.CommandStore;
using CarLoan.Infra.Context;
using CarLoan.Infra.QueryStore;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- JWT CONFIG ---
var jwtKey = builder.Configuration["Jwt:Key"];
var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        RoleClaimType = System.Security.Claims.ClaimTypes.Role
    };
});

// --- DB ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Serviços ---
builder.Services.AddTransient<IUsuarioReadOnlyRepository, UsuarioReadOnlyRepository>();
builder.Services.AddTransient<IUsuarioWriteOnlyService, UsuarioWriteOnlyRepository>();
builder.Services.AddTransient<IClienteReadOnlyRepository, ClienteReadOnlyRepository>();
builder.Services.AddTransient<IClienteWriteOnlyRepository, ClienteWriteOnlyRepository>();
builder.Services.AddTransient<IVeiculoReadOnlyRepository, VeiculoReadOnlyRepository>();
builder.Services.AddTransient<IVeiculoWriteOnlyService, VeiculoWriteOnlyRepository>();
builder.Services.AddTransient<IEmprestimoReadOnlyRepository, EmprestimoReadOnlyRepository>();
builder.Services.AddTransient<IEmprestimoWriteOnlyRepository, EmprestimoWriteOnlyRepository>();
builder.Services.AddTransient<IPagamentoReadOnlyRepository, PagamentoReadOnlyRepository>();
builder.Services.AddTransient<IPagamentoWriteOnlyRepository, PagamentoWriteOnlyRepository>();


builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<ITokenService, TokenService>();

// --- AutoMapper, MediatR, FluentValidation ---
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
builder.Services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());

// --- CORS ---
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// --- Swagger (Configuração Aprimorada) ---
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CarLoan API 🚗",
        Version = "v1",
        Description = "API robusta para gerenciamento de empréstimos e financiamentos de veículos.",
        Contact = new OpenApiContact
        {
            Name = "Equipe de Desenvolvimento CarLoan",
            Email = "mendespatrick720@gmail.com",
            Url = new Uri("https://github.com/PatrickIago")
        }
    });

    // Configuração de Segurança Bearer
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header usando o esquema Bearer.\n\nExemplo: 'Bearer 12345abcdef'"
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

    // Inclusão de Comentários XML
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.DocumentTitle = "Documentação - CarLoan API";
        c.DefaultModelsExpandDepth(-1); 
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors(MyAllowSpecificOrigins);
app.MapControllers();
app.Run();