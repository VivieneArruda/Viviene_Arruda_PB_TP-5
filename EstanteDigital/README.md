# Estante Digital

Sistema de empréstimo de livros da biblioteca interna de uma empresa. Os colaboradores (leitores) pegam livros emprestados, devolvem, renovam e entram em fila de reserva. O bibliotecário mantém o acervo e registra empréstimos e devoluções no balcão pelo código de barras do exemplar. Atraso gera multa de R$ 2,00 por dia. O gestor acompanha um relatório do acervo.

Trabalho final (TP5) do Projeto de Bloco de Desenvolvimento Back-End.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core com SQLite
- xUnit e EF Core InMemory nos testes

## Como rodar

```
cd EstanteDigital
dotnet run
```

O banco `estantedigital.db` é criado sozinho na primeira execução, já com os dados iniciais.

## Como testar

Na pasta da solução:

```
dotnet test
```

## Funcionalidades

| Caso de uso | Onde |
|---|---|
| UC02 Consultar Acervo | Acervo, com busca por título, autor ou categoria |
| UC03 Solicitar Empréstimo | Detalhes do livro, botão Emprestar (limite de 3 empréstimos, prazo de 15 dias) |
| UC05 Devolver Livro | Devolução, pelo código de barras do exemplar |
| UC06 Renovar | Empréstimos, botão Renovar (uma vez, sem atraso e sem fila) |
| UC07 Manter Acervo | Acervo e Leitores: cadastrar, editar, excluir e adicionar exemplares |
| UC08 Registrar no Balcão | Balcão, Devolução e Detalhes do livro |
| UC09 Acompanhar Acervo | Balcão e Empréstimos, com filtro de atrasados |
| UC10 Avisar Leitor | Leitores, Avisos: mensagens registradas para o leitor |
| UC11 Relatório Gerencial | Relatório por categoria e livros mais emprestados |
| UC13 Reservar Livro | Detalhes do livro, Entrar na fila; Reservas para cancelar |
| Multas | Multas: lista, total pendente e pagamento |

## Estrutura de pastas

```
EstanteDigital.slnx
EstanteDigital/
  Data/          contexto do banco e dados iniciais
  Models/        classes do domínio
  Services/      BibliotecaService com as regras de negócio
  Pages/         telas Razor Pages
  wwwroot/css/   estilo do sistema
EstanteDigital.Tests/
  ModelosTests.cs
  BibliotecaServiceTests.cs
```

## Dados iniciais

- Categorias: Tecnologia, Gestão e Literatura.
- Livros: Código Limpo, Java Efetivo, Padrões de Projeto, Scrum e O Pequeno Príncipe, com 7 exemplares (EX-TEC-001 a EX-TEC-004, EX-GES-001, EX-LIT-001 e EX-LIT-002).
- Leitores: Ana Souza, Bruno Lima, Carla Mendes e Diego Rocha.
- Bibliotecária: Marta Alves. Gestor: Paulo Nunes.
- Empréstimo: Bruno Lima com o EX-TEC-003 (Java Efetivo), retirado em 01/11/2026 e com devolução prevista para 16/11/2026.
