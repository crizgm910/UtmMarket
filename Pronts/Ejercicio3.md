# UTMMarket - Consulta de Historial de Ventas por Rango de Fechas


## Rol

Actúa como un Principal Software Engineer especializado en Clean Architecture,
.NET 10, C# 14 y optimización para Native AOT. 
Debes respetar estrictamente principios SOLID, separación de capas
y diseño orientado al dominio.



## Contexto del Sistema

  1. Perfil Tecnológico y Restricciones:
   * Runtime: .NET 10.0 (LTS).
   * Lenguaje: C# 14 (Uso mandatorio de Primary Constructors, field keyword, Collection Expressions y Raw String Literals).
   * Arquitectura: Clean Architecture (Capas: Core, Application, Infrastructure, Presentation).
   * Native AOT: Sistema 100% compatible con compilación estática. Prohibido: Reflexión, dynamic, Reflection.Emit o ORMs dinámicos (No Dapper, No EF Core).
   * Acceso a Datos: ADO.NET puro con mapeo manual vía SqlDataReader y streaming mediante IAsyncEnumerable.


  2. Estado de los Módulos de Negocio:
   * Productos: CRUD completo, actualización atómica de stock y sistema de alertas de inventario crítico (filtrado en DB).
   * Clientes: Registro con validación de email único y búsqueda por email.
   * Ventas: Gestión transaccional de agregados (Venta + Detalles), captura de precios históricos y actualización de inventario post-venta.


  3. Implementación de Capas:
   * Core (Domain):
       * Entidades: Product, Customer, Sale, SaleDetail. Validaciones en setters con la palabra clave field.
       * Interfaces: Repositorios (IProductRepository, ICustomerRepository, ISaleRepository) y Casos de Uso (SRP/ISP).
   * Application (Logic):
       * Clases UseCaseImpl con Primary Constructors.
       * Mapeadores estáticos (ProductMapper, SaleMapper) para transformación de datos sin reflexión.
   * Infrastructure (Data):
       * Repositorios con lógica SQL manual y prevención de N+1 en ventas.
       * SqlConnectionFactory gestionada por IOptions y cargada mediante User Secrets.
       * DI: Registro vía bloques de extensión AddInfrastructure y AddApplication.
   * Presentation (UI):
       * Program.cs con menú interactivo (7 opciones), manejo manual de IServiceScope y entorno Development.


  4. Estructura de Archivos Clave:
   * src/Core/Entities/: Entidades de dominio.
   * src/Core/UseCases/: Interfaces de acciones de negocio.
   * src/Application/: Implementaciones de lógica y validación.
   * src/Infrastructure/Repositories/: Implementaciones ADO.NET (Manual Mapping).
   * src/Infrastructure/Data/: Factoría y opciones de conexión segura.


  5. Estándares Vigentes:
   * Código y comentarios estrictamente en Inglés.
   * Uso de CancellationToken en todos los métodos asíncronos.
   * Separación total entre modelos de dominio y entidades de persistencia.



## Objetivo

Para recopilar datos históricos, se integrará una funcionalidad capaz de consultar las ventas realizadas dentro de un rango de fechas específico.



## Requisitos Funcionales 

- Integrar una nueva opción en el menú principal de la consola (`Program.cs`): "Consultar ventas por fecha".
- Captura de datos: Solicitar al usuario explícitamente "Fecha de Inicio" y "Fecha de Fin".
- Orquestación: Empaquetar las fechas capturadas instanciando el objeto SaleFilter (asume que ya existe en el dominio).
- Consumo: La UI debe consumir la interfaz `IFetchSalesByFilterUseCase` pasando el `SaleFilter`.
- Visualización: Renderizar los resultados usando await foreach en una tabla formateada directamente en la consola mostrando: Folio, Fecha y Monto Total.



## Reglas de Negocio

- Es OBLIGATORIO el uso de `DateTime.TryParse` para validar el formato de las fechas ingresadas.
- Si el usuario ingresa una fecha inválida, el sistema debe notificar el error y volver al menú principal (no debe crashear).
- La fecha de inicio no puede ser mayor a la fecha de fin.



## Restricción Crítica de Arquitectura (Console Lifecycle)

- Como es una aplicación de consola en un bucle infinito (while loop), está ESTRICTAMENTE PROHIBIDO inyectar los casos de uso como Singleton.
- El servicio de aplicación (`IFetchSalesByFilterUseCase`) debe resolverse creando un `IServiceScope` manual (`provider.CreateScope()`) exclusivamente para el ciclo de ejecución de esta consulta, liberando el scope al terminar.



## Integración y Restricciones Técnicas

- Respetar naming conventions en inglés.
- No modificar SqlConnectionFactory ni la arquitectura actual.
- Prohibido materializar colecciones en memoria con `.ToList()` o arreglos.
- Prohibido usar Dapper, EF Core o Reflection.



## Entregables Esperados

- Código exacto a insertar o modificar ÚNICAMENTE en `Program.cs`.
- Código listo para compilar en un entorno compatible 100% con Native AOT.
- (NO generar implementaciones de casos de uso ni redefinir SaleFilter, asumir que ya existen).