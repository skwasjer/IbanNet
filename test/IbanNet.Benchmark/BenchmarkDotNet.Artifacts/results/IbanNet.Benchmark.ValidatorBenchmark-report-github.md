```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method    | Job                | Runtime            | Count | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0      | Allocated  | Alloc Ratio |
|---------- |------------------- |------------------- |------ |---------:|----------:|----------:|------:|--------:|----------:|-----------:|------------:|
| Singleton | .NET 10.0          | .NET 10.0          | 10000 | 2.235 ms | 0.0435 ms | 0.0407 ms |  1.00 |    0.02 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET 8.0           | .NET 8.0           | 10000 | 2.484 ms | 0.0381 ms | 0.0356 ms |  1.11 |    0.02 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 3.879 ms | 0.0093 ms | 0.0083 ms |  1.74 |    0.03 |   85.9375 |  548.47 KB |        1.00 |
| Transient | .NET 10.0          | .NET 10.0          | 10000 | 4.369 ms | 0.0864 ms | 0.1345 ms |  1.96 |    0.07 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET 8.0           | .NET 8.0           | 10000 | 4.811 ms | 0.0947 ms | 0.0930 ms |  2.15 |    0.06 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 6.677 ms | 0.1092 ms | 0.0968 ms |  2.99 |    0.07 | 1054.6875 | 6503.44 KB |       11.89 |
