// using System.Runtime.CompilerServices;

// using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

// Console.WriteLine("Mesero listo. Atendiendo 5 mesas de forma concurrente...\n");

// await foreach (var evento in EscucharMesasAsync(cantidadMesas: 5, cts.Token))
// {
//     Console.WriteLine($"[{evento.Hora:HH:mm:ss.fff}] Mesa {evento.MesaId}: {evento.Detalle}");
// }

// static async IAsyncEnumerable<EventoMesa> EscucharMesasAsync(
//     int cantidadMesas,
//     [EnumeratorCancellation] CancellationToken ct)
// {
//     var tareas = Enumerable.Range(1, cantidadMesas)
//         .Select(mesaId => SimularCicloMesaAsync(mesaId, ct).AsTask())
//         .ToList();

//     while (tareas.Count > 0)
//     {
//         var completada = await Task.WhenAny(tareas).ConfigureAwait(false);
//         tareas.Remove(completada);
//         yield return await completada.ConfigureAwait(false);
//     }
// }

// static ValueTask<EventoMesa> SimularCicloMesaAsync(int mesaId, CancellationToken ct)
// {
//     // Si la mesa 1 ya tiene su orden lista en "caché", resolvemos sin asignar Task en el heap.
//     if (mesaId == 1)
//     {
//         return ValueTask.FromResult(new EventoMesa(
//             MesaId: mesaId,
//             Detalle: "Orden entregada desde caché (sin espera).",
//             Hora: DateTime.Now));
//     }

//     return EsperarEventoMesaAsync(mesaId, ct);
// }

// static async ValueTask<EventoMesa> EsperarEventoMesaAsync(int mesaId, CancellationToken ct)
// {
//     var delayMs = mesaId * 350;
//     await Task.Delay(delayMs, ct).ConfigureAwait(false);

//     var accion = mesaId == 4
//         ? "Recogió orden nueva y volvió a llamar."
//         : "Plato listo y entregado.";

//     return new EventoMesa(mesaId, accion, DateTime.Now);
// }

// sealed record EventoMesa(int MesaId, string Detalle, DateTime Hora);


// una tarea asincorna es una tarea que neceitamos esperar un tiempo para que ocurra
// bd
// correo
// peticion con api externa -> respuesta



using System.Diagnostics;

static async Task Mesa1(Stopwatch sw)
{
    var inicio = sw.Elapsed;
    await Task.Delay(10000);
    Console.WriteLine($"Mesa1 - tardó {(sw.Elapsed - inicio).TotalSeconds:F2} s");
}

static async Task Mesa2(Stopwatch sw)
{
    var inicio = sw.Elapsed;
    await Task.Delay(50000);
    Console.WriteLine($"Mesa2 - tardó {(sw.Elapsed - inicio).TotalSeconds:F2} s");
}

static async Task Mesa3(Stopwatch sw)
{
    var inicio = sw.Elapsed;
    await Task.Delay(10000);
    Console.WriteLine($"Mesa3 - tardó {(sw.Elapsed - inicio).TotalSeconds:F2} s");
}

static async Task Mesa4(Stopwatch sw)
{
    var inicio = sw.Elapsed;
    await Task.Delay(70000);
    Console.WriteLine($"Mesa4 - tardó {(sw.Elapsed - inicio).TotalSeconds:F2} s");
}

static async Task Mesa5(Stopwatch sw)
{
    var inicio = sw.Elapsed;
    await Task.Delay(3000);
    Console.WriteLine($"Mesa5 - tardó {(sw.Elapsed - inicio).TotalSeconds:F2} s");
}

static async Task Waiter(Stopwatch sw)
{
    // Todas arrancan juntas; el tiempo total será el de la mesa más lenta (Mesa4: ~70 s).
    await Task.WhenAll(
        Mesa1(sw),
        Mesa2(sw),
        Mesa3(sw),
        Mesa4(sw),
        Mesa5(sw)
    );
}

var sw = Stopwatch.StartNew();

await Waiter(sw);

sw.Stop();
Console.WriteLine($"Execution time: {sw.ElapsedMilliseconds} ms");