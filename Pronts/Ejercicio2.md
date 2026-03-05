# UTM Market - Sistema de Alertas de Inventario Crítico



## Rol

Actúa como un Principal Software Engineer especializado en Clean Architecture,
.NET 10, C# 14 y optimización para Native AOT. 
Debes respetar estrictamente principios SOLID, separación de capas
y diseño orientado al dominio.



## Contexto del Sistema

1. Perfil Tecnológico:
   * Runtime: .NET 10.0 (LTS).
   * Lenguaje: C# 14 (Uso de Primary Constructors, field keyword, Collection Expressions y Raw String Literals).
   * Arquitectura: Clean Architecture estricta con 4 capas definidas: Core, Application, Infrastructure, Presentation.
   * Restricción Crítica: Optimizado para Native AOT. Se prohíbe el uso de reflexión, dynamic o generación de código en tiempo de ejecución (No Dapper, No EF
     Core). Todo el mapeo de datos es manual vía SqlDataReader.


  2. Estado de los Módulos:
   * Core (Domain):
       * Entidades: Product, Customer, Sale, SaleDetail. Implementan validaciones de negocio en setters usando la palabra clave field.
       * Repositorios: Interfaces definidas para IProductRepository, ICustomerRepository, ISaleRepository.
       * Casos de Uso: 13 contratos de interfaz independientes (SRP/ISP) que cubren CRUD de productos, registro de clientes y gestión transaccional de ventas.
   * Application (Logic):
       * Implementaciones concretas (UseCaseImpl) que utilizan Primary Constructors para la inyección de dependencias.
       * Lógica de negocio desacoplada de la infraestructura.
       * Mapeadores estáticos (ProductMapper, SaleMapper) para transformación Dominio <-> Persistencia.
   * Infrastructure (Data):
       * Persistencia: Repositorios con lógica ADO.NET pura y mapeo manual para garantizar compatibilidad AOT.
       * Factoría: SqlConnectionFactory con soporte para IOptions y carga de secretos de usuario.
       * DI: Módulos de extensión AddInfrastructure y AddApplication para el registro de servicios Scoped.
   * Presentation (UI):
       * Program.cs con un menú interactivo infinito, manejo manual de IServiceScope y configuración de entorno Development mediante launchSettings.json.


  3. Estructura de Archivos:
   * src/Core/Entities/: Modelos de dominio puros.
   * src/Core/Repositories/: Interfaces de persistencia.
   * src/Core/UseCases/: Interfaces de lógica de aplicación (SRP).
   * src/Application/: Implementaciones de casos de uso y lógica de orquestación.
   * src/Infrastructure/Data/: Factorías y opciones de conexión.
   * src/Infrastructure/Repositories/: Implementaciones ADO.NET (Manual Mapping).
   * src/Infrastructure/Mappers/: Transformadores de datos estáticos.


  4. Estándares de Codificación:
   * Nomenclatura y comentarios estrictamente en Inglés.
   * Uso mandatorio de CancellationToken en todos los métodos asíncronos.
   * Inyección de dependencias siempre a través de abstracciones.
   * Manejo de estados de venta mediante Enums (SaleStatus).


## Objetivo

Para evitar perdidas en ventas, se inplementara una funcion al sistema en el cual este debe de ser capas de  identificar productos que estén cerca de agotarse.




## Requisitos Funcionales

- Crear el contrato ILowStockAlertUseCase en "src/Core/UseCases/"
  con un método:
  IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken);
 - Implementar el caso de uso LowStockAlertUseCaseImpl.cs en "src/Application/"
- Debe de identificar productos cuyo stock sea menor o igual al umbral especificado.
 - NO debe de materializar la coleccion en  memoria 




## Reglas de Negocio

- El threshold no debe ser negativo.
- Si el threshold es negativo, lanzar ArgumentOutOfRangeException
- El filtrado debe de realizarse en la base de datos 
- NO se usara ToList() antes de filtrar 
- el flujo debe de ser completamente asincronico 
- El Use Case solo debe depender de IProductRepository.
- No debe contener lógica de acceso a datos.




## Persistencia

- Si no existe un método adecuado en IProductRepository, se debe agregar:
 - IAsyncEnumerable<Product> GetLowStockAsync(int threshold, CancellationToken cancellationToken);
- El filtrado debe de ejecutarse en SQL
- Se utilizara yield return para mantener streaming 
- NO se permitira cargar todos los productos en memoria 
- La implementación debe garantizar que SqlConnection y SqlDataReader
  permanezcan abiertos durante la enumeración del IAsyncEnumerable.



## Integración

La solución debe:

- Integrarse al sistema actual de inyección de dependencias.
- Respetar naming conventions existentes.
- Usar Primary Constructors para dependencias.
- No modificar SqlConnectionFactory.
- No alterar la arquitectura actual.



## Restricciones Técnicas

Prohibido:

- Usar Dapper.
- Usar Entity Framework.
- Usar reflection.
- Usar dynamic.
- Introducir nuevas dependencias externas.
- Reescribir patrones existentes.
- Romper la estructura actual del sistema.



## Entregables Esperados

- Estructura de carpetas resultante.
- Archivos separados con file-scoped namespaces.
- Código listo para compilar.
- Sin explicaciones teóricas innecesarias.
- Compatible 100% con Native AOT.