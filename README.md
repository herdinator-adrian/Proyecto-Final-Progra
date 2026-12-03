# Sistema de Gestión de Inventario en TXT

Sistema de gestión de inventario desarrollado en C# que permite administrar tablas de datos mediante una interfaz de consola, guardando los datos en archivos txt. Permite crear tablas personalizadas, almacenar información, modificar registros, gestionar existencias y realizar búsquedas.

## Tipos de datos

El sistema admite los siguientes tipos de datos:

| Tipo | Descripción | Ejemplo |
|---|---|---|
| `int` | Números enteros | `12` |
| `string` | Cadenas de texto | `Hola` |
| `decimal` | Números decimales | `4.5` |
| `bool` | Valores booleanos | `true` |
| `datetime` | Fecha y hora (`dd/MM/yyyy-HH:mm`) | `01/12/2026-08:38` |

Las columnas se definen indicando el tipo de dato y el nombre, separados por dos puntos (`:`).

Ejemplo:

```text
int:id,string:nombre,decimal:precio,bool:disponible
```

## Comandos

Los comandos se ejecutan desde la consola y permiten interactuar con las tablas.

| Comando | Descripción |
|---|---|
| `create` | Crea una nueva tabla con las columnas especificadas. |
| `override` | Reemplaza todos los datos de una tabla. |
| `add` | Añade una o varias filas. |
| `update` | Actualiza un valor específico de una fila y columna. |
| `delete` | Elimina filas mediante índices o condiciones. |
| `stock` | Añade, resta o establece las existencias de determinados registros. |
| `total_value` | Calcula el valor total de cada producto (`precio * stock`). |
| `purge` | Elimina las filas cuyo stock es igual a cero. |
| `search` | Busca registros mediante operadores de comparación. |
| `search_all` | Busca coincidencias exactas en todas las columnas. |
| `show` | Muestra los datos de una tabla. |
| `tables` | Muestra todas las tablas existentes. |
| `logs` | Consulta el historial de modificaciones. |
| `help` | Muestra información sobre los comandos disponibles. |

## Ejemplos de uso

### Crear una tabla

```text
create productos int:id,string:nombre,decimal:Precio,int:Stock
```

### Añadir registros

```text
add productos 1,Computadora,15000,10 2,Teclado,500,25
```

Las filas se separan mediante espacios y los valores de cada fila mediante comas.

### Mostrar una tabla

```text
show productos
```

También es posible limitar la cantidad de filas mostradas o excluir determinadas columnas.

### Actualizar un registro

```text
update productos 18000 0 Precio
```

Actualiza el precio del registro ubicado en la fila `0`.

### Modificar existencias

```text
stock productos 5 true 0
```

Añade 5 unidades al stock de la fila `0`.

```text
stock productos 10 false 0
```

Establece el stock de la fila `0` en 10 unidades.

### Buscar registros

```text
search productos > 1000 Precio
```

Busca productos cuyo precio sea mayor a 1000.

```text
search_all productos Computadora
```

Busca coincidencias exactas en todas las columnas.

### Eliminar registros

```text
delete productos 0,1
```

Elimina las filas indicadas mediante sus índices.

### Calcular el valor total del inventario

```text
total_value productos
```

Calcula el valor de cada producto multiplicando su precio por su stock.

### Consultar el historial

```text
logs 5
```

Muestra los últimos cinco cambios realizados.

## Ayuda

Para consultar todos los comandos disponibles:

```text
help
```

Para obtener información específica sobre un comando:

```text
help create
```

Esto muestra su descripción, argumentos necesarios y un ejemplo de uso.
