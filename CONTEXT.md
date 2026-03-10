# TaskManager - Contexto Completo do Projeto

## Objetivo
Aplicacao de gerenciamento de tarefas (CRUD) construida como teste tecnico para vaga de Dev Fullstack .NET. Live code de 3 horas.

## Stack Tecnologica
- **Framework:** ASP.NET Core 10 (Razor Pages)
- **ORM:** Entity Framework Core 10.0.3
- **Banco:** SQL Server LocalDB (`(localdb)\mssqllocaldb`)
- **Frontend:** Bootstrap 5.3 via CDN, jQuery para validacao client-side
- **IDE:** VS Code + CLI (dotnet CLI)
- **Target:** .NET 10 (`net10.0`)

## Estrutura do Projeto
```
TaskManager/
├── Models/
│   └── Tarefa.cs              # Entidade + enum StatusTarefa
├── Data/
│   └── AppDbContext.cs         # DbContext com Fluent API
├── Pages/
│   ├── Tarefas/
│   │   ├── Index.cshtml/.cs    # Lista tarefas + Concluir + Excluir
│   │   ├── Create.cshtml/.cs   # Formulario de criacao
│   │   └── Edit.cshtml/.cs     # Formulario de edicao
│   ├── Shared/
│   │   ├── _Layout.cshtml      # Layout Bootstrap com navbar
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml     # Usings globais + TagHelpers
│   ├── _ViewStart.cshtml       # Define layout padrao
│   ├── Error.cshtml            # Pagina de erro
│   └── Privacy.cshtml          # Pagina de privacidade
├── Migrations/
│   └── 20260309220520_InitialCreate.cs
├── Program.cs                  # Startup: DI, middleware, redirect /
├── appsettings.json            # Connection string
└── TaskManager.csproj          # Pacotes NuGet
```

## Modelo de Dados

### Entidade Tarefa (`Models/Tarefa.cs`)
| Campo    | Tipo           | Regras                                      |
|----------|----------------|---------------------------------------------|
| Id       | int            | PK, Identity (auto-increment)               |
| Titulo   | string         | Obrigatorio, max 200 chars, `[Required]`    |
| Status   | StatusTarefa   | Enum: Pendente (default) / Concluida        |
| CriadoEm | DateTime      | Default: DateTime.Now                        |

### Enum StatusTarefa
- `Pendente` (valor 0)
- `Concluída` (valor 1)

### Tabela no Banco (SQL Server)
- Nome: `Tarefas`
- Status salvo como **string** (`HasConversion<string>()` no Fluent API)
- PK: `Id` com IDENTITY(1,1)
- Titulo: `nvarchar(200) NOT NULL`
- CriadoEm: `datetime2 NOT NULL`

## Connection String
```
Server=(localdb)\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

## Pacotes NuGet (todos versao 10.0.3)
- `Microsoft.EntityFrameworkCore.SqlServer` — provider SQL Server
- `Microsoft.EntityFrameworkCore.Tools` — comandos `dotnet ef`
- `Microsoft.EntityFrameworkCore.Design` — suporte a migrations em design-time
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` — pagina de erro de DB em dev

## Decisoes Arquiteturais

### Por que Razor Pages e nao MVC?
- Razor Pages e o padrao recomendado para apps server-side no ASP.NET Core
- Modelo page-based: cada pagina tem seu PageModel (code-behind)
- Mais simples que MVC para CRUD — sem necessidade de Controllers separados
- Convencao sobre configuracao: a rota e derivada da estrutura de pastas

### Por que Fluent API alem de Data Annotations?
- Data Annotations (`[Required]`, `[StringLength]`) cuidam da validacao no modelo
- Fluent API no `OnModelCreating` cuida da configuracao do banco (HasConversion, HasMaxLength)
- `HasConversion<string>()` converte o enum para string no banco, facilitando leitura dos dados

### Por que auto-migrate no startup?
- `db.Database.Migrate()` no `Program.cs` aplica migrations pendentes automaticamente
- Pratico para desenvolvimento e demos, evita rodar `dotnet ef database update` manualmente
- Em producao, seria substituido por migrations em pipeline de CI/CD

### Por que redirecionar `/` para `/Tarefas`?
- `app.MapGet("/", () => Results.Redirect("/Tarefas"))` via Minimal API
- A pagina `Pages/Index.cshtml` padrao do template foi removida
- O ponto de entrada da app e direto na listagem de tarefas

## Funcionalidades Implementadas

### 1. Listar Tarefas (Index)
- **Rota:** `GET /Tarefas`
- **PageModel:** `IndexModel` com propriedade `ListaTarefas`
- Busca todas as tarefas ordenadas por `CriadoEm` desc (mais recentes primeiro)
- Usa `ToListAsync()` para query assincrona
- Exibe badges coloridos: verde (Concluida), amarelo (Pendente)
- Propriedade nomeada `ListaTarefas` (nao `Tarefas`) para evitar ambiguidade com o namespace `TaskManager.Pages.Tarefas`

### 2. Criar Tarefa (Create)
- **Rota:** `GET/POST /Tarefas/Create`
- **PageModel:** `CreateModel` com `[BindProperty] Tarefa`
- Validacao server-side via `ModelState.IsValid`
- Validacao client-side via `_ValidationScriptsPartial` (jQuery Validation)
- Seta `Status = Pendente` e `CriadoEm = DateTime.Now` no POST
- Redireciona para Index apos salvar

