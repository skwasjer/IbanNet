```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3


```
| Method | Job                | Runtime            | args            | Mean          | Error       | StdDev      | Ratio | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |---------------- |--------------:|------------:|------------:|------:|--------:|-------:|-------:|----------:|------------:|
| Lookup | .NET 10.0          | .NET 10.0          | Swift, cold     | 13,381.868 ns | 261.3832 ns | 290.5268 ns |  1.00 |    0.03 | 4.0436 | 0.1984 |   25392 B |        1.00 |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Swift, cold     | 13,641.443 ns | 268.2582 ns | 319.3424 ns |  1.02 |    0.03 | 2.4109 | 0.1068 |   15189 B |        0.60 |
| Lookup | .NET 8.0           | .NET 8.0           | Swift, cold     | 16,392.261 ns | 322.0962 ns | 316.3415 ns |  1.23 |    0.03 | 4.0283 | 0.2136 |   25408 B |        1.00 |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 10.0          | .NET 10.0          | Swift, warm     |      6.524 ns |   0.0219 ns |   0.0182 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| Lookup | .NET 8.0           | .NET 8.0           | Swift, warm     |      8.550 ns |   0.1885 ns |   0.1763 ns |  1.31 |    0.03 |      - |      - |         - |          NA |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Swift, warm     |     46.712 ns |   0.0672 ns |   0.0561 ns |  7.16 |    0.02 |      - |      - |         - |          NA |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 10.0          | .NET 10.0          | Wikipedia, cold | 16,120.043 ns |  62.9695 ns |  52.5824 ns |  1.00 |    0.00 | 5.5847 | 0.3357 |   35200 B |        1.00 |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia, cold | 16,861.845 ns |  42.2591 ns |  39.5291 ns |  1.05 |    0.00 | 3.6011 | 0.2136 |   22715 B |        0.65 |
| Lookup | .NET 8.0           | .NET 8.0           | Wikipedia, cold | 20,144.451 ns |  51.9317 ns |  46.0361 ns |  1.25 |    0.00 | 5.5847 | 0.3357 |   35216 B |        1.00 |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 10.0          | .NET 10.0          | Wikipedia, warm |      6.579 ns |   0.1458 ns |   0.1364 ns |  1.00 |    0.03 |      - |      - |         - |          NA |
| Lookup | .NET 8.0           | .NET 8.0           | Wikipedia, warm |      8.509 ns |   0.1324 ns |   0.1238 ns |  1.29 |    0.03 |      - |      - |         - |          NA |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia, warm |     45.871 ns |   0.5220 ns |   0.4628 ns |  6.98 |    0.15 |      - |      - |         - |          NA |
