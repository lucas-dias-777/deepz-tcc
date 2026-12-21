# Deepz — Sistema de Logística e Transporte

Projeto de TCC: plataforma de logística que conecta clientes, motoristas e operação em um único sistema, com aplicação web e aplicação desktop integradas ao mesmo banco de dados SQL Server.

## O que o sistema faz

- Cadastro e gestão de clientes, motoristas e veículos
- Pedidos de frete e viagens coletivas, com itinerários
- Gestão de entregas, ocorrências e cancelamentos
- Avaliações e status/prioridade de motoristas
- Controle financeiro da operação
- Relatórios em PDF

## Estrutura do repositório

| Pasta | Conteúdo | Stack |
|---|---|---|
| `web/` | Site e área do cliente/motorista: cadastro, login, orçamento, gestão e relatórios | PHP, JavaScript, HTML, CSS |
| `desktop/` | Sistema interno da operação: dashboard, motoristas, entregas, pedidos, finanças e usuários | C# WinForms (.NET) |
| `banco/` | Script de criação do banco (16 tabelas) | SQL Server |

## Banco de dados

O modelo cobre `clientes`, `motoristas`, `veiculos`, `pedidos_frete`, `viagens_coletivas`, `itinerarios`, `avaliacoes`, `movimentacoes_financeiras`, `ocorrencias_usuarios`, `logs_cancelamento` e tabelas de apoio de status e prioridade. Veja `banco/schema.sql`.

## Como rodar

### Web
1. Sirva a pasta `web/` com PHP (XAMPP/WAMP ou `php -S localhost:8000 -t web`).
2. Habilite a extensão `sqlsrv` do PHP.
3. Configure a conexão por variáveis de ambiente (`DB_SERVER`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`) — veja `web/php/config.php`. Credenciais reais nunca são versionadas.

### Desktop
1. Abra `desktop/MercadoDeepz.slnx` no Visual Studio.
2. Restaure os pacotes NuGet.
3. Defina a variável de ambiente `DEEPZ_CONNECTION_STRING` com a sua conexão SQL Server, ou ajuste o padrão em `desktop/Repository/Conexao.cs`.

### Banco
Execute `banco/schema.sql` em uma instância do SQL Server para criar as tabelas.

## Autor

**Lucas Dias Durães** — Desenvolvedor Full Stack em formação.
