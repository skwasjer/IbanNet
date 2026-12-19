```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | buffer           | Mean     | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |----------------- |---------:|---------:|---------:|------:|--------:|----------:|------------:|
| Test   | .NET 10.0          | .NET 10.0          | 0123456789012345 | 17.81 ns | 0.096 ns | 0.085 ns |  1.00 |    0.01 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 0123456789012345 | 19.76 ns | 0.407 ns | 0.597 ns |  1.11 |    0.03 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 0123456789012345 | 26.82 ns | 0.426 ns | 0.399 ns |  1.51 |    0.02 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | 01234567ABCDEFGH | 21.31 ns | 0.033 ns | 0.027 ns |  1.00 |    0.00 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 01234567ABCDEFGH | 31.56 ns | 0.150 ns | 0.133 ns |  1.48 |    0.01 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 01234567ABCDEFGH | 35.35 ns | 0.119 ns | 0.111 ns |  1.66 |    0.01 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | ABCDEFGHIJKLMNOP | 22.77 ns | 0.027 ns | 0.024 ns |  1.00 |    0.00 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | ABCDEFGHIJKLMNOP | 24.54 ns | 0.298 ns | 0.249 ns |  1.08 |    0.01 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | ABCDEFGHIJKLMNOP | 41.08 ns | 0.474 ns | 0.444 ns |  1.80 |    0.02 |         - |          NA |
