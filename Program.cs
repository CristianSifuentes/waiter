
// la IA es cuando tu mandas, no te compliques
// 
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
    
    // crea una tarea que espera de forma asincrona sin bloquear el hilo,
    // a que terminen todas las tareas que le pasas, si devuelven valores
    // Task<T> te entrega sus resultados en un arreglo.

    // ideal para crear varias operaciones independientes, ejecutar servicios
    // externos en paraelo y quieres que el tiempo total sea el de la mas lenta, no la suma de todas


    // espera a que las 3 acaben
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

// si son tareas paralelas, no requieren que una se ejecute despues de la otra 

/*
manuel@MacBook-Air-de-Manuel waiter % dotnet run                         
Mesa5 - tardó 3.00 s
Mesa3 - tardó 10.00 s
Mesa1 - tardó 10.00 s
Mesa2 - tardó 50.00 s
Mesa4 - tardó 70.00 s
Execution time: 70009 ms
*/