### 3. Editar Tarefa (Edit)
- **Rota:** `GET/POST /Tarefas/Edit/{id:int}` (route constraint)
- **PageModel:** `EditModel` com `[BindProperty] Tarefa`
- GET: carrega tarefa por `FindAsync(id)`, retorna NotFound se nao existe
- POST: busca novamente do banco, atualiza apenas Titulo e Status (nao sobrescreve CriadoEm)
- Select dropdown para Status usando `Html.GetEnumSelectList<StatusTarefa>()`
- Hidden fields para Id e CriadoEm

### 4. Concluir Tarefa
- **Handler:** `OnPostConcluirAsync(int id)` na IndexModel
- Muda status para `Concluida` via `FindAsync` + update
- Botao so aparece para tarefas com status Pendente
- Form inline com hidden field para o id

### 5. Excluir Tarefa
- **Handler:** `OnPostExcluirAsync(int id)` na IndexModel
- Remove com `_context.Tarefas.Remove(tarefa)`
- Confirmacao JavaScript: `onclick="return confirm('Excluir esta tarefa?')"`
- Form inline com hidden field para o id

## Conceitos Tecnicos Chave (para a entrevista)

### Razor Pages vs MVC
- **Razor Pages:** @page directive, PageModel (OnGet/OnPost handlers), file-based routing
- **MVC:** Controller + Actions + Views separados, routing por convenção ou atributos
- Razor Pages sao ideais para paginas com pouca logica, CRUD simples

### Entity Framework Core
- **DbContext:** classe central do EF Core, gerencia conexao e entidades
- **DbSet<T>:** representa uma tabela no banco
- **Migrations:** versionamento do schema do banco via codigo C#
- **FindAsync:** busca por PK (eficiente, usa cache do Change Tracker)
- **Change Tracking:** EF rastreia mudancas em entidades carregadas — basta modificar propriedades e chamar SaveChangesAsync

### Dependency Injection
- `AppDbContext` registrado como Scoped via `AddDbContext<AppDbContext>()`
- Injetado nos PageModels via construtor
- Ciclo de vida Scoped = uma instancia por request HTTP

### Tag Helpers
- `asp-page`, `asp-route-id`: geram URLs para Razor Pages
- `asp-for`: binding bidirecional com propriedades do modelo
- `asp-validation-for`: exibe mensagens de validacao
- `asp-page-handler`: mapeia para handlers OnPost{Handler}Async
- `asp-items`: popula selects com listas

### Validacao
- **Server-side:** Data Annotations (`[Required]`, `[StringLength]`) + `ModelState.IsValid`
- **Client-side:** jQuery Unobtrusive Validation via `_ValidationScriptsPartial`

### Middleware Pipeline (Program.cs)
```
UseHttpsRedirection → UseStaticFiles → UseRouting → UseAuthorization → MapRazorPages
```

## Comandos Uteis
- Rodar: `dotnet run`
- Build: `dotnet build`
- Nova migration: `dotnet ef migrations add <Nome>`
- Aplicar migrations: `dotnet ef database update`
- URL: `http://localhost:5151`

## Perguntas e Respostas para Entrevista

---

### CATEGORIA 1: Sobre Seu Codigo e Decisoes de Design

**1. Me explique seu codigo. Por que estruturou o projeto dessa forma?**
R: Segui a estrutura padrao de Razor Pages: `Models/` para entidades, `Data/` para o DbContext, `Pages/Tarefas/` para as paginas do CRUD. Cada pagina tem seu PageModel (code-behind) separado da view. E simples, direto e segue as convencoes do ASP.NET Core.

**2. Por que escolheu Razor Pages em vez de MVC?**
R: Razor Pages e o padrao recomendado pela Microsoft para apps server-side. Para CRUD simples, e mais enxuto que MVC — nao preciso de Controllers separados. Cada pagina encapsula seu handler (OnGet/OnPost) e seu modelo. O routing e baseado na estrutura de pastas, sem configuracao extra.

**3. Quais alternativas voce considerou antes de definir essa arquitetura?**
R: Considerei MVC classico (Controller + Views), mas seria over-engineering para um CRUD simples. Tambem considerei Minimal APIs + frontend SPA, mas o requisito era Razor Pages com Bootstrap server-side. A escolha foi pragmatica para o escopo.

**4. Quais foram os principais trade-offs da sua implementacao?**
R: Simplicidade vs extensibilidade. Nao usei Repository Pattern nem camada de servico — o PageModel acessa o DbContext diretamente. Para esse escopo e aceitavel, mas em um projeto maior eu separaria as responsabilidades. Tambem nao ha testes automatizados, que seriam essenciais em producao.

**5. Se tivesse mais tempo, o que melhoraria?**
R: 1) Testes unitarios e de integracao. 2) Camada de servico para separar logica do PageModel. 3) Paginacao e filtros na listagem. 4) Logging estruturado com Serilog. 5) Soft delete em vez de hard delete. 6) Autenticacao com Identity. 7) Tratamento de erros global.

**6. O que mudaria se fosse para producao?**
R: Remover `db.Database.Migrate()` do startup (usar CI/CD). Trocar LocalDB por SQL Server dedicado. Adicionar autenticacao, HTTPS forcado, health checks, logging estruturado, rate limiting, e CORS se necessario. Connection string via Azure Key Vault ou variavel de ambiente, nao em appsettings.

**7. Me explique como um request flui do browser ate o banco e volta.**
R: 1) Browser faz GET /Tarefas. 2) Kestrel recebe, passa pelo middleware pipeline (HTTPS redirect → static files → routing → authorization). 3) Routing resolve para `IndexModel.OnGetAsync()`. 4) PageModel recebe `AppDbContext` via DI. 5) EF Core traduz LINQ para SQL, executa no LocalDB. 6) Resultado volta como `List<Tarefa>`. 7) Razor engine renderiza o HTML com os dados. 8) Response volta ao browser.

