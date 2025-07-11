# Esse é um arquivo de documentação do Amauri.
# **07/07/2025**
### Linha do tempo

São só passos e anotações perdidas para me guiar do que eu fiz.

Começar instalando os pacotes. No VSCode.

- Instalar pacotes Entity Framework,
- Instalar provedor EF Core para SQL Server
- Instalar Ferramentas para as migrações e scaffolding do EF Core.
(No vscode utiliza-se DOTNET para instalar esses pacotes)
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer;
dotnet add package Microsoft.EntityFrameworkCore.Tools;
dotnet add package Microsoft.EntityFrameworkCore.Design;
```

- Gerar os modelos no Vs Code (Scaffolding)
instalar dotnet-ef

```bash
dotnet tool install --global dotnet-ef
```
- Executar o comando do Scaffolding para de fator, gerar os modelos.

NOME_DO_SERVIDOR = PC\SQLEXPRESS => Pode tentar .\SQLEXPRESS
```bash
dotnet ef dbcontext scaffold "Server=PC\SQLEXPRESS;Database=PayWise;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models
```
---
Models gerados automaticamente, pczinho HP chorando e quase pra explodir...
Nao me atendei a possiveis falhas com dados sensiveis. Como não é projeto profissional, estou safo. (AO menos que a Beatriz veja)

"To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263"

---

Para testar essa conexao, fiz (com ajuda de IA), um teste que está na main do APP.
Tive que mudar a main e deixa-la como async e TASK.

Mas tambem vou ter que fazer um componente no FRONT para recuperar a informação e ve-la.

### TESTE DE CONEXAO FEITO APENAS COM A TABLE BANK!
1 - Criei interface - Os dados da interface tem que ser IGUAIS ao dados obtidos no back.
2 - Crei o serviço Bank para buscar apenas os dados do Bank (pois é o que quero testar).

---- MUITAS COMPLEXIDADES DEPOIS E INFELIZMENTE NAO CONSEGUI FAZER FICAR OK DO JEITO QUE EU QUERIA ---

**IMPORTANTE**
Houve algumas mudanças nas configurações nos seguintes arquivos:
1 - proxy.conf.js (front)
2 - appsettings (back)

O app recupera os dados da Table Bank apenas no https://localhost:61311/weatherforecast

É preciso construir uma rota e configurar o arquivo no proxy.conf.js para puxar
as informações para outras páginas. Nao sei como fazer isso agora.

Coisas : Limpar quaisquer resquicios de Weather Forecast.


# **09/07/2025**
## Nova tarefa - Repositório + Service do USER
**utils**

tree PayWise\PayWise.Server /f -> serve para ver a estrutura do projeto no cmd. /f indica que quero ver os ficheiros dentro dele.

Controller -> chama o Service -> que chama o Repository -> que usa o Model.

### Primeiro, por que criar isso?
 **Repositório** (IUserRepository e UserRepository): camada responsável pelo acesso aos dados (CRUD no banco).
 **Serviço** Serviço (IUserService e UserService): camada que contém a lógica de negócio e orquestra as operações do repositório.
 **Controller** Controller (UsersController): expõe a API REST para o frontend consumir, permitindo criar, ler, atualizar e deletar usuários.

Explicação básica da funcionalidade de cada um:
- **Models** - Sao classes simples que representam as entidades do seu sistema. Elas contem apenas propriedades. - Papel -> Definir a estrutura dos dados.

- **Repositorios** - É uma camada de abstração sobre a fonte de dados (Ex. SQL Server). A sua única responsabilidade é buscar e guardar dados. - Papel -> Isolar a lógica de acesso ao banco de dados. O resto da aplicação não precisa de saber se você esta a usar a Entity Framework, Dapper ou a escrever SQL PURO. - Primeiro define-se uma Interface e depois o repositorio em si.

- **Serviços** - É o cerébro da aplicação, Ele contém a lógica de negócio(as "regras"). -> Papel: Orquestrar operações, aplicar regras de negócio e coordenar o uso de um ou mais repositórios. Primeiro definimos Interface e depois o serviço em si.

- **Controllers** - É a cama que lida com as requisicoes HTTP (GET, POST, PUT, DELETE). Ela não contém lógica de negócio. -> Papel - Receber a requisição. validar os dados de entrada, chamar o Service apropriado e retornar uma resposta HTTP.

## Explicações
### Como eles conversam entre si?
<details>
Vamos seguir o fluxo de uma requisição POST /api/users para criar um novo utilizador:

    Cliente -> Controller: O cliente (ex: uma aplicação web ou mobile) envia uma requisição POST com um JSON ({ "name": "Ana", "email": "ana@email.com" }) para o endpoint /api/users.

    Controller: A UsersController recebe a requisição. O método CreateUser é acionado. Ele não sabe como criar um utilizador, então ele chama o _userService.CreateUserAsync("Ana", "ana@email.com").

    Service: O UserService recebe a chamada. É aqui que as regras são aplicadas (ex: valida se o nome não é vazio, verifica se o email já existe, etc.). Depois de validar, ele cria um objeto User e chama o _userRepository.AddAsync(newUser).

    Repository: O UserRepository recebe o objeto User. Ele traduz essa ação para o "idioma" do banco de dados (neste caso, Entity Framework) com o comando _context.Users.AddAsync(newUser) e depois _context.SaveChangesAsync().

    Banco de Dados: O dado é finalmente guardado na tabela Users.

    O Retorno: O Repository termina. O Service termina. O Controller termina e envia uma resposta HTTP 201 Created de volta para o cliente.

Este fluxo garante que cada camada tem uma responsabilidade única (Separação de Concertos), o que torna o código:

    Mais organizado: Você sabe exatamente onde encontrar cada tipo de lógica.

    Mais fácil de testar: Você pode testar a lógica de negócio (Service) sem precisar de um banco de dados real, apenas "simulando" (mocking) o Repository.

    Mais fácil de manter: Se você mudar de SQL Server para PostgreSQL, só precisa de alterar a implementação do Repository, e o resto da aplicação continua a funcionar sem modificações.
</details>

### Fluxo de trabalho do dia
1 - Criei as pastas Repositories, Services. A pasta Constrollers ja existe.

2 - Utilizei Entity para criar os Controllers. 
Instalei o Microsoft.VisualStudio.Web.CodeGeneration.Design package ao projeto para tentar
derar os Controllers automaticamente e automatizar isso.

```bash
#intalar pacotes
dotnet tool install -g dotnet-aspnet-codegenerator
```

```bash
#criar os Controllers
#Esse comando deve user utilizado de acordo com o contexto do controller a ser criado
dotnet aspnet-codegenerator controller -name UsersController -async -api -m User -dc PayWiseContext -outDir Controllers
```
- -name UsersController: Nome do controller a ser criado.
- -api: Diz que é um controller de API (sem Views).
- -m User: Usa o modelo User.
- -dc PayWiseContext: Usa o PayWiseContext para acesso a dados.
- -outDir Controllers: Coloca o ficheiro gerado na pasta Controllers.

**ControllersGerados**
* [X] - Users.cs -> UsersConstroller.cs
* [X] - Bank.cs -> BankController.cs
* [X] - Transaction.cs -> TransactionController.cs
* [X] - Notification.cs -> NotificationController.cs
* [X] - Wallet.cs ->WalletController.cs

Foram gerados apenas os Controllers das entidades principais.
Vou começar a criar os repositorios.

3 - Criado os repositories de BANK.
3.1 - IBankRepository e BankRepository ,onde a primeira é uma interface a segunda o repositorio de fato.

4 - Criado DTOS para os serviço BANK.
DTO (Data Transfer Object) é um objeto simples usado para transferir dados entre as camadas, especialmente da e para a API. É uma má prática expor os seus Models do Entity Framework diretamente na API.

5 - Configurado Services

***Instalar Swagger para testar os serviços***

instalar pacote
```bash
dotnet add package Swashbuckle.AspNetCore
```
configurar em Program.cs (na main)
Colocar antes do var app = builder.Build();
```bash
//SWAGGER CONFIG!!
builder.Services.AddEndpointsApiExplorer();
 builder.Services.AddSwaggerGen();
```

Depois, adicionar isso
```bash
if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
```

Nao esquecer de liberar o caminho no proxy.conf.js no frontend.



