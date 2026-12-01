# Doceria Gourmet API — AS (Organização e Funcionamento da API)

API REST desenvolvida em **ASP.NET Core Minimal API (.NET 10)** com persistência em banco relacional **SQLite via Entity Framework Core**, organização por responsabilidade (`Models`, `Dtos` e `Data`), frontend integrado em `wwwroot/` e Collection de testes no **Bruno**.

---

## 📋 Tema e Objetivo

Este projeto consolida a evolução contínua da **AP1 → AP2 → AS** mantendo o tema de **Doceria Gourmet Online (cardápio e delivery)**:

- **AP1**: Criação da Minimal API com rotas CRUD em memória;
- **AP2**: Substituição da lista em memória pela persistência em SQLite com Entity Framework Core e integração do frontend na mesma origem;
- **AS**: Organização da arquitetura por responsabilidade (`Models`, `Dtos` e `Data`), separação dos tipos fora do `Program.cs`, namespaces e imports coerentes, validação dos testes completos no **Bruno** e comprovação de persistência após reinicialização.

---

## 🛠️ Tecnologias

| Camada | Tecnologia |
|---|---|
| Backend | ASP.NET Core Minimal API (.NET 10) |
| ORM / Banco | Entity Framework Core 10 + SQLite |
| Frontend | HTML5 + CSS3 + JavaScript Vanilla (`wwwroot/`) |
| Testes de Contrato | Bruno Collection (`bruno/`) |

---

## ⚙️ Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Bruno](https://www.usebruno.com/) (para executar a Collection em `bruno/`)
- Navegador web moderno (opcional, para visualizar a interface já integrada em `wwwroot/`)

---

## 📁 Estrutura de Pastas e Responsabilidades

```
├── Models/
│   └── Doce.cs                             # Entidade de domínio (tabela Doces no banco)
├── Dtos/
│   ├── DoceDto.cs                          # Record DTO de resposta da API
│   └── DoceInputDto.cs                     # Record DTO de entrada para POST e PUT
├── Data/
│   └── ApiDbContext.cs                     # DbContext do EF Core (DbSet<Doce> e seed inicial)
├── Migrations/                             # Migrations versionadas do EF Core
│   ├── 20261027211923_BancoInicial.cs
│   ├── 20261027211923_BancoInicial.Designer.cs
│   └── ApiDbContextModelSnapshot.cs
├── Properties/
│   └── launchSettings.json                 # Porta padrão da aplicação (http://localhost:5050)
├── wwwroot/                                # Interface web preservada da etapa anterior
│   ├── index.html                          # Estrutura da tela do cardápio
│   ├── app.js                              # Chamadas fetch aos endpoints /api/doces
│   └── style.css                           # Estilização da interface
├── bruno/                                  # Collection oficial de testes no Bruno
│   ├── environments/Local.bru              # Ambiente Local (baseUrl: http://localhost:5050)
│   ├── 00-status-api.bru                   # GET /api
│   ├── 01-listar-doces.bru                 # GET /api/doces (200)
│   ├── 02-criar-doce.bru                   # POST /api/doces (201, salva doceId)
│   ├── 03-buscar-doce-criado.bru           # GET /api/doces/{{doceId}} (200)
│   ├── 04-atualizar-doce.bru               # PUT /api/doces/{{doceId}} (200)
│   ├── 05-confirmar-atualizacao.bru        # GET /api/doces/{{doceId}} (200)
│   ├── 06-excluir-doce.bru                 # DELETE /api/doces/{{doceId}} (204)
│   ├── 07-buscar-doce-excluido.bru         # GET /api/doces/{{doceId}} (404)
│   ├── 08-criar-doce-persistencia.bru      # POST /api/doces (201, salva docePersistidoId)
│   ├── 09-consultar-doce-persistido.bru    # GET /api/doces/{{docePersistidoId}} (200 após reinício)
│   └── 10-buscar-doce-inexistente.bru      # GET /api/doces/9999 (404)
├── DoceriaApi.postman_collection.json      # Collection complementar (Postman)
├── Program.cs                              # Inicialização, DI do DbContext, middlewares e endpoints
├── DoceriaApi.csproj                       # Projeto .NET 10 com pacotes EF Core e SQLite
├── appsettings.json                        # Connection string DefaultConnection (doceria.db)
├── appsettings.Development.json
├── .gitignore                              # Ignora bin/, obj/, *.db, *.db-shm, *.db-wal
└── README.md
```

---

## 🗄️ Estratégia de Banco de Dados e Execução

### Como o banco é preparado?
O projeto utiliza **Migrations versionadas do Entity Framework Core** (na pasta `Migrations/`), com a migration `20261027211923_BancoInicial` que cria a tabela `Doces` e insere 10 doces iniciais (seed).

