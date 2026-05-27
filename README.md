# Controle de Ocorrências de Transporte

Sistema ASP.NET Core MVC em .NET 8 para substituir o controle manual do Informe de Transportes.

## Arquitetura
- ASP.NET Core MVC
- C# / .NET 8
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity para login e perfis
- Bootstrap 5
- Services para regra de negócio, dashboard e exportação

## Perfis
- Administrador: cria, edita, exclui e visualiza tudo.
- Responsável: cria e atualiza ocorrências atribuídas a ele.
- Visualizador: apenas consulta.

## Usuários iniciais
- admin@empresa.com / 123456
- responsavel@empresa.com / 123456
- visualizador@empresa.com / 123456

## Como executar no Visual Studio
1. Instale o .NET 8 SDK.
2. Instale SQL Server ou SQL Server Express.
3. Abra o arquivo `TransporteOcorrencias.csproj` no Visual Studio 2022.
4. Ajuste a conexão em `appsettings.json`.
5. Abra o Package Manager Console e rode:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
6. Execute o projeto.

## String de conexão
Exemplo local:
```json
"DefaultConnection": "Server=localhost;Database=TransporteOcorrenciasDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=TransporteOcorrenciasDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

## Regras implementadas
- Toda ocorrência possui responsável e prazo.
- Ocorrências vencidas são marcadas automaticamente como Atrasada.
- Apenas Administrador exclui.
- Responsável só edita ocorrências atribuídas a ele.
- Visualizador apenas consulta.
- Alterações geram histórico.
- Ocorrências críticas aparecem destacadas.

## Melhorias futuras
- Envio automático de e-mail/Teams/WhatsApp para cobranças.
- Upload real de anexos com armazenamento em pasta ou blob storage.
- Gráficos com Chart.js.
- SLA por transportadora.
- Aprovação de plano de ação.
- Integração com Power BI.
- API REST para integração com sistemas internos.