**8. Que premissas voce fez sobre os requisitos?**
R: Que nao haveria autenticacao (qualquer usuario ve todas as tarefas). Que o volume de dados seria baixo (sem paginacao). Que o status so muda de Pendente para Concluida (sem workflow complexo). Que Bootstrap basico atende o visual.

**9. Como integraria outro dev neste codebase?**
R: A estrutura segue convencoes do ASP.NET Core — qualquer dev .NET reconhece. O CONTEXT.md documenta tudo. Bastaria clonar, ter LocalDB instalado, e rodar `dotnet run` (migrations aplicam automaticamente). Cada funcionalidade esta isolada em sua propria pagina.

**10. Quais partes do codigo precisam de mais melhoria?**
R: O `IndexModel` tem muita responsabilidade (listar + concluir + excluir). Idealmente, separaria em servico. O tratamento de erro e basico (apenas `NotFound()`). Nao ha logging. O confirm() do JavaScript e fragil — poderia usar um modal Bootstrap.

---

### CATEGORIA 2: Razor Pages

**11. Qual a diferenca entre Razor Pages e MVC?**
R: Razor Pages: page-based, `@page` directive, PageModel com OnGet/OnPost, routing por pasta. MVC: Controller com Actions + Views separadas, routing por convencao ou atributos. Razor Pages e mais coeso — tudo da pagina fica junto. MVC e melhor quando a logica e compartilhada entre muitas views.

**12. Como funciona o model binding no seu formulario?**
R: O atributo `[BindProperty]` no PageModel faz o framework mapear campos do form HTML para propriedades do objeto `Tarefa`. Quando o form envia `Tarefa.Titulo`, o binder preenche `Tarefa.Titulo` no server. Funciona por convencao de nomes (name do input = propriedade).

**13. Como Tag Helpers funcionam nas suas views?**
R: Tag Helpers sao atributos especiais processados server-side. `asp-for="Tarefa.Titulo"` gera o `name`, `id` e `value` corretos. `asp-page="Create"` gera a URL `/Tarefas/Create`. `asp-page-handler="Concluir"` adiciona `?handler=Concluir` na action do form. Sao habilitados via `@addTagHelper` no `_ViewImports`.

**14. Por que usar Tag Helpers em vez de HTML Helpers (@Html.TextBoxFor)?**
R: Tag Helpers parecem HTML nativo (mais legivel para front-enders). Funcionam com IntelliSense. Sao o padrao moderno do ASP.NET Core. HTML Helpers sao heranca do MVC 5/ASP.NET Framework. Tag Helpers tambem sao mais facilmente extensiveis.

**15. O que acontece se ModelState.IsValid retornar false?**
R: O handler retorna `Page()`, que renderiza novamente o formulario. Como os dados do `[BindProperty]` ja estao populados, o form mostra os valores que o usuario digitou. Os `asp-validation-for` exibem as mensagens de erro dos Data Annotations. O registro NAO e salvo no banco.

**16. Como funciona o anti-forgery token nos seus forms?**
R: Razor Pages inclui automaticamente um token CSRF em todo `<form method="post">` via Tag Helper. No POST, o framework valida esse token. Se nao bater (ataque CSRF), retorna 400 Bad Request. Em MVC, voce precisa adicionar `[ValidateAntiForgeryToken]` manualmente — em Razor Pages e automatico.

**17. O que e a diretiva @page e o que acontece sem ela?**
R: `@page` marca o arquivo .cshtml como uma Razor Page (endpoint roteavel). Sem ela, o arquivo e tratado como uma View do MVC e nao responde a requests. `@page "{id:int}"` no Edit adiciona um route parameter com constraint de tipo.

**18. Como voce passaria dados entre PageModel e View alem de propriedades?**
R: Poderia usar `ViewData["chave"]` (dicionario string-object), `TempData` (persiste entre requests, ideal para mensagens flash), ou `ViewBag` (dynamic wrapper do ViewData). Mas propriedades tipadas no PageModel sao preferíveis — type-safe e com IntelliSense.

**19. O que e TempData e quando usaria?**
R: `TempData` persiste dados entre dois requests (usa cookie ou session por baixo). Ideal para mensagens de sucesso apos redirect: setar `TempData["Msg"] = "Tarefa criada!"` no POST, ler na proxima pagina. Diferente de ViewData, que morre no mesmo request.

**20. Como adicionaria areas se o app crescesse?**
R: Usaria `Areas` do ASP.NET Core: cada area tem sua propria pasta Pages. Ex: `Areas/Admin/Pages/`, `Areas/Relatorios/Pages/`. Registraria com `app.MapRazorPages()` que ja suporta areas. Ou simplesmente organizaria com subpastas em `Pages/`.

---

### CATEGORIA 3: Entity Framework Core

**21. Por que escolheu EF Core em vez de Dapper ou ADO.NET puro?**
R: EF Core e o ORM padrao do ecossistema .NET — produtividade alta para CRUD. Migrations integradas, Change Tracking, LINQ-to-SQL. Dapper seria melhor para queries complexas de alta performance. ADO.NET puro seria muito verboso para um CRUD simples. Para o escopo do desafio, EF Core e ideal.

**22. Code-First ou Database-First? Por que?**
R: Code-First. Defini a classe `Tarefa` primeiro, depois gerei a migration que criou a tabela. Vantagens: o modelo e a fonte de verdade, versionado no Git, migrations sao incrementais. Database-First faz sentido quando o banco ja existe e voce precisa se adaptar.

**23. Explique a configuracao do seu DbContext.**
R: `AppDbContext` herda de `DbContext`, recebe `DbContextOptions` via construtor (injetado pelo DI). Tem um `DbSet<Tarefa>` que mapeia para a tabela `Tarefas`. No `OnModelCreating`, configuro via Fluent API: PK, campo obrigatorio, max length, e conversao do enum para string.

