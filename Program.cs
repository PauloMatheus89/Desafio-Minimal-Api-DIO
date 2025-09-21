using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MinimalAPI.Domain.DTOs;
using MinimalAPI.Domain.DTOs.ModelViews;
using MinimalAPI.Domain.Entities;
using MinimalAPI.Domain.Interfaces;
using MinimalAPI.Domain.Services;
using MinimalAPI.Infrastructure.DataBases;

#region Builder
var builder = WebApplication.CreateBuilder(args);


//O AddScoped (assim como AddSingleton e AddTransient) é usado para registrar serviços
// no container de Injeção de Dependência (DI) do .NET.
//Um serviço é simplesmente uma classe que você cria para encapsular alguma lógica (regras de negócio, acesso ao banco, validações, etc).
//builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdmnistratorServices, AdmnistratorServices>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddControllers();

var key = builder.Configuration["Jwt:Key"]; // pega a chave de verdade
Console.WriteLine($"JWT Key carregada: {key}");

builder.Services.AddScoped<JwtServices>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateLifetime = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ValidateIssuer = false,
        ValidateAudience = false
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = ctx =>
        {
            System.Console.WriteLine($"JWT ERROR: {ctx.Exception.GetType().Name}");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization(options =>
{

});


builder.Services.AddDbContext<Context>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("mysql"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("mysql")));
});

//EndpointsApiExplorer, que é responsável por descobrir e descrever automaticamente os endpoints da sua API Minimal.
// Quando você cria endpoints com app.MapGet, app.MapPost, etc. no Minimal API, o .NET não gera documentação sozinho.
// O EndpointsApiExplorer coleta metadados desses endpoints (rota, parâmetros, tipos de resposta, etc.).
// Esses metadados são usados principalmente por ferramentas como Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();

//Configurando swagger para token jwt
//Agora para usar as rotas da Api precisaremos criar e usar um token jwt
//Campo authorize
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT aqui:"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme{
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                 }
            },
            new string[] {}
        }
    });
});


var app = builder.Build();
#endregion

#region Home
app.MapGet("/", () => Results.Json(new Home())).WithTags("Home");
#endregion


#region App
app.UseSwagger();
app.UseSwaggerUI();

//JWT
app.UseAuthentication();
//quando usamos o authoritation as rotas passam a precisar do token jwt para funcionar
//caso contrario ocorre um erro
app.UseAuthorization();

app.MapControllers();

app.Run();
#endregion

/*

Tipos de ciclo de vida

No DI do .NET temos 3 formas principais de registrar serviços:

Singleton (AddSingleton)

+ Uma única instância para toda a aplicação.

+ Criada no início e reutilizada até o fim.

+ Bom para coisas imutáveis (ex: configurações, cache em memória).

Scoped (AddScoped)

+ Uma instância por requisição HTTP.

+ É o padrão recomendado para serviços que acessam o banco (DbContext também é Scoped).

Transient (AddTransient)

+ Uma nova instância toda vez que for solicitado.

+ Bom para serviços leves, sem estado.

*/

/*

O que são os serviços que adicionamos no builder?

São classes auxiliares que sua aplicação precisa para funcionar, e que o .NET vai controlar a criação delas para você.
Alguns exemplos:

Serviços de aplicação → UserService, OrderService, AuthService.

Acesso a dados → DbContext.

Validações, logging, envio de email, autenticação, etc.

*/

/*

O #region em C# é uma diretiva de pré-processador usada apenas
para organizar o código dentro do editor 
(ex.: Visual Studio, Rider, VS Code com extensão C#).

👉 Ele não altera em nada a execução do
programa nem gera instruções no código compilado.
Serve para que você possa agrupar trechos de código e
depois expandir ou recolher visualmente no editor,
deixando a navegação mais limpa.

Tudo entre #region Home e #endregion 
pode ser recolhido no editor com um "collapse".

O texto Home é só uma descrição para 
você saber o que está dentro daquela região.

É puramente cosmético/organizacional.

qual a vantagem de fazer isso ao inves de colocar um comentario
O ChatGPT disse:

Boa pergunta 👌

A diferença entre usar #region e um simples comentário (//) é basicamente funcionalidade dentro do editor:

🔹 Comentário
// Endpoints de Usuários
app.MapGet("/users", () => ...);
app.MapPost("/users", () => ...);


Apenas adiciona texto descritivo.

O código continua visível inteiro.

Não dá para recolher/expandir.

🔹 Região (#region)
#region Endpoints de Usuários
app.MapGet("/users", () => ...);
app.MapPost("/users", () => ...);
#endregion


Agrupa o código dentro de uma caixa dobrável no editor.

Você pode colapsar a região e enxergar apenas o título:

▸ Endpoints de Usuários


Isso ajuda muito em arquivos longos, para esconder partes que você não está trabalhando no momento.

*/


/*
Quando faz sentido usar #region

Agrupamento de código repetitivo/estrutural

Ex.: propriedades auto-generated, construtores, ou inicialização de objetos que não precisam estar sempre visíveis.

Isso ajuda a não poluir a visão do que realmente importa.

#region Construtores
public MinhaClasse() { ... }
public MinhaClasse(string nome) { ... }
#endregion


Organizar grandes arquivos inevitáveis

Em alguns casos (como Program.cs no .NET minimal APIs) você tem vários endpoints/mapeamentos juntos.

Agrupar por contexto (Usuários, Produtos, Autenticação, etc.) pode deixar o arquivo mais navegável.

#region Endpoints de Usuários
app.MapGet("/users", ...);
app.MapPost("/users", ...);
#endregion


Código gerado automaticamente

Muitas ferramentas (como o Visual Studio ao criar WinForms, WPF ou Designer.cs) usam #region para esconder código boilerplate.

A ideia é que você não precisa mexer naquele código, então ele fica dobrado.

❌ Quando evitar #region

Para esconder “bagunça”

Se uma classe tem 1.000 linhas e você precisa de 10 regiões para “organizar”, provavelmente o problema não é de organização, e sim de responsabilidade única (precisa dividir em classes menores).

Substituir comentários simples

Se você só quer explicar um trecho pequeno, um // já é suficiente.

#region adiciona mais ruído do que ajuda em blocos curtos.

Em código que já é curto e legível

Um arquivo com 50–100 linhas não precisa de #region.

📌 Boas práticas resumidas

Use #region para organização estrutural, não como “caixa para esconder código ruim”.

Prefira refatorar em arquivos/classes menores antes de sair criando várias regiões.

Use nomes descritivos nas regiões (#region Regras de Negócio, #region Endpoints de Produtos) para facilitar a navegação.

Não aninhe regiões (#region dentro de #region): deixa confuso.

Use comentários simples quando só quiser dar contexto.
*/