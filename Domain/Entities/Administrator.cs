using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalAPI.Domain.Entities
{
    //Aqui nos temos um dos modelos que representam as classes do negocio e que serão transformadas em tabelas
    //no banco de dados
    public class Administrator
    {
        // = default! -> inicializa a propriedade com o valor padrão do tipo
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } = default!;

        [Required]
        [StringLength(255)]
        public string Email { get; set; } = default!;

        [StringLength(50)]
        public string Senha { get; set; } = default!;

        [StringLength(10)]
        public string Perfil { get; set; } = default!;
    }
}

/*
Annotations:

[Key]
Significado: Indica que a propriedade é a chave primária da entidade.
Uso: EF Core usa isso para mapear o campo como PRIMARY KEY no banco de dados.

[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
Significado: Diz ao EF Core que o valor dessa coluna será gerado pelo banco de dados automaticamente.

Identity → o banco atribui um valor incremental automaticamente (geralmente 1,2,3…).

Outros valores possíveis:
None → valor sempre fornecido pela aplicação.
Computed → valor gerado pelo banco (ex.: colunas calculadas ou timestamps).

[Required]
Significado: A propriedade não pode ser nula.
EF Core cria a coluna como NOT NULL.
Também serve para validação de modelos (ex.: em APIs MVC ou Minimal API).

[StringLength(n)]
Significado: Limita o tamanho máximo da string.
EF Core usa para definir o tamanho da coluna (VARCHAR(n) no SQL).
Também é usado para validação de entrada em APIs.

*/