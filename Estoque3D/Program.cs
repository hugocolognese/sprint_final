using Estoque3D.Data;
using Estoque3D.Models;
using Estoque3D.Repositories;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var portaAmbiente = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(portaAmbiente))
{
    builder.WebHost.UseUrls("http://0.0.0.0:" + portaAmbiente);
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var stringConexao = builder.Configuration.GetConnectionString("ConexaoPadrao");

void ConfigurarBanco(DbContextOptionsBuilder opcoes)
{
    opcoes.UseMySql(stringConexao, ServerVersion.AutoDetect(stringConexao));
}

builder.Services.AddDbContext<ContextoBanco>(ConfigurarBanco);

builder.Services.AddScoped<IConfiguracaoSistemaRepositorio, ConfiguracaoSistemaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IImpressoraRepositorio, ImpressoraRepositorio>();
builder.Services.AddScoped<IMaterialRepositorio, MaterialRepositorio>();
builder.Services.AddScoped<IFilamentoRepositorio, FilamentoRepositorio>();
builder.Services.AddScoped<IInsumoRepositorio, InsumoRepositorio>();
builder.Services.AddScoped<IProdutoEstoqueRepositorio, ProdutoEstoqueRepositorio>();
builder.Services.AddScoped<IImpressaoRepositorio, ImpressaoRepositorio>();
builder.Services.AddScoped<IVendaMarketplaceRepositorio, VendaMarketplaceRepositorio>();
builder.Services.AddScoped<IMovimentacaoEstoqueRepositorio, MovimentacaoEstoqueRepositorio>();

builder.Services.AddScoped<IConfiguracaoSistemaServico, ConfiguracaoSistemaServico>();
builder.Services.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
builder.Services.AddScoped<IImpressoraServico, ImpressoraServico>();
builder.Services.AddScoped<IMaterialServico, MaterialServico>();
builder.Services.AddScoped<IFilamentoServico, FilamentoServico>();
builder.Services.AddScoped<IInsumoServico, InsumoServico>();
builder.Services.AddScoped<IProdutoEstoqueServico, ProdutoEstoqueServico>();
builder.Services.AddScoped<IImpressaoServico, ImpressaoServico>();
builder.Services.AddScoped<IPrecificacaoServico, PrecificacaoServico>();
builder.Services.AddScoped<IVendaMarketplaceServico, VendaMarketplaceServico>();
builder.Services.AddScoped<IMovimentacaoEstoqueServico, MovimentacaoEstoqueServico>();
builder.Services.AddScoped<IPainelServico, PainelServico>();

var chaveTexto = builder.Configuration["Jwt:Chave"] ?? "";
var chave = Encoding.ASCII.GetBytes(chaveTexto);

void ConfigurarJwt(JwtBearerOptions opcoes)
{
    opcoes.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(chave),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Emissor"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Publico"]
    };
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(ConfigurarJwt);

void ConfigurarSwagger(SwaggerGenOptions c)
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT no formato: Bearer {seu token}"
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
            new string[] { }
        }
    });
}

builder.Services.AddSwaggerGen(ConfigurarSwagger);

void ConfigurarPoliticaCors(CorsPolicyBuilder politica)
{
    politica.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
}

void ConfigurarCors(CorsOptions opcoes)
{
    opcoes.AddPolicy("PermitirTudo", ConfigurarPoliticaCors);
}

builder.Services.AddCors(ConfigurarCors);

var app = builder.Build();

using (var escopo = app.Services.CreateScope())
{
    var banco = escopo.ServiceProvider.GetRequiredService<ContextoBanco>();
    banco.Database.Migrate();

    var materiaisPadrao = new Material[]
    {
        new Material { Nome = "PLA", TemperaturaBico = 205, TemperaturaMesa = 60 },
        new Material { Nome = "PLA+", TemperaturaBico = 210, TemperaturaMesa = 60 },
        new Material { Nome = "PLA Silk", TemperaturaBico = 215, TemperaturaMesa = 60 },
        new Material { Nome = "PETG", TemperaturaBico = 235, TemperaturaMesa = 80 },
        new Material { Nome = "ABS", TemperaturaBico = 245, TemperaturaMesa = 100 },
        new Material { Nome = "ASA", TemperaturaBico = 250, TemperaturaMesa = 100 },
        new Material { Nome = "TPU", TemperaturaBico = 225, TemperaturaMesa = 50 },
        new Material { Nome = "Nylon", TemperaturaBico = 260, TemperaturaMesa = 90 },
        new Material { Nome = "PC", TemperaturaBico = 270, TemperaturaMesa = 110 },
        new Material { Nome = "HIPS", TemperaturaBico = 235, TemperaturaMesa = 100 },
        new Material { Nome = "Resina", TemperaturaBico = 0, TemperaturaMesa = 0 }
    };

    var materiaisExistentes = banco.Materiais.ToList();
    bool alterou = false;

    for (int i = 0; i < materiaisPadrao.Length; i++)
    {
        bool encontrado = false;

        for (int j = 0; j < materiaisExistentes.Count; j++)
        {
            if (string.Equals(materiaisExistentes[j].Nome, materiaisPadrao[i].Nome, StringComparison.OrdinalIgnoreCase))
            {
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            banco.Materiais.Add(materiaisPadrao[i]);
            alterou = true;
        }
    }

    if (alterou)
    {
        banco.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("PermitirTudo");

app.UseDefaultFiles();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
