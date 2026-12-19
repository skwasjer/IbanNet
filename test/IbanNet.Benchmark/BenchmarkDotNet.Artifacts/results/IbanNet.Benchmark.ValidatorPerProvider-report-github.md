```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method   | Job                | Runtime            | args      | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------- |------------------- |------------------- |---------- |---------:|--------:|--------:|------:|--------:|-------:|----------:|------------:|
| Validate | .NET 10.0          | .NET 10.0          | Swift     | 122.2 ns | 2.43 ns | 2.89 ns |  1.00 |    0.03 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Swift     | 147.6 ns | 1.06 ns | 0.83 ns |  1.21 |    0.03 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Swift     | 251.2 ns | 1.85 ns | 1.74 ns |  2.06 |    0.05 | 0.0086 |      56 B |        1.00 |
|          |                    |                    |           |          |         |         |       |         |        |           |             |
| Validate | .NET 10.0          | .NET 10.0          | Wikipedia | 165.6 ns | 0.81 ns | 0.75 ns |  1.00 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Wikipedia | 191.1 ns | 0.54 ns | 0.48 ns |  1.15 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia | 305.3 ns | 3.92 ns | 3.48 ns |  1.84 |    0.02 | 0.0086 |      56 B |        1.00 |