**24. Qual a diferenca entre Add, Update e Remove no DbSet?**
R: `Add` marca a entidade como `Added` — gera INSERT. `Update` marca como `Modified` — gera UPDATE de todas as colunas. `Remove` marca como `Deleted` — gera DELETE. No meu codigo, uso `Add` no Create e `Remove` no Excluir. No Edit/Concluir, nao preciso de `Update` porque o Change Tracker detecta as mudancas automaticamente.

**25. Como o EF Core sabe que precisa fazer UPDATE sem chamar Update()?**
R: **Change Tracking**. Quando carrego via `FindAsync`, a entidade entra no estado `Unchanged`. Ao modificar `tarefa.Status = Concluída`, o tracker muda para `Modified`. No `SaveChangesAsync`, gera UPDATE apenas das colunas alteradas. `Update()` explicito so e necessario para entidades desconectadas (detached).

**26. Qual a diferenca entre Find() e FirstOrDefault()? Quando usar cada?**
R: `FindAsync` busca por PK e consulta primeiro o cache do Change Tracker (pode evitar ida ao banco). `FirstOrDefault` sempre vai ao banco e aceita qualquer filtro LINQ. Uso `FindAsync` quando tenho o Id (PK). Usaria `FirstOrDefault` para buscar por outro campo (ex: titulo).

**27. O que e o problema N+1? Seu codigo pode sofrer com isso?**
R: N+1 ocorre quando, para cada entidade principal, uma query adicional e executada para carregar relacionamentos. No meu caso NAO ha risco — a entidade `Tarefa` nao tem navigation properties/relacionamentos. Se tivesse (ex: Tarefa → Categoria), precisaria usar `Include()` para eager loading.

**28. Quando usar AsNoTracking()?**
R: Para queries read-only onde nao preciso modificar as entidades. No meu `OnGetAsync` da Index, poderia usar `.AsNoTracking()` pois so leio os dados para exibir. Economiza memoria e melhora performance — o Change Tracker nao rastreia as entidades.

**29. O que aconteceria se voce precisasse renomear uma coluna em producao?**
R: Criaria uma migration com `migrationBuilder.RenameColumn()`. Importante: EF Core por padrao gera DROP + CREATE, que perde dados. Preciso editar a migration manualmente para usar `RenameColumn`. Em producao, rodaria via pipeline CI/CD, com backup antes.

**30. Como lidaria com concorrencia otimista?**
R: Adicionaria `[Timestamp] public byte[] RowVersion { get; set; }` na entidade. A migration cria uma coluna `rowversion` no SQL Server. O EF inclui `WHERE RowVersion = @original` no UPDATE. Se outro usuario alterou, 0 linhas sao afetadas e lanca `DbUpdateConcurrencyException`. Trato mostrando mensagem ao usuario.

**31. O que e Unit of Work e o EF Core ja implementa?**
R: Unit of Work agrupa varias operacoes em uma transacao — ou tudo salva, ou nada. Sim, o DbContext JA implementa: todas as mudancas feitas entre a criacao do context e o `SaveChangesAsync` sao commitadas juntas. Se uma falha, nenhuma e aplicada.

**32. Como faria para fazer seed de dados iniciais?**
R: No `OnModelCreating`, usaria `modelBuilder.Entity<Tarefa>().HasData(new Tarefa { Id = 1, Titulo = "Exemplo", ... })`. Isso gera uma migration com INSERT. Alternativa: no `Program.cs` apos `Migrate()`, verificar se a tabela esta vazia e inserir dados.

**33. O que acontece se SaveChanges() lancar excecao?**
R: A transacao faz rollback — nenhuma mudanca e persistida. O Change Tracker mantem as entidades no estado em que estavam (Modified, Added, etc). Posso tratar a excecao e tentar novamente, ou deixar o erro propagar para o middleware de erros.

**34. Como adicionaria audit trail (CreatedAt, UpdatedAt)?**
R: Adicionaria propriedades `CriadoEm` e `AtualizadoEm` na entidade. No `SaveChangesAsync` override do DbContext, iteraria `ChangeTracker.Entries()` e setaria os campos automaticamente com base no `EntityState` (Added → CriadoEm, Modified → AtualizadoEm). Ja tenho `CriadoEm`, faltaria `AtualizadoEm`.

**35. Como escreveria uma query complexa que EF Core nao traduz bem?**
R: Usaria `FromSqlRaw()` ou `FromSqlInterpolated()` para raw SQL. Ou `Database.ExecuteSqlRawAsync()` para comandos sem retorno. Outra opcao: criar uma View no banco e mapear com `ToView()`. Dapper seria alternativa para queries muito complexas.

---

### CATEGORIA 4: Dependency Injection e Middleware

**36. Qual o ciclo de vida do DbContext? Por que Scoped?**
R: `AddDbContext` registra como **Scoped** — 1 instancia por request HTTP. Singleton seria problematico: DbContext nao e thread-safe, requests concorrentes compartilhariam a mesma instancia, causando race conditions e memory leaks no Change Tracker. Transient criaria instancias demais desnecessariamente.

**37. O que acontece se injetar um Scoped em um Singleton?**
R: Problema chamado **Captive Dependency**. O Singleton mantem referencia ao Scoped eternamente, impedindo o GC de coletar. O Scoped deveria morrer no fim do request, mas o Singleton o mantem vivo. O ASP.NET Core lanca excecao por padrao para prevenir isso (`ValidateScopes`).

