using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Domain.Entities;

namespace MinimalAPI.Infrastructure.DataBases
{
    public class Context : DbContext
    {
        private readonly IConfiguration _configuracaoAppSettings;
        public Context(IConfiguration configuracaoAppSettings)
        {
            _configuracaoAppSettings = configuracaoAppSettings;
        }

        //Tipo admnistrator será convertido em tabela 
        public DbSet<Administrator> Administrators { get; set; } = default!;
        public DbSet<Vehicle> Vehicles { get; set; } = default!;


        //Aqui temos uma configuração pegar o connection string
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Verifica se já realizamos alguma configuração(se o método OnConfiguring já foi sobrescrito)
            if (!optionsBuilder.IsConfigured)
            {
                //Aqui pegamos toda a string da conexão mysql(essa string contem as configurações da conexão)
                var stringConexao = _configuracaoAppSettings.GetConnectionString("mysql").ToString();

                //Se a string existir e não for nula
                if (!string.IsNullOrEmpty(stringConexao))
                {
                    //Configuramos para usar o mysql com a string de conexão passada
                    //e deixamos ele identificar o server version
                    optionsBuilder.UseMySql(stringConexao,
                    ServerVersion.AutoDetect(stringConexao));
                }
            }

        }

        //Isso serve para seedar dados iniciais (popular a tabela quando o EF Core aplicar migrations).
        //Para popular não se esqueça de adcionar uma nova migration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Administrator>().HasData(
                new Administrator
                {
                    Id = 1, //Precisamos botar o id no seed
                    Email = "admnistrador@gmail.com",
                    Senha = "1234",
                    Perfil = "adm",
                }
            );
        }
    }

}

/*
O que é Seed

Em programação (e em bancos de dados), 
"seed" significa popular dados iniciais automaticamente.
É como se você plantasse (semeasse) alguns registros básicos no banco 
logo após a criação. 🌱


No Entity Framework Core

Quando você cria o banco pela primeira vez, ele vai estar vazio.

Muitas vezes, você precisa de dados padrão para que o sistema funcione 
(ex.: um administrador inicial, perfis de acesso, configurações padrão).

Para isso existe o Data Seeding.

No EF Core, isso é feito usando o método HasData dentro
 do OnModelCreating do seu DbContext.



Mas eu n poderia simplesmente adcionar um adm logo depois de eu definir as rotas? pq isso é melhor?

Desvantagens:
+ Fica “espalhado” pelo código da aplicação.
+ Se você reinstalar o banco em outro ambiente, precisa lembrar de rodar a aplicação para popular.
+ Não é versionado junto com as migrations (então pode gerar inconsistências entre devs ou ambientes).

*/