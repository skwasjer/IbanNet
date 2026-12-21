```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | args            | Mean          | Error       | StdDev      | Ratio | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |---------------- |--------------:|------------:|------------:|------:|--------:|-------:|-------:|----------:|------------:|
| Lookup | .NET 8.0           | .NET 8.0           | Swift, cold     | 10,859.744 ns | 213.5610 ns | 219.3114 ns |  0.78 |    0.02 | 2.3956 | 0.0916 |   15088 B |        0.59 |
| Lookup | .NET 10.0          | .NET 10.0          | Swift, cold     | 13,989.968 ns | 106.3351 ns |  99.4659 ns |  1.00 |    0.01 | 4.0436 | 0.2136 |   25392 B |        1.00 |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Swift, cold     | 14,021.546 ns |  58.2971 ns |  48.6808 ns |  1.00 |    0.01 | 2.4109 | 0.1068 |   15189 B |        0.60 |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 10.0          | .NET 10.0          | Swift, warm     |      6.705 ns |   0.1088 ns |   0.0908 ns |  1.00 |    0.02 |      - |      - |         - |          NA |
| Lookup | .NET 8.0           | .NET 8.0           | Swift, warm     |     13.081 ns |   0.0897 ns |   0.0839 ns |  1.95 |    0.03 |      - |      - |         - |          NA |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Swift, warm     |     47.839 ns |   0.2726 ns |   0.2417 ns |  7.14 |    0.10 |      - |      - |         - |          NA |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 8.0           | .NET 8.0           | Wikipedia, cold | 13,536.334 ns | 147.5642 ns | 138.0316 ns |  0.79 |    0.01 | 3.6011 | 0.1831 |   22592 B |        0.64 |
| Lookup | .NET 10.0          | .NET 10.0          | Wikipedia, cold | 17,121.748 ns | 193.0580 ns | 171.1409 ns |  1.00 |    0.01 | 5.5847 | 0.3357 |   35200 B |        1.00 |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia, cold | 17,689.163 ns |  72.0127 ns |  63.8374 ns |  1.03 |    0.01 | 3.6011 | 0.2136 |   22715 B |        0.65 |
|        |                    |                    |                 |               |             |             |       |         |        |        |           |             |
| Lookup | .NET 10.0          | .NET 10.0          | Wikipedia, warm |      6.588 ns |   0.0183 ns |   0.0143 ns |  1.00 |    0.00 |      - |      - |         - |          NA |
| Lookup | .NET 8.0           | .NET 8.0           | Wikipedia, warm |     12.601 ns |   0.1209 ns |   0.1072 ns |  1.91 |    0.02 |      - |      - |         - |          NA |
| Lookup | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia, warm |     46.338 ns |   0.3031 ns |   0.2531 ns |  7.03 |    0.04 |      - |      - |         - |          NA |
