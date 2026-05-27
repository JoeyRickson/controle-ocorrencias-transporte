# Sistema de Controle de Ocorrências de Transporte

Sistema web desenvolvido em ASP.NET Core MVC para registro, acompanhamento, tratativa e encerramento de ocorrências relacionadas ao transporte/logística.

O objetivo do projeto é substituir controles manuais de "Informe de Transportes", centralizando problemas operacionais, responsáveis, prazos, tratativas e indicadores gerenciais em uma única plataforma.

---

# Status do projeto

Projeto em versão MVP/Demonstração Técnica.

A solução atualmente utiliza banco em memória (`InMemoryDatabase`) para facilitar:
- demonstrações
- testes rápidos
- apresentação de conceito
- desenvolvimento local sem dependência de SQL Server

Por esse motivo:

⚠️ Os dados cadastrados são temporários e são perdidos ao reiniciar a aplicação.

O projeto já possui estrutura preparada para futura migração para SQL Server corporativo.

---

# Principais funcionalidades

## Controle de ocorrências

- Cadastro de ocorrências
- Registro de impacto operacional
- Controle de prioridade
- Controle de SLA/prazo
- Controle de status
- Identificação de área impactada
- Identificação da transportadora
- Plano de ação
- Causa raiz
- Ação corretiva

---

## Dashboard gerencial

Painel central com:
- Quantidade de ocorrências abertas
- Ocorrências resolvidas
- Ocorrências atrasadas
- Paradas de linha
- Paradas evitadas
- Tempo médio de resolução
- Ocorrências críticas
- Indicadores por área
- Indicadores por transportadora
- Indicadores por prioridade

---

## Controle de tratativas

- Comentários operacionais
- Atualizações de cobrança
- Histórico automático
- Registro de alterações
- Rastreabilidade das ações

---

## Controle de acesso

O sistema possui segregação de perfil:

| Perfil | Permissões |
|---|---|
| Administrador | Controle total |
| Responsável | Consulta e tratativas |
| Visualizador | Apenas consulta |

---

# Regras implementadas

- Toda ocorrência possui responsável.
- Toda ocorrência possui prazo.
- Ocorrências vencidas são marcadas automaticamente como "Atrasada".
- Apenas Administrador pode resolver/fechar ocorrência.
- Comentários geram histórico.
- Fechamento gera data de conclusão.
- Ocorrências resolvidas permanecem consultáveis.
- Cadastro de usuários exige autorização administrativa.

---

# Tecnologias utilizadas

## Backend

- C#
- .NET 8
- ASP.NET Core MVC
- Entity Framework Core

---

## Frontend

- Razor Pages
- Bootstrap 5
- HTML5
- CSS3

---

## Banco de dados

### Atual (demonstração)

```csharp
options.UseInMemoryDatabase("TransporteDemo");
```

Banco temporário utilizado apenas para demonstração.

---

### Estrutura futura preparada

O projeto possui arquivo SQL:

```text
BancoDados_Inicial.sql
```

Preparado para:
- SQL Server
- SQL Server Express
- IIS
- ambiente corporativo

---

# Publicação web

Durante os testes e demonstração, o sistema foi disponibilizado externamente utilizando:

- Cloudflare Tunnel

Permitindo:
- acesso remoto
- acesso externo via HTTPS
- demonstração online sem hospedagem cloud

Comando utilizado:

```bash
cloudflared tunnel --url http://localhost:5000 --protocol http2
```

---

# Observações técnicas importantes

## HTTPS Redirection

Durante a publicação externa via Cloudflare Tunnel, foi necessário comentar a linha abaixo:

```csharp
// app.UseHttpsRedirection();
```

Isso evita conflitos entre HTTPS local e HTTPS gerenciado pelo Cloudflare Tunnel.

Em ambiente corporativo definitivo, essa configuração pode ser revertida conforme a arquitetura da empresa.

---

## Autenticação

A autenticação atual é demonstrativa e baseada em Session.

Para produção recomenda-se:

- ASP.NET Core Identity completo
- Hash de senha
- Controle real de Roles
- Recuperação de senha
- Auditoria de login
- MFA/2FA

---

# Estrutura do projeto

```text
Controllers/
Data/
Models/
Services/
ViewModels/
Views/
wwwroot/
BancoDados_Inicial.sql
README.md
```

---

# Como executar

## Requisitos

- .NET 8 SDK
- Visual Studio 2022
- SQL Server (futuro ambiente produtivo)

---

## Executar localmente

```bash
dotnet restore
dotnet run
```

Acesse:

```text
http://localhost:5000
```

---

## Publicação externa temporária

Executar:

```bash
cloudflared tunnel --url http://localhost:5000 --protocol http2
```

---

# Comandos Git utilizados

## Inicializar repositório

```bash
git init
```

---

## Adicionar arquivos

```bash
git add .
```

---

## Criar commit

```bash
git commit -m "Primeira versão do sistema de controle de ocorrências de transporte"
```

---

## Criar branch main

```bash
git branch -M main
```

---

## Vincular ao GitHub

```bash
git remote add origin https://github.com/JoeyRickson/controle-ocorrencias-transporte.git
```

---

## Publicar projeto

```bash
git push -u origin main
```

---

## Atualizações futuras

```bash
git add .
git commit -m "Descrição da alteração"
git push
```

---

# Usuários demonstrativos

O sistema permite cadastro de usuários.

O cadastro exige autorização administrativa.

Usuário demo:

```text
admin@empresa.com
123456
```

---

# Evolução futura planejada

- SQL Server definitivo
- Hospedagem IIS
- API REST
- Integração ERP/TMS
- Integração WhatsApp
- Integração Telegram
- Integração Microsoft Teams
- Notificações automáticas
- Upload de evidências/anexos
- Dashboard com gráficos avançados
- SLA por prioridade
- SLA por transportadora
- Workflow de aprovação
- Power BI
- Auditoria avançada
- Active Directory
- Controle avançado de permissões

---

# Objetivo corporativo

A solução busca:
- aumentar rastreabilidade
- reduzir falhas operacionais
- centralizar informações
- melhorar tempo de resposta
- reduzir risco de parada de linha
- aumentar controle gerencial
- melhorar governança operacional

---

# Autor

Projeto desenvolvido como proposta de melhoria contínua para controle operacional de transportes/logística.
