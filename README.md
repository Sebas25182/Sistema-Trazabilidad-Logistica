# Trazabilidad de Envíos Logísticos

Sistema en C# con Windows Forms para registrar y consultar la ruta de un envío:
cada evento (recepción, tránsito, aduana, entrega) se guarda en una lista
enlazada ordenada por fecha y se muestra como una línea de tiempo.

## Equipo

- Joselyn Paola
- Sebastián Chautla
- Fernando Hernández

Grupo 501 — Estructuras de Datos.

## Cómo compilar y correr

1. Clonar el repositorio.
2. Abrir `SistemaTrazabilidadLogistica.csproj` en Visual Studio 2022.
3. Si es la primera vez: menú **Compilar → Restaurar paquetes NuGet**.
4. Compilar en **Release** y ejecutar con **F5**.

Requisitos: .NET 9 SDK y Windows (WinForms).

## Estructura

- `Dominio/` — EventoTraza (clase base abstracta con validación), los 4 tipos de
  evento (Recepcion, Transito, Aduana, Entrega) y las interfaces
  `ITrazabilidadRepositorio` e `IServicioRastreo`.
- `Estructuras/` — `Nodo<T>` y `ListaOrdenada<T>`, lista enlazada propia
  (sin colecciones nativas en la lógica principal).
- `Adaptadores/` — `ListaNativaAdaptador`, la misma interfaz implementada con
  `List<T>` para comparar el rendimiento.
- `Servicios/` — `ServicioRastreo`, la lógica de registrar, anular y consultar.
- `Benchmark/` — comparación de ambas implementaciones (n = 100, 1 000,
  10 000 y 100 000; 30 repeticiones; warm-up; promedio y mediana) y validación
  de equivalencia.
- `UI/` — ventana principal `frmTrazabilidad` (TableLayoutPanel responsiva,
  encabezado, línea de tiempo, StatusStrip y ErrorProvider).

## Resultados del benchmark

> Pendiente: correr el benchmark desde la ventana (botón **Ejecutar
> benchmark**) en Release y pegar aquí la salida.

## Entrega

Proyecto 10 — Estructuras de Datos. Fecha límite: 30 de noviembre de 2026.
