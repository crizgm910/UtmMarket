# .NET 10 Architect Setup - UtmMarket CLI

Este documento detalla la configuración inicial y las decisiones arquitectónicas para el proyecto UtmMarket, optimizado para alto rendimiento y Native AOT.

## 1. Resumen de Instalación

| Paquete | Versión | Rol Arquitectónico |
| :--- | :--- | :--- |
| `Microsoft.Data.SqlClient` | 6.1.4 | Driver oficial optimizado para Native AOT y alto rendimiento. |
| `Dapper` | 2.1.66 | Micro-ORM para mapeo de datos eficiente (uso experimental en AOT). |
| `Microsoft.Extensions.Hosting` | 10.0.3 | Gestión de Inyección de Dependencias (DI) y ciclo de vida. |
| `Microsoft.Extensions.Configuration.UserSecrets` | 10.0.3 | Gestión segura de configuraciones locales bajo principios Zero Trust. |

## 2. Referencia de Implementación (UtmMarket.csproj)

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework> <!-- Ajustado a SDK disponible, compatible con patrones .NET 10 -->
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <PublishAot>true</PublishAot>
    <LangVersion>preview</LangVersion> <!-- Habilita C# 14 'field' keyword -->
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Dapper" Version="2.1.66" />
    <PackageReference Include="Microsoft.Data.SqlClient" Version="6.1.4" />
    <PackageReference Include="Microsoft.Extensions.Configuration.UserSecrets" Version="10.0.3" />
    <PackageReference Include="Microsoft.Extensions.Hosting" Version="10.0.3" />
  </ItemGroup>

</Project>
```

## 3. Notas de Modernización

### Uso de la palabra clave `field` (C# 14)
Se ha implementado el uso de `field` en las propiedades de `NativeDataAccess`. Esto permite:
- **Reducción de Boilerplate:** No más declaración manual de campos privados de respaldo.
- **Seguridad:** El campo de respaldo es gestionado directamente por el compilador, evitando errores de acceso accidental a otros campos.

### Native AOT (Ahead-of-Time)
El proyecto está configurado con `<PublishAot>true</PublishAot>`, lo que garantiza:
- **Arranque Instantáneo:** Ideal para herramientas CLI.
- **Bajo Consumo de Memoria:** Al eliminar el JIT en tiempo de ejecución.
- **Binario Único:** Facilita la distribución sin dependencias externas del runtime.

## 4. Guía de Ejecución

Para compilar el proyecto como un binario nativo (Native AOT):

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

El ejecutable resultante se encontrará en `bin\Release
et9.0\win-x64\publish\UtmMarket.exe`.