Ao iniciar a API, `Program.cs` executa `db.Database.Migrate()`, aplicando automaticamente as migrations pendentes e criando o arquivo `doceria.db` caso ainda não exista.

Se desejar aplicar as migrations manualmente pela CLI antes de iniciar:

```bash
dotnet ef database update
```

> **Observação:** O arquivo local `doceria.db` e arquivos temporários (`*.db-shm`, `*.db-wal`) não são versionados (estão no `.gitignore`), permitindo que qualquer avaliador crie o banco limpo a partir das migrations do repositório.

### Compilar e executar

```bash
dotnet build
dotnet run --urls http://localhost:5050
```

*(Com `Properties/launchSettings.json`, rodar apenas `dotnet run` também sobe em `http://localhost:5050`.)*

Com a API rodando:
- **API:** `http://localhost:5050/api/doces`
- **Frontend integrado (mesma origem):** `http://localhost:5050`

---

## 📡 Rotas da API

| Método | Rota | Descrição | Sucesso | Erro / Validação |
|---|---|---|---|---|
| `GET` | `/api` | Status da API | `200 OK` | — |
| `GET` | `/api/doces` | Lista todos os doces ordenados por ID | `200 OK` | — |
| `GET` | `/api/doces/{id}` | Busca doce por identificador | `200 OK` | `404 Not Found` |
| `POST` | `/api/doces` | Cadastra novo doce | `201 Created` | `400 Bad Request` |
| `PUT` | `/api/doces/{id}` | Atualiza doce existente | `200 OK` | `404 Not Found` / `400 Bad Request` |
| `DELETE` | `/api/doces/{id}` | Remove doce por ID | `204 No Content` | `404 Not Found` |

### Exemplos de JSON

**Requisição (`POST /api/doces` e `PUT /api/doces/{id}`):**

```json
{
  "nome": "Macaron Francês de Pistache",
  "categoria": "Sobremesas",
  "sabor": "Pistache",
  "preco": 9.50,
  "descricao": "Clássico doce francês crocante por fora e macio por dentro, com ganache de pistache.",
  "imagemUrl": "https://images.unsplash.com/photo-1569864358642-9d1684040f43?auto=format&fit=crop&w=500&q=80"
}
```

**Resposta (`201 Created` / `200 OK`):**

```json
{
  "id": 11,
  "nome": "Macaron Francês de Pistache",
  "categoria": "Sobremesas",
  "sabor": "Pistache",
  "preco": 9.50,
  "descricao": "Clássico doce francês crocante por fora e macio por dentro, com ganache de pistache.",
  "imagemUrl": "https://images.unsplash.com/photo-1569864358642-9d1684040f43?auto=format&fit=crop&w=500&q=80"
}
```

---

## 🧪 Como Testar no Bruno

A Collection oficial fica na pasta **`bruno/`**:

1. Abra o **Bruno** → **Open Collection** → selecione a pasta `bruno/`;
2. No canto superior direito, selecione o ambiente **`Local`** (`http://localhost:5050`);
3. Execute as requisições na sequência:
   1. `00 - Status da API` (`GET /api`) → `200`
   2. `01 - Listar Doces` (`GET /api/doces`) → `200`
   3. `02 - Criar Doce` (`POST /api/doces`) → `201` *(guarda automaticamente o `id` criado em `{{doceId}}`)*
   4. `03 - Buscar Doce Criado por ID` (`GET /api/doces/{{doceId}}`) → `200`
   5. `04 - Atualizar Doce Criado` (`PUT /api/doces/{{doceId}}`) → `200`
   6. `05 - Confirmar Atualização por ID` (`GET /api/doces/{{doceId}}`) → `200`
   7. `06 - Excluir Doce Criado` (`DELETE /api/doces/{{doceId}}`) → `204`
   8. `07 - Buscar Doce Excluído (404)` (`GET /api/doces/{{doceId}}`) → `404`
   9. `08 - Criar Segundo Doce (Persistência)` (`POST /api/doces`) → `201` *(guarda o novo `id` em `{{docePersistidoId}}`)*
   10. **Pare a aplicação (`Ctrl+C`) e inicie novamente** (`dotnet run --urls http://localhost:5050`)
   11. `09 - Consultar Doce Persistido (Após Reinício)` (`GET /api/doces/{{docePersistidoId}}`) → `200`
   12. `10 - Buscar Doce Inexistente (404)` (`GET /api/doces/9999`) → `404`

---

## 🎬 Vídeo de demonstração — AS

> 🔗 **Link público do vídeo da AS:**  
> **[INSIRA_AQUI_O_LINK_PUBLICO_DO_VIDEO_DA_AS]**
>
> *(Substitua pelo link público do vídeo novo da AS após publicar e testar em janela anônima. O vídeo anterior da AP2 era: `https://youtu.be/qfxr5nxZGOU`.)*
