# Security configuration

This repository must not contain live credentials. Put runtime values in the hosting platform, ASP.NET Core user-secrets, or environment variables using double underscores for nested keys.

Required secret/config values:

- `ConnectionStrings__TimTroProMaxDB`
- `JwtSettings__SecretKey`
- `EmailSettings__SmtpUsername`
- `EmailSettings__SmtpPassword`
- `GoogleAuth__ClientId`
- `GoogleAuth__ClientSecret`
- `FacebookAuth__AppId`
- `FacebookAuth__AppSecret`
- `Cloudinary__CloudName`
- `Cloudinary__ApiKey`
- `Cloudinary__ApiSecret`
- `Deepseek__ApiKey`
- `ApplicationInsights__ConnectionString`
- `Vnpay__TmnCode`
- `Vnpay__HashSecret`
- `Api__BaseUrl`
- `Vnpay__PaymentBackReturnUrl`


GitHub Actions deploy settings:

- `AZUREAPPSERVICE_CLIENT_ID` secret
- `AZUREAPPSERVICE_TENANT_ID` secret
- `AZUREAPPSERVICE_SUBSCRIPTION_ID` secret
- `AZURE_WEBAPP_NAME` repository variable
- `AZURE_WEBAPP_NAME_HCARE` repository variable

Before publishing, run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\secret-scan.ps1
```

If any real credential was ever committed or shared, rotate it in the provider dashboard. Removing it from the current files is not enough because old copies may still exist outside this working tree.