**38. Por que usar injecao de construtor em vez de `new AppDbContext()`?**
R: 1) Desacoplamento — o PageModel nao sabe como criar o DbContext. 2) Testabilidade — posso injetar um mock/fake nos testes. 3) Ciclo de vida gerenciado pelo container — Dispose automatico. 4) Configuracao centralizada — connection string definida uma vez no Program.cs.

**39. Explique o middleware pipeline e por que a ordem importa.**
R: Middlewares executam na ordem registrada: `UseHttpsRedirection → UseStaticFiles → UseRouting → UseAuthorization → MapRazorPages`. Ordem importa: se `UseStaticFiles` viesse apos `UseRouting`, arquivos CSS/JS passariam pelo routing desnecessariamente. Se `UseAuthorization` viesse antes de `UseRouting`, nao saberia qual endpoint proteger.

**40. Como criaria um middleware custom para logging?**
R: Criaria uma classe com `Invoke(HttpContext context)` que loga inicio/fim do request. Registraria com `app.Use(async (context, next) => { /* log */ await next(); /* log */ })`. Ou criaria classe separada e registraria com `app.UseMiddleware<LoggingMiddleware>()`.

**41. Como usaria o Options Pattern para configuracoes?**
R: Criaria `class TaskManagerSettings { public int PageSize { get; set; } }`. No Program.cs: `builder.Services.Configure<TaskManagerSettings>(builder.Configuration.GetSection("TaskManager"))`. No PageModel: injetaria `IOptions<TaskManagerSettings>`. No appsettings: `"TaskManager": { "PageSize": 20 }`.

**42. O que e IServiceScope e quando criar manualmente?**
R: Um escopo de DI. Crio manualmente quando preciso de servico Scoped fora de um request HTTP — exatamente como faco no `Program.cs` para aplicar migrations: `using var scope = app.Services.CreateScope()`. Tambem necessario em background services (`IHostedService`).

---

### CATEGORIA 5: Seguranca

**43. Como sua app previne CSRF?**
R: Razor Pages inclui automaticamente um anti-forgery token em todo `<form method="post">`. No POST, o framework valida o token. Sem token valido → 400 Bad Request. Isso e automatico em Razor Pages (em MVC precisa de `[ValidateAntiForgeryToken]` manual).

**44. Como previne XSS?**
R: Razor faz HTML encoding automatico em toda expressao `@variavel`. Se `Titulo` contiver `<script>alert(1)</script>`, sera renderizado como texto, nao executado. Para renderizar HTML bruto, usaria `@Html.Raw()` — mas so com dados confiaveis.

**45. Voce valida/sanitiza input antes de salvar?**
R: Sim, via Data Annotations: `[Required]` impede titulo vazio, `[StringLength(200)]` limita tamanho. `ModelState.IsValid` verifica antes de salvar. O EF Core parametriza queries automaticamente, prevenindo SQL injection. O Razor faz encoding na saida, prevenindo XSS.

**46. Sua connection string e segura?**
R: Atualmente esta no `appsettings.json` em texto plano — aceitavel em dev com LocalDB e `Trusted_Connection` (Windows Auth, sem senha). Em producao, usaria: variavel de ambiente, Azure Key Vault, ou `dotnet user-secrets` para dev. Nunca commitar senhas no Git.

**47. Como o EF Core protege contra SQL injection?**
R: LINQ queries sao parametrizadas automaticamente. `_context.Tarefas.FindAsync(id)` gera `SELECT ... WHERE Id = @p0` — o valor de `id` e um parametro, nao concatenado na string SQL. Mesmo `FromSqlInterpolated($"SELECT * FROM Tarefas WHERE Id = {id}")` parametriza.

**48. O que e over-posting/mass assignment e como voce previne?**
R: Over-posting e quando o usuario envia campos extras no POST que nao deveriam ser editaveis (ex: `Id`, `CriadoEm` via DevTools). No meu Edit, previno fazendo `FindAsync` e atualizando **apenas** Titulo e Status manualmente. Alternativa: usar ViewModel/DTO com apenas os campos permitidos.

**49. Qual a diferenca entre autenticacao e autorizacao?**
R: **Autenticacao** = quem e voce (login, token, cookie). **Autorizacao** = o que voce pode fazer (roles, policies, claims). No ASP.NET Core: `UseAuthentication()` verifica identidade, `UseAuthorization()` verifica permissoes. Minha app tem `UseAuthorization()` no pipeline mas sem autenticacao configurada.

**50. Como protegeria contra brute force no login se tivesse autenticacao?**
R: ASP.NET Core Identity tem lockout built-in: `options.Lockout.MaxFailedAccessAttempts = 5`. Apos 5 tentativas, bloqueia por X minutos. Adicionaria rate limiting com `builder.Services.AddRateLimiter()`. Em producao, CAPTCHA apos N falhas.

---

### CATEGORIA 6: Performance

**51. Como otimizaria as queries do banco?**
R: Na Index, adicionaria `.AsNoTracking()` (read-only). Implementaria paginacao com `.Skip().Take()` para nao carregar todas as tarefas. Adicionaria indices nas colunas filtradas. Para queries complexas, verificaria o SQL gerado com `.ToQueryString()` ou logging do EF.

**52. Onde adicionaria cache?**
R: Na listagem de tarefas com `IMemoryCache` se fosse single-server. Para multi-server, `IDistributedCache` com Redis. Invalidaria o cache no Create/Edit/Delete/Concluir. Tambem cachearia o layout com output caching (`[OutputCache]`).

**53. Por que voce usa async/await? O que aconteceria sem?**
R: Async libera a thread do thread pool enquanto espera I/O (database, HTTP). Sem async, a thread fica bloqueada esperando o banco responder — com muitos requests simultaneos, o thread pool esgota e a app para de responder. Async = escalabilidade.

