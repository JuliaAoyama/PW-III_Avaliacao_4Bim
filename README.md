# BrincaSpace

Projeto ASP.NET Core MVC em C# para cadastro e organização de brinquedos.

## Estrutura
Mantém a organização do projeto-base: Controllers, Data, Filters, Migrations, Models,
Repository, Services, Views e wwwroot. As telas de brinquedos ficam em Views/Brinquedos.

## Banco de dados
O projeto utiliza MySQL e a conexão padrão está em `appsettings.json`:

`Server=localhost;Port=3306;Database=usuarios;User=root;Password=;`

O banco MySQL `usuarios` deve existir e estar vazio ou conter a tabela `Usuarios` com o histórico de migrations correspondente. A migration `TabelaUsuarios` cria a tabela de usuários e `BrincaSpaceBrinquedos` cria a tabela `Brinquedos`. A aplicação executa `Database.Migrate()` ao iniciar.

A aplicação usa as entidades `Usuario` e `Brinquedo`, os repositórios `UsuarioRepository` e `BrinquedoRepository` e a tabela `Brinquedos`. A migration de brinquedos foi renomeada para `BrincaSpaceBrinquedos` e o snapshot acompanha o novo modelo.

## Executar
1. Inicie o servidor MySQL.
2. Confirme que o banco `usuarios` existe e que a conexão em `appsettings.json` está correta.
3. Na pasta do projeto, execute `dotnet restore`, `dotnet build` e `dotnet run`.

As migrations já estão incluídas no ZIP. Não execute `Add-Migration` novamente. Para aplicar as migrations pendentes, abra o terminal na pasta do `.csproj` e execute `dotnet ef database update`.
