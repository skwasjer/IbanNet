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
| Singleton | .NET 10.0          | .NET 10.0          | 10000 | 2.121 ms | 0.0141 ms | 0.0125 ms |  1.00 |    0.01 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET 8.0           | .NET 8.0           | 10000 | 2.899 ms | 0.0183 ms | 0.0143 ms |  1.37 |    0.01 |   85.9375 |  546.88 KB |        1.00 |
| Singleton | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 3.975 ms | 0.0325 ms | 0.0304 ms |  1.87 |    0.02 |   85.9375 |  548.44 KB |        1.00 |
| Transient | .NET 10.0          | .NET 10.0          | 10000 | 4.462 ms | 0.0837 ms | 0.0822 ms |  2.10 |    0.04 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET 8.0           | .NET 8.0           | 10000 | 5.419 ms | 0.0632 ms | 0.0560 ms |  2.56 |    0.03 |  968.7500 |  5937.5 KB |       10.86 |
| Transient | .NET Framework 4.8 | .NET Framework 4.8 | 10000 | 6.887 ms | 0.0388 ms | 0.0324 ms |  3.25 |    0.02 | 1054.6875 | 6503.44 KB |       11.89 |