**54. Como implementaria paginacao?**
R: No PageModel: `[BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1`. Na query: `.Skip((Pagina - 1) * 10).Take(10)`. Na view: links de pagina com `asp-route-pagina`. Tambem pegaria `Count()` para calcular total de paginas.

**55. Qual a diferenca entre IQueryable e IEnumerable?**
R: `IQueryable` constroi a query e executa no banco (SQL). `IEnumerable` executa em memoria. Se faco `.Where()` em `IQueryable`, o filtro vai pro SQL. Se faco em `IEnumerable`, TODOS os dados sao carregados e filtrados no servidor. Sempre usar `IQueryable` para filtros antes de `.ToListAsync()`.

**56. Como identificaria queries lentas?**
R: 1) Habilitar logging do EF Core no appsettings: `"Microsoft.EntityFrameworkCore.Database.Command": "Information"` — mostra SQL + tempo. 2) SQL Server Profiler ou Extended Events. 3) `context.Database.Log` para debug. 4) Ferramentas como MiniProfiler.

**57. Como implementaria sorting e filtering?**
R: Receberia parametros via query string: `?sort=titulo&dir=asc&filtro=pendente`. No PageModel com `[BindProperty(SupportsGet = true)]`. Construiria a query dinamicamente com `IQueryable`: `query = query.Where(t => t.Status == filtro)` e `query = sort == "titulo" ? query.OrderBy(t => t.Titulo) : query.OrderByDescending(t => t.CriadoEm)`.

---

### CATEGORIA 7: Testes

**58. Como adicionaria testes unitarios? O que testaria primeiro?**
R: Usaria xUnit + Moq. Testaria primeiro os handlers: `OnPostAsync` do Create (valida que salva corretamente), `OnPostConcluirAsync` (valida mudanca de status), `OnPostExcluirAsync` (valida remocao). Mockaria o `AppDbContext` ou usaria `InMemoryDatabase`.

**59. Qual framework de teste usaria e por que?**
R: **xUnit** — e o padrao da comunidade .NET, usado pela propria Microsoft. Suporta paralelismo por padrao, nao usa heranca como NUnit, tem `[Theory]` com `[InlineData]` para testes parametrizados.

**60. Como mockaria o DbContext?**
R: Duas opcoes: 1) `UseInMemoryDatabase("TestDb")` — cria banco fake em memoria, mais simples mas com limitacoes (nao valida FK/constraints). 2) Moq + `DbContextOptions<AppDbContext>` mockado — mais controle, mas mais verboso. Para testes de integracao, usaria SQLite in-memory.

**61. O que e Arrange-Act-Assert?**
R: Padrao de organizacao de testes. **Arrange**: configura dados e dependencias. **Act**: executa a acao sendo testada. **Assert**: verifica o resultado. Ex: Arrange (criar context com tarefa), Act (chamar OnPostConcluirAsync), Assert (verificar status = Concluida).

**62. Como testaria validacao de formulario?**
R: Criaria um `CreateModel`, setaria `Tarefa.Titulo = ""`, adicionaria manualmente o erro no ModelState: `model.ModelState.AddModelError("Tarefa.Titulo", "Required")`, chamaria `OnPostAsync()`, e verificaria que retorna `Page()` (nao RedirectToPage).

**63. Deveria testar metodos privados diretamente?**
R: Nao. Metodos privados sao detalhes de implementacao — testo atraves dos metodos publicos que os chamam. Se um metodo privado e complexo o suficiente para precisar de teste proprio, provavelmente deveria ser extraido para uma classe/servico separado.

---

### CATEGORIA 8: Tratamento de Erros e Logging

**64. Como sua app lida com erros?**
R: Em Development: `UseDeveloperExceptionPage()` mostra stack trace + `UseMigrationsEndPoint()` para erros de DB. Em producao: `UseExceptionHandler("/Error")` redireciona para pagina generica. Nos handlers, retorno `NotFound()` para entidades inexistentes. Nao tenho try-catch global nem logging estruturado — seria uma melhoria.

**65. Qual a diferenca entre UseExceptionHandler e try-catch?**
R: `UseExceptionHandler` e um middleware global — captura QUALQUER excecao nao tratada no pipeline. try-catch e local, dentro de um handler especifico. O middleware e a "rede de seguranca" final. Uso ambos: try-catch para erros esperados com tratamento especifico, middleware para erros inesperados.

**66. Que framework de logging usaria?**
R: O built-in `ILogger<T>` para logging basico (ja integrado no DI). Para producao, adicionaria **Serilog** com sinks para arquivo, Seq, ou Application Insights. Logging estruturado (JSON) permite consultas e alertas. Configuraria log levels no appsettings por namespace.

**67. Quais os log levels e quando usar cada?**
R: `Debug` — detalhes internos (SQL queries). `Information` — eventos normais (tarefa criada). `Warning` — algo inesperado mas nao fatal (tarefa nao encontrada). `Error` — falha em operacao (SaveChanges falhou). `Critical` — app vai cair (banco inacessivel). Em producao, nível minimo = Information.

**68. O que acontece se o banco estiver fora do ar?**
R: Atualmente, `db.Database.Migrate()` no startup lanca excecao e a app nao sobe. Em runtime, qualquer query lanca `SqlException`. A pagina de erro generico seria exibida. Melhoria: adicionar health check (`MapHealthChecks`) e retry policy com Polly.

**69. Como implementaria paginas de erro customizadas?**
R: Ja tenho `UseExceptionHandler("/Error")` que redireciona para `Error.cshtml`. Para 404 especifico: `app.UseStatusCodePagesWithReExecute("/Error/{0}")` e criar pagina que recebe o status code. Mostraria mensagem amigavel sem expor detalhes internos.

