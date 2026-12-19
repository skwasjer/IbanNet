```

BenchmarkDotNet v0.15.7, Windows 10 (10.0.19045.7417/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.301
  [Host]             : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.28 (8.0.28, 8.0.2826.26413), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9332.0), X64 RyuJIT VectorSize=256


```
| Method   | Job                | Runtime            | args      | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------- |------------------- |------------------- |---------- |---------:|--------:|--------:|------:|--------:|-------:|----------:|------------:|
| Validate | .NET 10.0          | .NET 10.0          | Swift     | 116.4 ns | 0.41 ns | 0.32 ns |  1.00 |    0.00 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Swift     | 134.9 ns | 0.43 ns | 0.40 ns |  1.16 |    0.00 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Swift     | 248.8 ns | 3.62 ns | 3.21 ns |  2.14 |    0.03 | 0.0086 |      56 B |        1.00 |
|          |                    |                    |           |          |         |         |       |         |        |           |             |
| Validate | .NET 10.0          | .NET 10.0          | Wikipedia | 153.4 ns | 0.42 ns | 0.35 ns |  1.00 |    0.00 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | Wikipedia | 174.1 ns | 0.62 ns | 0.51 ns |  1.13 |    0.00 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia | 332.9 ns | 2.62 ns | 2.32 ns |  2.17 |    0.02 | 0.0086 |      56 B |        1.00 |
