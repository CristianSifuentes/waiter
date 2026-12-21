
// la IA es cuando tu mandas, no te compliques
// 
// una tarea asincorna es una tarea que neceitamos esperar un tiempo para que ocurra
// bd
// correo
// peticion con api externa -> respuesta
using System.Diagnostics;

int [] tiemposMs 
= [1000,5000,1000,7000,300];
int  sumaTeoricaMs = tiemposMs.Sum();


// I/O-Bound: Concurrencia (Task.WhenAll + Task.Delay)
Console.WriteLine("=== 1. Concurrencia I/O-bound:");
long memAntesIo = 
 GC.GetAllocatedBytesForCurrentThread();
 var swIo =
   Stopwatch.StartNew();

Console.WriteLine("memAntesIo: ", memAntesIo);

await Task.WhenAll(
    tiemposMs.Select((ms, Index) => AtenderMesaAsync(Index + 1, ms, swIo))
);


// Garbage Collector / Recolector de basura
// sistema automatico de .NET que libera la memoria del 
// monton administrado (managed heap)
// ocupada por objetos que ya no se usan.

// Gestion Automartica de memoria

// los objetos se asignan en el heap con new 
// Sin referencias restantes -> objeto inalcanzable
// El GB libera periodicamente objetos inalcanzables
// No se requieren llamadas mensuales a free() o delete

// En C#, Dispose() es el método de la interfaz 
// IDisposable que sirve para liberar recursos 
// no administrados (como archivos, conexiones a 
// bases de datos, sockets o handles del sistema 
// operativo) de forma explícita y en cuanto terminas de usarlos


swIo.Stop();
long mesDespuesIo 
= GC.GetAllocatedBytesForCurrentThread();
double speedupIo 
= (double)sumaTeoricaMs / swIo.ElapsedMilliseconds;

Console.WriteLine($"Tiempo secuencial teorico: {sumaTeoricaMs} ms");
Console.WriteLine($"Tiempo real con WhenAll: {swIo.ElapsedMilliseconds} ms (Speedup: {speedupIo:F2}x)");
Console.WriteLine($"Memoria asignada (hilo actual): {mesDespuesIo - memAntesIo:N0} bytes\n");


// 2. CPU-BOUND: Secuencial vs Paralelismo real (Task.Run en varios nucleos)
const int cargaCpu = 40_000_000;

Console.WriteLine("2-> CPU-Bound: secuencial (1 hilo)");
var swCpuSeq = Stopwatch.StartNew();
for(int i = 1; i <= 5; i++)
{
    PrepararPlatoCPU(1, 1, new Stopwatch());
}

static async Task AtenderMesaAsync(int mesaId, int delayMs, Stopwatch sw)
{
    Console.WriteLine("mesaId {0} delayMs {1} ", mesaId, delayMs);
} 


static void PrepararPlatoCPU(int mesaId, int iteraciones, Stopwatch sw)
{
    Console.WriteLine("mesaId{0}, iteraciones{1}", mesaId, iteraciones);
    
}