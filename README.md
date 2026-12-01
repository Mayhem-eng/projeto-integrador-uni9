# Pizzaria — Sistema Web de Gestão e Pedidos

ASP.NET Core MVC (.NET 8) · MySQL 8.4 · SQL escrito à mão com `MySqlConnector` · Session · Bootstrap 5

## Pré-requisitos
- .NET 8 SDK (ou Visual Studio 2022 com a carga de trabalho ASP.NET)
- Docker Desktop aberto

## Como rodar (banco no Docker, aplicação na sua máquina)
No terminal, dentro da pasta onde está o `Pizzaria.sln`:

```bash
docker compose up -d --wait db
dotnet run --project Pizzaria.csproj
```

Acesse http://localhost:5123. No Visual Studio: suba o banco com o primeiro comando, abra `Pizzaria.sln` e pressione F5.

Na primeira execução as tabelas são criadas e o banco é populado automaticamente (só quando está vazio).

## Alternativa: tudo no Docker
```bash
docker compose --profile app up -d --build
```
Acesse http://localhost:8080.

## Comandos úteis
```bash
docker compose --profile app down        # para os containers (mantém os dados)
docker compose --profile app down -v     # APAGA o banco; o seed roda de novo na próxima execução
docker compose logs -f db                # log do MySQL
docker exec -it pizzaria-db mysql -upizzaria -ppizzaria123 pizzaria   # console SQL
```

## Credenciais de teste
| Uso | Usuário | Senha |
|---|---|---|
| Administrador do sistema | admin@pizzaria.com | Admin@123 |
| MySQL (aplicação) | pizzaria | pizzaria123 |
| MySQL (root) | root | root123 |

As credenciais do admin aparecem na tela de login. Para ocultar, defina `"MostrarCredenciaisDeTeste": false`
no `appsettings.json`. São senhas de ambiente local: troque todas antes de publicar o sistema.

## Imagens
Veja `IMAGENS_NECESSARIAS.txt`. Cole os arquivos em `wwwroot/images/pizzas` e `wwwroot/images/bebidas`.

## Problemas comuns
- **Porta 3306 ocupada** (MySQL instalado na máquina): no `docker-compose.yml` troque para
  `"127.0.0.1:3307:3306"` e, no `appsettings.json`, use `Port=3307`.
- **"Unable to connect to any of the specified MySQL hosts"**: o banco não está no ar.
  Rode `docker compose up -d --wait db` e inicie a aplicação novamente.

## Estrutura
```
Areas/Admin/     painel administrativo (controllers e telas protegidas)
Controllers/     área pública: Home (cardápio), Carrinho, Conta
Data/            conexão, repositórios (SQL), criação das tabelas e seed
Infra/           filtro de acesso, Session, formatação e validação
Models/          entidades
Services/        carrinho de compras
ViewModels/      dados dos formulários
Views/           telas públicas
wwwroot/         CSS, JavaScript, bibliotecas e imagens
```
