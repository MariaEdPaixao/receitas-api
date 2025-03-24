# Receitas da Duda API

## Visão Geral
A API **Receitas da Duda** permite a gestão de receitas culinárias. Ela fornece endpoints para criar, ler, atualizar e excluir receitas. Cada receita possui um ID único, título, descrição, ingredientes, instruções, categoria e data de criação.

## Tecnologias Utilizadas
- **.NET 6+**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server (ou outro banco de dados relacional)**

## Endpoints Disponíveis

### 1. Listar todas as receitas
**GET** `/api/RecipeCooks`

#### Respostas:
- **200 OK**: Retorna a lista de receitas cadastradas.

### 2. Buscar uma receita pelo ID
**GET** `/api/RecipeCooks/{id}`

#### Parâmetros:
- `id` (Guid) - Identificador único da receita.

#### Respostas:
- **200 OK**: Retorna os dados da receita.
- **404 Not Found**: Caso a receita não seja encontrada.

### 3. Criar uma nova receita
**POST** `/api/RecipeCooks`

#### Corpo da Requisição (JSON):
```json
{
  "title": "Nome da Receita",
  "description": "Descrição detalhada",
  "ingredients": "Lista de ingredientes",
  "instructions": "Passo a passo",
  "category": 2
}
```

#### Respostas:
- **201 Created**: Retorna a receita criada.
- **400 Bad Request**: Caso os dados de entrada sejam inválidos.

### 4. Atualizar uma receita existente
**PUT** `/api/RecipeCooks/{id}`

#### Parâmetros:
- `id` (Guid) - Identificador da receita a ser atualizada.

#### Corpo da Requisição (JSON):
```json
{
  "id": "guid-da-receita",
  "title": "Novo Nome",
  "description": "Nova Descrição",
  "ingredients": "Novos ingredientes",
  "instructions": "Novas instruções",
  "category": "Lunch"
}
```

#### Respostas:
- **204 No Content**: Atualiza a receita sem retornar conteúdo.
- **400 Bad Request**: Se o ID da URL for diferente do ID do corpo da requisição.
- **404 Not Found**: Caso a receita não seja encontrada.

### 5. Excluir uma receita
**DELETE** `/api/RecipeCooks/{id}`

#### Parâmetros:
- `id` (Guid) - Identificador da receita a ser excluída.

#### Respostas:
- **204 No Content**: Exclusão bem-sucedida.
- **404 Not Found**: Caso a receita não seja encontrada.

## Enum de Categorias
A categoria da receita deve pertencer a um dos seguintes valores:
- `Breakfast`
- `Lunch`
- `Dinner`
- `Dessert`
- `Snack`

## Configuração do Banco de Dados
A API utiliza o **Entity Framework Core** para persistência. Para aplicar as migrações e criar o banco de dados, execute:
```sh
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Como Executar a API
1. Clone este repositório.
2. Instale as dependências com `dotnet restore`.
3. Configure a string de conexão no `appsettings.json`.
4. Execute a API com:
```sh
dotnet run
```

A API ficará disponível em `http://localhost:5000` (ou `https://localhost:5001` para HTTPS).

## Contato
Caso tenha dúvidas ou sugestões, entre em contato com o desenvolvedor.