---

### CATEGORIA 9: Banco de Dados e SQL Server

**70. Por que desenhou o schema dessa forma?**
R: Uma tabela `Tarefas` com 4 colunas — o minimo necessario. Id como PK Identity (auto-increment pelo banco). Titulo como nvarchar(200) NOT NULL. Status como string (legibilidade). CriadoEm como datetime2 (precisao). Normalizado — nao ha redundancia.

**71. Que indices voce adicionaria?**
R: PK em Id ja tem indice clustered automatico. Adicionaria indice em `Status` se filtrasse por status frequentemente. Indice composto `(Status, CriadoEm DESC)` para a query da Index que ordena por data. Em tabelas pequenas, o overhead de indices pode nao valer.

**72. Como funcionam migrations do EF Core?**
R: `dotnet ef migrations add <Nome>` compara o modelo C# com o ultimo snapshot e gera codigo C# descrevendo as mudancas (Up/Down). `dotnet ef database update` executa o Up no banco e registra na tabela `__EFMigrationsHistory`. Cada migration tem timestamp no nome para ordenacao.

**73. Como faria rollback de uma migration ja aplicada?**
R: `dotnet ef database update <MigrationAnterior>` executa o metodo `Down` de todas as migrations ate aquela. Depois `dotnet ef migrations remove` remove o arquivo. Cuidado em producao: Down pode perder dados (drop table/column). Melhor criar nova migration para corrigir.

**74. Qual a diferenca entre hard delete e soft delete?**
R: **Hard delete**: `Remove()` → DELETE SQL, dado perdido para sempre. **Soft delete**: adicionar `bool IsDeleted` na entidade, setar true em vez de deletar. Query filter global: `modelBuilder.Entity<Tarefa>().HasQueryFilter(t => !t.IsDeleted)`. Permite recuperar dados. Minha app usa hard delete por simplicidade.

**75. Qual a diferenca entre indice clustered e non-clustered?**
R: **Clustered**: ordena fisicamente os dados na tabela (so pode ter 1 por tabela, geralmente a PK). **Non-clustered**: estrutura separada com ponteiro para os dados (pode ter varios). A PK `Id` ja e clustered. Indices adicionais seriam non-clustered.

**76. Como gerenciaria connection string entre ambientes (dev/staging/prod)?**
R: `appsettings.json` para padrao, `appsettings.Development.json` para dev (sobreescreve). Em producao: variavel de ambiente `ConnectionStrings__DefaultConnection` ou Azure Key Vault. O configuration system do ASP.NET Core faz merge automatico por ambiente.

---

### CATEGORIA 10: Extensoes Hipoteticas

**77. Como adicionaria busca/pesquisa na listagem?**
R: Input de texto com `[BindProperty(SupportsGet = true)] public string? Busca`. Na query: `.Where(t => string.IsNullOrEmpty(Busca) || t.Titulo.Contains(Busca))`. O EF traduz `Contains` para `LIKE '%valor%'` no SQL. Para busca full-text, usaria Full-Text Search do SQL Server.

**78. Como implementaria real-time com SignalR?**
R: Instalaria `Microsoft.AspNetCore.SignalR`. Criaria Hub: `TarefasHub` com metodo `NotificarAtualizacao()`. No `Program.cs`: `builder.Services.AddSignalR()` e `app.MapHub<TarefasHub>("/tarefasHub")`. Nos handlers, apos SaveChanges, notificaria os clientes conectados. No frontend, client JS se conectaria ao hub.

**79. E se precisasse de API REST para mobile?**
R: Adicionaria `builder.Services.AddControllers()` e `app.MapControllers()`. Criaria `Controllers/TarefasController.cs` com `[ApiController]` e `[Route("api/tarefas")]`. Retornaria JSON. O DbContext e models seriam reutilizados. Poderia manter Razor Pages para web e API para mobile simultaneamente.

**80. Como implementaria soft delete?**
R: Adicionaria `public bool Excluido { get; set; }` na Tarefa. Migration para coluna `bit DEFAULT 0`. Query filter global no DbContext: `entity.HasQueryFilter(t => !t.Excluido)`. No ExcluirAsync, setaria `tarefa.Excluido = true` em vez de Remove. Para ver excluidos: `_context.Tarefas.IgnoreQueryFilters()`.

**81. Como containerizaria com Docker?**
R: Dockerfile multi-stage: 1) `FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build` para compilar. 2) `FROM mcr.microsoft.com/dotnet/aspnet:10.0` para runtime. docker-compose.yml com servico da app + servico SQL Server. Connection string apontaria para o container do SQL. `EXPOSE 8080`.

**82. Como adicionaria CI/CD?**
R: GitHub Actions: workflow com steps `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet publish`. Para migrations: step separado rodando `dotnet ef database update` contra o banco de staging/prod. Deploy para Azure App Service ou Docker registry.

**83. Introduziria Repository Pattern? Por que ou por que nao?**
R: Para esse escopo, NAO. O DbContext ja e um Repository + Unit of Work. Adicionar outra camada seria abstracao desnecessaria. Introduziria se: tivesse logica de negocio complexa, precisasse trocar ORM, ou quisesse isolar melhor para testes. Muitos times adotam por convencao, mas nao e obrigatorio.

**84. Como adicionaria background jobs?**
R: Para jobs simples: `IHostedService` ou `BackgroundService` do ASP.NET Core (ex: limpar tarefas antigas diariamente). Para jobs robustos: Hangfire (dashboard + retry + persistencia) ou Quartz.NET. Registraria com `builder.Services.AddHostedService<LimpezaService>()`.

