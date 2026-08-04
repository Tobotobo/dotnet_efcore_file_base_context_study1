# dotnet_efcore_file_base_context_study1

## 概要

* データを JSON や CSV に保持できる EFCore のプロバイダを試す

### 参照

* FileBaseContext  
  https://github.com/dualbios/FileBaseContext  

* nuget - FileBaseContext  
  https://www.nuget.org/packages/FileBaseContext/

## 詳細

```bash
dotnet new console -n DotnetStudy
dotnet add DotnetStudy package Microsoft.EntityFrameworkCore --version 10.0.*
dotnet add DotnetStudy package FileBaseContext --version 6.0.0
```

```bash
dotnet run --project DotnetStudy
```

データベース名でフォルダが作られて、テーブルごとにファイルが作られる

![alt text](docs/images/1785803472125.png)

![alt text](docs/images/1785804084441.png)

![alt text](docs/images/1785804104756.png)