Te lo mejoré manteniendo **tu idea**, pero corrigiendo:

* ortografía
* estructura profesional
* reglas de negocio claras
* requisitos más específicos (para que la IA genere mejor código)
* coherencia con **Clean Architecture + Native AOT**

Además está **listo para pegar en `.md`**.

---

# UTM Market — Sales Registration Extension

## Rol

Actúa como un **Principal Software Engineer** especializado en **Clean Architecture**,
**.NET 10**, **C# 14** y optimización para **Native AOT**.

Debes respetar estrictamente:

* Principios **SOLID**
* **Separación de capas**
* **Diseño orientado al dominio**
* **Bajo acoplamiento y alta cohesión**

La solución debe integrarse al sistema existente **sin romper la arquitectura actual**.

---

# Contexto del Sistema

## 1. Perfil Tecnológico y Restricciones

* **Runtime:** .NET 10.0 (LTS)
* **Lenguaje:** C# 14

Uso intensivo de:

* Primary Constructors
* `field` keyword
* Collection Expressions
* Raw String Literals

### Restricción Crítica — Native AOT

El sistema está optimizado para **Native AOT**, por lo tanto está **estrictamente prohibido**:

* Reflection
* `dynamic`
* Generación de código en tiempo de ejecución
* ORMs pesados

### Acceso a Datos

El sistema utiliza:

* **ADO.NET puro**
* **SqlConnection**
* **SqlCommand**
* **SqlDataReader**
* **Mapeo manual**

Para consultas de alto volumen se utiliza:

```
IAsyncEnumerable<T>
```

con:

```
[EnumeratorCancellation]
```

para permitir **streaming de datos sin materializar colecciones en memoria**
(evitar `ToList()`).

---

# Arquitectura del Sistema

El sistema sigue **Clean Architecture estricta**.

## Core (Domain)

Contiene:

* Entidades de dominio puras
* Validaciones de negocio en setters usando `field`
* Interfaces de repositorios
* Contratos de casos de uso

Entidades existentes:

* `Product`
* `Customer`
* `Sale`
* `SaleDetail`

Repositorios existentes:

* `IProductRepository`
* `ICustomerRepository`
* `ISaleRepository`

---

## Application (Business Logic)

Contiene:

* Implementaciones de casos de uso (`UseCaseImpl`)
* Lógica de negocio
* Orquestación de operaciones

Características:

* Inyección de dependencias mediante **Primary Constructors**
* Dependencia **solo de interfaces**
* Sin lógica de infraestructura

---

## Infrastructure (Data)

Contiene:

* Implementaciones de repositorios
* SQL manual
* Mapeo con `SqlDataReader`
* `SqlConnectionFactory` para crear conexiones

La factoría utiliza:

```
IOptions
```

y **user secrets** para la configuración de la base de datos.

---

## Presentation (Console UI)

Aplicación de consola que contiene:

* Menú interactivo
* Manejo manual de `IServiceScope`
* Renderizado de información en consola
* Manejo de errores centralizado

---

# Estado Actual del Sistema

## Productos

* CRUD completo
* Actualización de stock
* Sistema de alertas de inventario crítico

## Clientes

* Registro de clientes
* Validación de email
* Búsqueda por email

## Ventas

* Entidad `Sale`
* Entidad `SaleDetail`
* Soporte para historial de ventas
* Captura de precios históricos

---

# Objetivo

Extender el sistema agregando una **nueva opción en el menú principal** que permita:

```
Registrar una nueva venta
```

La operación debe permitir capturar productos, cantidades y generar un **ticket de venta**.

---

# Requisitos Funcionales

## Nueva opción de menú

Agregar una nueva opción en `Program.cs`:

```
Create new sale
```

---

## Captura de datos

El sistema debe solicitar al usuario:

* Fecha de la venta
* Productos a vender
* Cantidad por producto

El sistema debe permitir agregar **múltiples productos a la venta**.

---

## Cálculo de venta

El sistema debe:

* Obtener el precio actual del producto
* Calcular el subtotal por producto
* Calcular el total de la venta

---

## Registro de venta

El sistema debe:

1. Crear el **Sale (header)**
2. Crear los **SaleDetails**
3. Guardar toda la operación **de forma transaccional**

---

## Actualización de inventario

Después de registrar la venta, el sistema debe:

* Descontar la cantidad vendida del **stock del producto**

---

## Visualización

Al finalizar la operación el sistema debe mostrar un **ticket de compra** en consola.

Ejemplo:

```
------ SALE TICKET ------

Date: 2026-03-05

Product            Qty     Price     Subtotal
---------------------------------------------
Keyboard            1       500       500
Mouse               2       200       400

---------------------------------------------
TOTAL:                      900

----------------------------
```

---

# Reglas de Negocio

* No permitir ventas sin productos
* No permitir cantidades menores o iguales a **0**
* No permitir vender más productos que el **stock disponible**
* El total de la venta debe calcularse automáticamente
* La venta debe registrarse **dentro de una transacción**
* Si ocurre un error, la operación debe **revertirse completamente**

---

# Persistencia

La implementación debe:

* Utilizar los repositorios existentes
* Mantener el patrón utilizado en `SaleRepositoryImpl`

Requisitos:

* SQL manual
* Mapeo manual con `SqlDataReader`
* Operación transaccional

Debe garantizar:

* Atomicidad de la operación **Sale + SaleDetails**
* Consistencia del inventario

---

# Integración

La solución debe:

* Integrarse con el sistema actual de **Dependency Injection**
* Respetar las convenciones de nombres existentes
* Usar **Primary Constructors** para dependencias
* Registrar servicios en:

```
AddApplication
AddInfrastructure
```

No se debe modificar:

* `SqlConnectionFactory`
* Arquitectura actual

---

# Restricciones Técnicas

Prohibido:

* Dapper
* Entity Framework
* Reflection
* `dynamic`
* Dependencias externas
* Cambiar la arquitectura existente

---

# Entregables Esperados

La solución debe entregar:

* Estructura final de carpetas
* Archivos separados
* `file-scoped namespaces`
* Código **listo para compilar**
* Compatibilidad total con **Native AOT**
* Sin explicaciones teóricas innecesarias

---
