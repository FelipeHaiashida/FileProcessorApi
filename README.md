# FileProcessorApi

API REST desenvolvida com .NET 9 e ASP.NET Core para upload e processamento de arquivos de dados (CSV, JSON, Excel). Os registros processados são armazenados em um banco SQLite via Entity Framework Core e expostos através de endpoints paginados.

## Funcionalidades

- Upload de arquivos `.csv`, `.json` e `.xlsx` via `multipart/form-data`
- Pipeline de processamento agnóstico ao formato, com um parser dedicado por tipo de arquivo
- Registros processados armazenados como JSON estruturado no SQLite
- Consulta de arquivos enviados e seus registros através de uma API REST limpa
- Documentação interativa via Swagger UI

## Tecnologias

| Camada | Tecnologia |
|--------|------------|
| Framework | ASP.NET Core 9 Web API |
| ORM | Entity Framework Core + SQLite |
| Parsing CSV | CsvHelper |
| Parsing Excel | ClosedXML |
| Parsing JSON | System.Text.Json (nativo) |
| Documentação | Swashbuckle (Swagger / OAS 3.0) |

## Arquitetura

```
src/FileProcessorApi/
├── Controllers/        # Endpoints HTTP
├── Data/               # DbContext do EF Core
├── DTOs/               # Modelos de resposta da API
├── Models/             # Entidades do EF Core
└── Services/
    ├── Parsers/        # Um parser por formato de arquivo
    ├── ParserFactory   # Roteia para o parser correto pelo FileType
    └── FileProcessingService  # Orquestra upload → parse → persistência
```

Cada parser implementa `IFileParser` e retorna `List<Dictionary<string, string>>` — um formato de linha agnóstico ao schema. O orquestrador nunca sabe qual parser está chamando, então adicionar um novo formato exige apenas uma nova classe de parser e uma linha na factory.

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/files/upload` | Faz upload e processa um arquivo |
| `GET` | `/api/files` | Lista todos os arquivos enviados |
| `GET` | `/api/files/{id}` | Detalhes do arquivo com os registros processados |
| `GET` | `/api/records` | Todos os registros, paginados (`?page=1&pageSize=20`) |

## Como rodar

**Pré-requisito:** [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)

```bash
git clone https://github.com/FelipeHaiashida/FileProcessorApi.git
cd FileProcessorApi/src/FileProcessorApi
dotnet run
```

O banco SQLite (`fileprocessor.db`) é criado automaticamente na primeira execução.

Abra **http://localhost:5000/swagger** para explorar e testar a API de forma interativa.

## Exemplo: upload de CSV

```bash
curl -X POST http://localhost:5000/api/files/upload \
  -F "file=@dados.csv"
```

Resposta:

```json
{
  "id": 1,
  "fileName": "dados.csv",
  "fileType": "Csv",
  "uploadedAt": "2026-05-26T18:00:00Z",
  "status": "Completed",
  "recordCount": 3
}
```

Consultando os registros processados:

```bash
curl http://localhost:5000/api/files/1
```

```json
{
  "id": 1,
  "fileName": "dados.csv",
  "status": "Completed",
  "recordCount": 3,
  "records": [
    { "rowIndex": 0, "data": { "Nome": "Alice", "Idade": "30", "Cidade": "São Paulo" } },
    { "rowIndex": 1, "data": { "Nome": "Bob",   "Idade": "25", "Cidade": "Rio de Janeiro" } },
    { "rowIndex": 2, "data": { "Nome": "Carol", "Idade": "28", "Cidade": "Belo Horizonte" } }
  ]
}
```
