# Korus-IA - Chat API com Semantic Kernel e Docker Model Runner

API de chat desenvolvida em .NET Core 9.0 que utiliza Microsoft Semantic Kernel para se comunicar com modelos de linguagem via **Docker Model Runner** (OpenAI-compatible API).

## Pré-requisitos

### 1. .NET SDK 9.0
- Baixe e instale: https://dotnet.microsoft.com/download/dotnet/9.0
- Verifique a instalação: `dotnet --version`

### 2. Docker Desktop com Model Runner
- Baixe e instale: https://www.docker.com/products/docker-desktop/
- Certifique-se que o Docker Desktop está rodando
- O **Docker Model Runner** deve estar ativo na porta **12434**
- Documentação: https://docs.docker.com/desktop/features/model-runner/

### 3. Modelo LLM
O modelo `ai/llama3.1:latest` deve estar disponível no Docker Model Runner.

Você pode gerenciar modelos através do Docker Desktop ou via linha de comando.

## Configuração do Projeto

### Verificar se o Docker Model Runner está rodando
```bash
# Windows/Linux/Mac
curl http://localhost:12434/
```

Se retornar "Docker Model Runner - The service is running", está funcionando corretamente.

## Executar o Projeto

### Opção 1: Via .NET CLI
```bash
cd src/Korus.Api
dotnet restore
dotnet run
```

A API estará disponível em:
- HTTP: `http://localhost:5090`

### Opção 2: Via Visual Studio
1. Abra o arquivo `Korus-IA.sln`
2. Pressione F5 ou clique em "Run"

## Testar a API

### Usando o arquivo .http (Visual Studio/VS Code)
Abra o arquivo `src/Korus.Api/Korus.Api.http` e execute os testes diretamente no editor.

### Usando cURL
```bash
# Teste básico
curl -X POST http://localhost:5090/documento/chat \
  -H "Content-Type: application/json" \
  -d "{\"prompt\": \"Olá! Como você está?\"}"

# Pergunta técnica
curl -X POST http://localhost:5090/documento/chat \
  -H "Content-Type: application/json" \
  -d "{\"prompt\": \"Explique o que é ASP.NET Core\"}"
```

### Usando PowerShell
```powershell
$body = @{
    prompt = "Olá! Como você está?"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5090/documento/chat" -Method Post -Body $body -ContentType "application/json"
```

## Endpoints da API

### POST /documento/chat
Envia uma mensagem para o chat e recebe resposta da IA.

**Request:**
```json
{
  "prompt": "Sua pergunta aqui"
}
```

**Response (Sucesso):**
```json
{
  "success": true,
  "response": "Resposta da IA...",
  "metadata": {
    "model": "ai/llama3.1:latest",
    "timestamp": "2025-11-05T10:30:00Z"
  }
}
```

**Response (Erro - Docker Model Runner não conectado):**
```json
{
  "success": false,
  "error": "Não foi possível conectar ao Docker Model Runner. Verifique se está rodando na porta 12434.",
  "details": "..."
}
```

**Response (Erro - Prompt vazio):**
```json
{
  "error": "Prompt não pode ser vazio"
}
```

## Alternar Modelo de IA

Para usar um modelo diferente, edite `src/Korus.Api/Program.cs` linha 12:

```csharp
// Modelo padrão
modelId: "ai/llama3.1:latest",

// Alternativa: use outro modelo disponível no Docker Model Runner
// modelId: "ai/gemma2:2b",
```

Certifique-se que o modelo escolhido está disponível no Docker Model Runner.




