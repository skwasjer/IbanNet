```

BenchmarkDotNet v0.15.7, Windows 10 (10.0.19045.7417/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.301
  [Host]             : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.28 (8.0.28, 8.0.2826.26413), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9332.0), X64 RyuJIT VectorSize=256


```
| Method    | Job                | Runtime            | Count | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0      | Allocated  | Alloc Ratio |
|---------- |------------------- |------------------- |------ |---------:|----------:|----------:|------:|--------:|----------:|-----------:|------------:|
| Singleton | .NET 10.0          | .NET 10.0          | 10000 | 2.047 ms | 0.0193 ms | 0.0151 ms |  1.00 |    0.01 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET 8.0           | .NET 8.0           | 10000 | 2.332 ms | 0.0461 ms | 0.0494 ms |  1.14 |    0.02 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 3.686 ms | 0.0203 ms | 0.0169 ms |  1.80 |    0.01 |   85.9375 |  548.47 KB |        1.00 |
| Transient | .NET 10.0          | .NET 10.0          | 10000 | 4.140 ms | 0.0610 ms | 0.0793 ms |  2.02 |    0.04 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET 8.0           | .NET 8.0           | 10000 | 4.754 ms | 0.0204 ms | 0.0181 ms |  2.32 |    0.02 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 6.768 ms | 0.0573 ms | 0.0508 ms |  3.31 |    0.03 | 1054.6875 | 6503.44 KB |       11.89 |
