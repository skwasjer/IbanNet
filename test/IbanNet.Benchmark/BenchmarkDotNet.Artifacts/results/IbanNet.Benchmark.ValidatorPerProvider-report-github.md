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
| Validate | .NET 10.0          | .NET 10.0          | Swift     | 119.2 ns | 0.92 ns | 0.86 ns |  1.00 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Swift     | 140.2 ns | 2.57 ns | 2.40 ns |  1.18 |    0.02 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Swift     | 245.0 ns | 0.98 ns | 0.87 ns |  2.05 |    0.02 | 0.0086 |      56 B |        1.00 |
|          |                    |                    |           |          |         |         |       |         |        |           |             |
| Validate | .NET 10.0          | .NET 10.0          | Wikipedia | 166.7 ns | 2.41 ns | 2.14 ns |  1.00 |    0.02 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Wikipedia | 179.2 ns | 0.96 ns | 0.89 ns |  1.07 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia | 298.7 ns | 1.67 ns | 1.56 ns |  1.79 |    0.02 | 0.0086 |      56 B |        1.00 |
