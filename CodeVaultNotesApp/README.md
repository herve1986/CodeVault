
```powershell
dotnet ef migrations add Initial --startup-project CodeVault.Api.Host --project CodeVault.Infrastructure --output-dir Persistences/Migrations
dotnet ef migrations script --idempotent -o "CodeVault.Infrastructure/Persistences/Scripts/idempotent.sql" -s "CodeVault.Api.Host" -p "CodeVault.Infrastructure" -c CodeVaultContext
```