**85. Como implementaria undo/restore para itens excluidos?**
R: Soft delete (campo `Excluido` + `ExcluidoEm`). Pagina separada "Lixeira" listando excluidos com `IgnoreQueryFilters()`. Botao "Restaurar" setaria `Excluido = false`. Limpeza automatica via background job apos 30 dias.

**86. Como lidaria com 1 milhao de registros?**
R: Paginacao obrigatoria (server-side com Skip/Take). Indices nos campos filtrados. `AsNoTracking()` em todas as reads. Considerar projecao com `Select()` em vez de carregar entidade inteira. Para listagem: paginacao por cursor (mais eficiente que offset). Cache da contagem total.

---

### CATEGORIA 11: C# e .NET Geral

**87. O que sao namespaces file-scoped? Voce usa?**
R: Sim, uso `namespace TaskManager.Models;` (com ponto-e-virgula) em vez de `namespace TaskManager.Models { ... }` com chaves. Introducao do C# 10. Reduz indentacao — todo o arquivo pertence ao namespace. Mais limpo e moderno.

**88. O que e o operador `is not null` que voce usa?**
R: Pattern matching do C# 9+. `if (tarefa is not null)` e equivalente a `if (tarefa != null)` mas mais expressivo. Tambem evita problemas com sobrecarga do operador `==`. E o padrao moderno recomendado.

**89. Por que usa `=> Set<Tarefa>()` no DbSet em vez de `{ get; set; }`?**
R: `public DbSet<Tarefa> Tarefas => Set<Tarefa>();` e um expression-bodied property. Evita warning de nullable — `DbSet` nao pode ser null em runtime (o EF Core inicializa), mas `{ get; set; }` geraria warning CS8618. Essa sintaxe e recomendada pela documentacao do EF Core.

**90. O que e `string.Empty` vs `""`?**
R: Sao equivalentes. `string.Empty` e um campo readonly estatico. `""` e um literal. Em termos de performance sao iguais (string interning). `string.Empty` e mais explicito sobre a intencao (nao e uma string esquecida).

**91. Explique o top-level statements no Program.cs.**
R: Desde C# 9/.NET 6, nao preciso de classe `Program` com `Main()`. O compilador gera automaticamente. O codigo no Program.cs executa diretamente. Simplifica apps simples. O `args` esta disponivel implicitamente. A classe gerada e `partial`, posso estende-la se necessario.

**92. O que sao records e quando usaria?**
R: Records sao tipos imutaveis com igualdade por valor (C# 9+). `public record TarefaDto(string Titulo, string Status)`. Ideais para DTOs, responses de API, value objects. Nao usei na Tarefa porque ela precisa ser mutavel (EF Core modifica propriedades).

---

### CATEGORIA 12: Perguntas Comportamentais sobre o Codigo

**93. Qual foi a parte mais dificil desse desafio?**
R: Configurar o ambiente (feeds NuGet internos da Bosch gerando erros SSL) e resolver conflitos de namespace entre `Pages.Tarefas` e propriedades chamadas `Tarefas`. O CRUD em si e direto, mas edge cases de ambiente consomem tempo.

**94. Como voce debugaria um problema em producao?**
R: 1) Verificar logs (Application Insights, Serilog). 2) Reproduzir localmente com dados similares. 3) Verificar metricas (CPU, memoria, queries lentas). 4) Health checks para status dos servicos. 5) Se necessario, habilitar logging verbose temporariamente. 6) Feature flags para rollback rapido.

**95. Como voce faz code review?**
R: Verifico: 1) A logica resolve o problema? 2) Tem testes? 3) Seguranca (SQL injection, XSS, CSRF). 4) Performance (N+1, queries sem filtro). 5) Convencoes do time (naming, estrutura). 6) Tratamento de erro. 7) O PR e pequeno e focado? Dou feedback construtivo com sugestoes, nao so criticas.

**96. Como priorizou o que implementar no tempo disponivel?**
R: Foco no MVP: Model → DbContext → Migration → Pages CRUD (Index, Create) → Concluir/Excluir → Edit → Layout. Funcionalidade primeiro, polimento depois. Nao gastei tempo com auth ou testes porque o requisito era o CRUD funcionando.

**97. Qual Design Pattern voce usou e por que?**
R: **Dependency Injection** (injecao do DbContext). **Repository** implícito (DbContext = Repository + UoW). **Page Controller** (cada Razor Page e um controller). **PRG (Post-Redirect-Get)** nos handlers POST (RedirectToPage evita resubmissao). Nao forcei patterns — usei o que o framework oferece naturalmente.

**98. Como garantiria qualidade de codigo no time?**
R: 1) Code review obrigatorio (PR). 2) Linting com `.editorconfig` e analyzers. 3) Testes automatizados no CI. 4) Convencoes documentadas. 5) Pair programming para features complexas. 6) Branch protection rules no Git.

**99. O que voce faria diferente se comecasse de novo?**
R: 1) Criaria testes desde o inicio (TDD). 2) Usaria ViewModel/DTO nos forms em vez de bind direto na entidade. 3) Adicionaria logging desde o comeco. 4) Separaria servico do PageModel. 5) Planejaria a estrutura de pastas antes de codar.

**100. Como voce se mantem atualizado com .NET?**
R: Documentacao oficial da Microsoft, blog do .NET (devblogs.microsoft.com), .NET Conf anual, newsletters (The Morning Brew, ASP.NET Weekly), repositorios oficiais no GitHub (dotnet/aspnetcore), e pratica constante com projetos pessoais.

## Observacoes do Ambiente
- Maquina com feeds internos Azure DevOps configurados no NuGet (geram warnings SSL, mas nao afetam o funcionamento)
- Pacotes instalados normalmente via nuget.org
- LocalDB ja vem instalado com Visual Studio / SQL Server Express
