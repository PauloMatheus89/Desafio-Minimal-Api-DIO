using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

//DTO -> Data Transfer ObjectUm DTO (Data Transfer Object) é um
// objeto usado para transportar dados entre diferentes camadas 
//de uma aplicação (ou até entre sistemas diferentes),
// sem expor diretamente as entidades de domínio ou modelos internos do banco.

namespace MinimalAPI.Domain.DTOs
{
    public class LoginDTO
    {
        public string Email { get; set; }

        public string Senha { get; set; }

    }
}

/*

🔹 Exemplo prático

Suponha uma entidade User no banco:

public class User
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }  // não deve ir para o cliente!
}


DTO para retorno em uma API:

public class UserDTO
{
    public string Nome { get; set; }
    public string Email { get; set; }
}


Uso no Controller:

[HttpGet("{id}")]
public ActionResult<UserDTO> GetUser(int id)
{
    var user = _context.Users.Find(id);

    if (user == null)
        return NotFound();

    var dto = new UserDTO
    {
        Nome = user.Nome,
        Email = user.Email
    };

    return Ok(dto);
}

*/