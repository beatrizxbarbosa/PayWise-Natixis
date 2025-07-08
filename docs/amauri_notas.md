# Esse é um arquivo de documentação do Amauri.
### Linha do tempo
**07/07/2025**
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

