# Cuestiones teóricas UT3 – NovaHarvest

## P1. De .cshtml a HTML

Cuando ejecuto `dotnet build`, Razor convierte los archivos `.cshtml` en código C# y después los compila.

He usado este comando:

```powershell
dotnet build -p:EmitCompilerGeneratedFiles=true
```

En el archivo generado `Status_cshtml.g.cs` he encontrado:

```csharp
WriteLiteral("<section>");
```

Escribe el HTML fijo.

```csharp
Write(Model.VisitCount);
```

Escribe el valor de una variable.

Los archivos `.cshtml` no aparecen en el contenedor porque ya están compilados dentro de `NovaHarvest.Web.dll`.

Antes de .NET 6 era habitual usar un archivo separado llamado `NovaHarvest.Web.Views.dll`.

## P2. Tecnologías

En Razor escribo el precio así:

```cshtml
@Model.SurplusPrice.ToString("C")
```

En PHP:

```php
<?= htmlspecialchars($surplusPrice) ?>
```

En ASP clásico:

```asp
<%= surplusPrice %>
```

En ERB:

```erb
<%= @surplus_price %>
```

Cada lenguaje tiene una forma distinta de mezclar código y HTML.

Antes usaba `MapGet` para crear las rutas desde `Program.cs`. Ahora uso Razor Pages, que me permite separar el contenido de la página y el código que lo prepara.

## P3. Etiquetas de código

Estos son algunos ejemplos:

**Expresión implícita:**

```cshtml
@Model.Surplus.Product
```

Muestra el nombre del producto.

**Expresión explícita:**

```cshtml
@(Model.SurplusPrice.ToString("C"))
```

Muestra el precio con formato de moneda.

**Bloque de código:**

```cshtml
@{
    ViewData["Title"] = "Excedente destacado";
}
```

Guarda el título de la página.

**Doble arroba:**

```cshtml
@@novaharvest
```

Muestra `@novaharvest` sin que Razor lo interprete como código.

**Comentario Razor:**

```cshtml
@* Este es un comentario *@
```

No aparece en la página ni en su código HTML.

El correo `info@novaharvest.es` se muestra normalmente porque forma parte de un texto. Para mostrar `@novaharvest` necesito escribir `@@novaharvest`.

## P4. Sintaxis

Si escribo `@Model.SurplusPrize`, no compila porque esa propiedad no existe. La correcta es `SurplusPrice`.

Si escribo:

```cshtml
@Model.Surplus.PricePerKg * 0.7m
```

compila, pero puede mostrar el cálculo mal porque `* 0.7m` se queda como texto.

Para calcularlo en una expresión tendría que escribir:

```cshtml
@(Model.Surplus.PricePerKg * 0.7m)
```

En mi proyecto hago los cálculos en el PageModel.

## P5. Efectos en el documento

Mi nota contiene:

```csharp
Note = "<b>Recoger antes de las 14:00</b>"
```

Razor muestra las etiquetas como texto, en vez de convertirlas en negrita. Así evita que se ejecute código HTML peligroso.

Si utilizara `Html.Raw` con texto malicioso, podría ejecutar código como:

```html
<script>window.location = "https://web-maliciosa.example";</script>
```

En el escenario A, los días no tienen la clase `urgent` y el botón está activo.

En el escenario C, el botón aparece deshabilitado:

```html
<button disabled="disabled">Reservar excedente</button>
```

En el escenario D, los días tienen la clase `urgent` porque queda un día para consumir el producto.

## P6. Directivas

| Elemento | Para qué sirve |
|---|---|
| `@page` | Hace que el archivo sea una página. |
| `@page "/ticket"` | Pone la ruta `/ticket`. |
| `@model` | Indica qué clase prepara la página. |
| `@using` | Permite usar otros espacios de nombres. |
| `@namespace` | Indica el espacio de nombres. |
| `@inject` | Permite usar servicios de la aplicación. |
| `_ViewStart.cshtml` | Elige el diseño común. |
| `Layout = null` | Evita usar el diseño común. |

Si quito `@namespace`, las páginas pueden dar errores porque dejan de tener el espacio de nombres esperado.

La ruta `/reservations/ticket` da error 404 porque he indicado expresamente que el justificante esté en `/ticket`.

## P7. Tipos y operaciones

En `SurplusModel` calculo estos valores:

| Valor | Tipo |
|---|---|
| `RemainingKg` | `int` |
| `FullBoxes` | `int` |
| `LooseKg` | `int` |
| `SurplusPrice` | `decimal` |
| `SurplusValue` | `decimal` |
| `DaysToConsume` | `int` |
| `StockStatus` | `string` |
| `ProducerNote` | `string` |
| `IsUrgent` | `bool` |
| `IsSoldOut` | `bool` |

Uso restas para calcular los kilos restantes, división y resto para las cajas, multiplicaciones para el valor total y comparaciones para saber el estado del producto.

La división entre dos números enteros elimina los decimales. Por eso, con 223 kg y cajas de 5 kg obtengo 44 cajas y 3 kg sueltos.

Si tuviera 223,5 kg, obtendría 44 cajas y 3,5 kg sueltos si trabajara con decimales.

Un valor `bool` se muestra como `True` o `False`. Un valor `null` no muestra texto.

## P8. Idioma y formato

En `Program.cs` uso:

```csharp
app.UseRequestLocalization("es-ES");
```

Con esto consigo que las fechas y los precios se muestren con el formato español.

Si quito esa línea, el formato puede cambiar según la configuración del sistema o del contenedor.

## P9. Dónde se guardan los datos

Si guardo el contador en una variable local de la página, vuelve a empezar en cada visita.

En cambio, utilizo `SiteStats` como servicio `Singleton`. Así comparto el contador entre las visitas y los navegadores mientras la aplicación sigue funcionando.

Al reiniciar el contenedor backend, el contador vuelve a empezar.

El layout no puede leer una variable local de otra página. Para mostrar el título utilizo `ViewData["Title"]`.

## P10. PageModel

En `SurplusModel` guardo los datos y hago los cálculos del excedente.

En `Surplus.cshtml` solo muestro los resultados.

Cada vez que abro `/surplus`, se crea un nuevo objeto `SurplusModel`. Por tanto, si abro la página tres veces, se crean tres objetos.

`SiteStats`, en cambio, es un servicio `Singleton`: se mantiene compartido durante la vida de la aplicación.