Título do Repositório: BackProjetoFinal

1. Descrição do Projeto

O Nutrição & Bem-Estar é um serviço back-end desenvolvido em ASP.NET Core projetado para que um profissional de nutrição tenha o processo de montar o cardápio de seus clientes de maneira agilizada. Ele permite a criação, leitura, atualização e exclusão (CRUD) de tarefas, além de garantir a segurança dos dados por meio de autenticação de usuários.  

2. Tecnologias Utilizadas   

Linguagens de Programação: C# e JavaScript

Linguagem de Marcação: HTML

Framework: ASP.NET Core (.NET 10)

Banco de Dados: MySQL hospedado na nuvem

Segurança: Autenticação via token JWT

Documentação de API: Swagger

3. Instruções de Execução 

Para rodar o projeto localmente, siga os passos abaixo:  

Abra o Visual Studio, clique em “Clonar um repositório” e insira a URL dele https://github.com/nathy-yhtan/BackProjetoFinal.git 

Configure a Connection String do seu banco de dados MySQL local no arquivo appsettings.json.  

Abra o terminal e execute as migrations para criar as tabelas no banco de dados: dotnet ef database update   

Inicie a aplicação com o comando: dotnet run   

Acesse a interface do Swagger para testar a API no navegador: https://localhost:7157/swagger   

4. Endpoints da API

Abaixo estão os principais endpoints disponíveis no sistema:  

POST/api/Auth/registrar: Cria usuários.

POST/api/Auth/login: Recebe credenciais e autentica o usuário.

POST/api/ClienteIngrediente: Coloca no prato do cliente o ingrediente que ele deseja.

POST/api/Grupo: Nutricionista cria grupo alimentar.

POST/api/Ingredientes: Nutricionista cria ingredientes para formar pratos.

POST/api/Instagram: Nutricionista posta no site uma publicação que já existe em seu Instagram, criando um link direto.

POST/api/Prato: Nutricionista cria pratos para seus clientes (opção 1 de segunda-feira, opção 3 de domingo...).

POST/api/Refeicao: Nutricionista cria refeições (almoço, lanche...).
