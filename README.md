# MeseroAsyncDemo

Aplicación de consola en .NET 9 que ilustra la analogía del mesero y las 5 mesas usando programación asíncrona y concurrente moderna en C#:

- `sealed record` para estado inmutable (`EventoMesa`)
- `ValueTask<T>` para evitar asignaciones en el heap cuando el resultado está en caché
- `IAsyncEnumerable<T>` + `Task.WhenAny` para procesar eventos conforme se completan
- `CancellationToken` para cancelar operaciones con tiempo límite

## Cómo ejecutar

1. Asegúrate de tener instalado el SDK de .NET 9 (o superior).
2. Abre una terminal en esta carpeta y ejecuta:
   ```bash
   dotnet run
   ```
