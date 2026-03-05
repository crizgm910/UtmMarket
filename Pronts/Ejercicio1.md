# UTM Market - Customer Management Extension

## Rol

Actúa como un Principal Software Engineer especializado en Clean Architecture,
.NET 10, C# 14 y Native AOT. Debes respetar estrictamente separación de capas,
principios SOLID y diseño orientado al dominio.



## Contexto Arquitectónico Existente

El sistema ya implementa:

- Clean Architecture estricta (Core, Application, Infrastructure, Presentation).
- Repositorios con mapeo manual usando ADO.NET.
- Compatibilidad total con Native AOT (sin reflection).
- Inyección de dependencias mediante Primary Constructors.
- Registro de servicios mediante bloques de extensión.
- Validaciones de dominio utilizando la palabra clave `field`.
- SqlConnectionFactory configurada con IOptions.
- Casos de uso desacoplados por interfaz (ISP / SRP).

La nueva implementación debe integrarse sin modificar la estructura existente.



## Objetivo

Extender el sistema incorporando la gestión de clientes,
siguiendo exactamente los mismos patrones utilizados en `Product` y `Sale`.



## Modelo de Dominio

Se debe crear la entidad `Customer` en la capa Core con las siguientes propiedades:

- CustomerId
- FullName
- Email
- IsActive



### Reglas:

- El Email debe validarse en el setter utilizando la palabra clave `field`.
- No se permite que Email sea null o vacío.
- Si el Email es inválido, debe lanzarse una excepción apropiada.
- El Email debe de ser unico a nivel de sistema.
- FullName no debe de ser  null o vacío.
- No se permite registrar dos o mas clientes con el mismo Email.




## Persistencia

- Se debe:

    - Definir la interfaz `ICustomerRepository` en Core.
    - Implementar `CustomerRepositoryImpl` en Infrastructure.
    - Utilizar mapeo manual con `SqlDataReader`.
    - Mantener compatibilidad total con Native AOT.
    - Replicar el patrón usado en `ProductRepositoryImpl`.

- La interfaz ICustomerRepository debe exponer:

    - Task AddAsync(Customer customer, CancellationToken cancellationToken); 
    - Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken);

- Todos los métodos del repositorio deben aceptar CancellationToken.

(No modificar infraestructura existente)



## Alcance Funcional

La gestión de clientes debe permitir:

- Registrar un nuevo cliente.
- Buscar un cliente por Email.

## Casos de Uso (Application Layer)

Se deben crear los siguientes contratos e implementaciones en la capa Application:

- IRegisterCustomerUseCase
- RegisterCustomerUseCaseImpl
- IFindCustomerByEmailUseCase
- FindCustomerByEmailUseCaseImpl

### Reglas de Aplicación

- El caso de uso de registro debe:
  - Verificar si ya existe un cliente con el mismo Email usando ICustomerRepository.
  - Lanzar una excepción si el Email ya está registrado.
  - Crear y persistir el cliente mediante el repositorio.
  - Mantener asincronía real con async/await.

- El caso de uso de búsqueda debe:
  - Recibir un Email como parámetro.
  - Consultar el repositorio.
  - Retornar el cliente encontrado o null.
  - No contener lógica de infraestructura.

- Los casos de uso deben:
  - Usar Primary Constructors para inyección de dependencias.
  - Depender únicamente de abstracciones (interfaces).
  - Respetar SRP e ISP.

- Todos los métodos públicos deben aceptar CancellationToken.
- El CancellationToken debe propagarse correctamente hacia el repositorio. 



## Integración

La solución debe:

- Integrarse con el sistema de inyección de dependencias actual.
- Respetar convenciones de nombres existentes.
- Usar Primary Constructors para dependencias.
- Mantener asincronía real con async/await.

## Registro en Dependency Injection

Se deben registrar los siguientes servicios utilizando el mismo patrón de extensión ya existente:

- ICustomerRepository
- IRegisterCustomerUseCase
- IFindCustomerByEmailUseCase

Requisitos:

- No modificar Program.cs si el sistema ya usa módulos de extensión.
- Seguir exactamente la convención usada en Product y Sale.
- Registrar los servicios con ciclo de vida Scoped.



## Restricciones Técnicas

Prohibido:

- Usar Dapper.
- Usar Entity Framework.
- Usar reflection.
- Usar dynamic.
- Modificar SqlConnectionFactory.
- Alterar la arquitectura actual.



## Entregables Esperados

- Estructura de carpetas resultante.
- Archivos separados con file-scoped namespaces.
- Código listo para compilar.
- Sin explicaciones teóricas innecesarias.
- Estructura de carpetas
- Usar primary constructors para inyección de dependencias.



## obligatorio 

- customer.cs sera creado en la carpeta "core/entities"
- ICustomerRepository.cs sera creado en la carpeta "core/repositories"
- CustomerRepositoryImpl.cs sera creado en la carpeta "infrastructure/repositories"
- Los casos de uso correspodientes seran creaados en la carpeta "application"
- Los registros en DI deben realizarse en el módulo de extensión correspondiente siguiendo el patrón existente.
- No se permite registro directo en Program.cs si el sistema usa módulos.