# TEO Code First
These commands should be run under the following directory: `.\repos\TEO\TEO\TEO\TEO`

## Add Migration Deployment:
```
$env:ASPNETCORE_ENVIRONMENT='Local'
dotnet ef database update --context TEOContext
dotnet ef migrations add [Description] --context TEOContext
dotnet ef database update --context TEOContext
```

## Merge Code Changes:
```
$env:ASPNETCORE_ENVIRONMENT='Local'
dotnet ef database drop --context TEOContext
dotnet ef database update --context TEOContext
dotnet ef migrations add [Description] --context TEOContext
dotnet ef database update --context TEOContext
```

## Replace Deployment
```
$env:ASPNETCORE_ENVIRONMENT='Local'
dotnet ef database update 0 --context TEOContext
dotnet ef migrations remove --context TEOContext
dotnet ef migrations add [Description] --context TEOContext
dotnet ef database update --context TEOContext
```