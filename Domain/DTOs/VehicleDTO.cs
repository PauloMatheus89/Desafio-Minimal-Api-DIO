using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalAPI.Domain.DTOs
{
    public record VehicleDTO
    {
        public string Nome { get; set; } = default!;

        public string Marca { get; set; } = default!;

        public int Ano { get; set; } = default!;
    }
}

/*

o que é uma Record
O ChatGPT disse:

Em C#, um record é um tipo de referência introduzido no C# 9 que serve para representar dados imutáveis de forma concisa. Ele é especialmente útil quando você quer criar objetos que representam “valores”, em vez de “entidades com identidade própria”.

🔹 Diferenças principais entre class e record
Característica	class	record
Comparação de igualdade	Por referência (mesmo objeto)	Por valor (todos os campos/propriedades)
Imutabilidade	Não é padrão	Pode ser imutável com init
Sintaxe	Mais verbosa	Mais concisa
Clone rápido	Precisa criar método manual	Possui with expression nativo
🔹 Sintaxe básica
// Record com propriedades imutáveis
public record Pessoa(string Nome, int Idade);

// Instanciando
var p1 = new Pessoa("Paulo", 25);
var p2 = new Pessoa("Paulo", 25);

// Comparação por valor
Console.WriteLine(p1 == p2); // true


Aqui, mesmo sendo dois objetos diferentes, eles são iguais porque os valores das propriedades são iguais.

🔹 Propriedades init
public record Pessoa
{
    public string Nome { get; init; } // só pode ser atribuído no construtor ou no 'with'
    public int Idade { get; init; }
}

// Exemplo de uso
var pessoa1 = new Pessoa { Nome = "Paulo", Idade = 25 };

// Clonando com alteração de valor
var pessoa2 = pessoa1 with { Idade = 26 }; 


O with cria uma cópia do record, alterando apenas as propriedades que você especificar.

🔹 Vantagens do record

Menos boilerplate: não precisa sobrescrever Equals, GetHashCode ou ToString.

Comparação por valor: ótimo para DTOs, respostas de APIs, objetos imutáveis.

Clone fácil com with.

Compatível com init properties para imutabilidade parcial.

*/

/*
qual a diferença entre o default e o default!
O ChatGPT disse:

Boa! Essa diferença é bem sutil e tem a ver com nullable reference types (C# 8+).

🔹 default

É o valor padrão de um tipo:

Para tipos valor: 0, false, DateTime.MinValue, etc.

Para tipos referência: null.

Exemplo:

int x = default;   // 0
bool b = default;  // false
string s = default; // null

🔹 default!

O ! é o operador de supressão de nulidade (null-forgiving operator).
Ele diz para o compilador:

"Eu sei que isso pode ser null, mas confia em mim, não me dê warning".

Ou seja, default! é igual a default, mas anula os warnings de nullability.

Exemplo:

string s = default;   // warning: possible null assignment
string t = default!;  // sem warning

📌 Quando usar?

Normalmente, em inicializações obrigatórias, como em construtores de classes imutáveis (record, init).

Situações em que o compilador exige inicialização, mas você sabe que depois vai atribuir um valor antes de usar.

Exemplo com record:

public record Pessoa
{
    public string Nome { get; init; } = default!; // inicializa sem warning
}


Aqui o default! evita warnings, porque o compilador sabe que string não deveria ser null, mas você ainda não tem valor inicial.
*/