# REST with ASP.NET 10

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=csharp&logoColor=white)

API REST desenvolvida em **ASP.NET Core (.NET 10)** com foco em boas práticas e **arquitetura em camadas**, separando responsabilidades entre Controllers, Services, Models e Utils.

---

## Arquitetura do Projeto

```text
RESTWITHASPNET10/
├── Controllers/
│   ├── GreetingController.cs   # Endpoint de saudação com contador incremental
│   ├── MathController.cs       # Endpoints matemáticos (arquitetura em camadas)
│   └── MathControllerV1.cs     # Versão inicial preservada (V1)
├── Model/
│   └── Greeting.cs             # Record de resposta do GreetingController
├── Services/
│   └── MathService.cs          # Regras de negócio e cálculos matemáticos
├── Utils/
│   └── NumberHelp.cs           # Validação (IsNumeric) e conversão (ConvertDecimal)
└── Program.cs                  # Configuração da aplicação e injeção de dependência
```

### Separação de Responsabilidades

- **Controllers**: recebem as requisições HTTP, validam os parâmetros de entrada com `NumberHelp`, delegam o cálculo para `MathService` e retornam os status HTTP adequados (`200 OK`, `400 Bad Request`).
- **Services**: concentram a lógica de negócio das operações matemáticas e validações de domínio (como impedir divisão por zero e raiz quadrada de números negativos).
- **Utils**: agrupam utilitários reutilizáveis de validação e conversão numérica (`NumberHelp`).
- **Model**: define os modelos de dados da API (`Greeting`).

---

## Endpoints

### Math (`/Math`)

| Método | Rota | Descrição | Exemplo |
| :---: | :--- | :--- | :--- |
| `GET` | `/Math/sum/{firstNumber}/{secondNumber}` | Soma dois números | `/Math/sum/10/5` → `15` |
| `GET` | `/Math/subtraction/{firstNumber}/{secondNumber}` | Subtrai o segundo número do primeiro | `/Math/subtraction/10/5` → `5` |
| `GET` | `/Math/multiplication/{firstNumber}/{secondNumber}` | Multiplica dois números | `/Math/multiplication/10/5` → `50` |
| `GET` | `/Math/division/{firstNumber}/{secondNumber}` | Divide o primeiro número pelo segundo | `/Math/division/10/4` → `2.5` |
| `GET` | `/Math/square-root/{number}` | Calcula a raiz quadrada de um número | `/Math/square-root/81` → `9` |

#### Tratamento de Erros

- Entradas não numéricas retornam **`400 Bad Request`** com `"Invalid Input"`.
- Divisão por zero (`secondNumber == 0`) lança `DivideByZeroException` no serviço e retorna **`400 Bad Request`**.
- Raiz quadrada de número negativo (`number < 0`) lança `ArgumentOutOfRangeException` no serviço e retorna **`400 Bad Request`**.

### Math V1 (`/MathControllerV1`)

| Método | Rota | Descrição | Exemplo |
| :---: | :--- | :--- | :--- |
| `GET` | `/MathControllerV1/sum/{firstNumber}/{secondNumber}` | Versão inicial preservada da operação de soma | `/MathControllerV1/sum/3/4` → `7` |

### Greeting (`/Greeting`)

| Método | Rota | Descrição | Exemplo |
| :---: | :--- | :--- | :--- |
| `GET` | `/Greeting?name={name}` | Retorna uma saudação com ID sequencial (padrão: `World`) | `/Greeting?name=Bernardo` → `{"id":1,"content":"Hello, Bernardo"}` |

---

## Como Executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Rodando localmente

```bash
# Clonar o repositório
git clone https://github.com/BernardoFM1/restwithaspnet.git
cd restwithaspnet

# Restaurar dependências e compilar
dotnet build

# Executar a aplicação
dotnet run
```

A API ficará disponível em:

- **HTTP**: `http://localhost:5251`
- **HTTPS**: `https://localhost:7261`
- **OpenAPI (Development)**: `http://localhost:5251/openapi/v1.json`

### Exemplos de Requisição

```bash
curl http://localhost:5251/Math/sum/10/5
curl http://localhost:5251/Math/subtraction/10/5
curl http://localhost:5251/Math/multiplication/10/5
curl http://localhost:5251/Math/division/10/4
curl http://localhost:5251/Math/square-root/81
curl "http://localhost:5251/Greeting?name=Bernardo"
```
