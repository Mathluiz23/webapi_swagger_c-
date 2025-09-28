# 📋 EXEMPLO - appsettings.Local.json

Crie um arquivo chamado `appsettings.Local.json` na raiz do projeto com suas configurações locais:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*", 
  "ConnectionStrings": {
    "AppDbConnectionString": "Server=localhost;Database=SeuBanco;User=SeuUsuario;Password=SuaSenha;"
  }
}
```

⚠️ **IMPORTANTE:**
- Este arquivo NÃO será enviado para o GitHub (está no .gitignore)
- Substitua os valores pelos seus dados reais
- Mantenha suas senhas seguras!