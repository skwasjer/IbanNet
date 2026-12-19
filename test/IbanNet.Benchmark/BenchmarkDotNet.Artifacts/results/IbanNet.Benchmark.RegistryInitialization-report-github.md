```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method     | Job                | Runtime            | args      | Mean     | Error    | StdDev   | Median   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |------------------- |------------------- |---------- |---------:|---------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| Initialize | .NET 10.0          | .NET 10.0          | Swift     | 24.42 ns | 0.516 ns | 1.331 ns | 24.16 ns |  1.00 |    0.08 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET 8.0           | .NET 8.0           | Swift     | 26.42 ns | 0.589 ns | 1.736 ns | 25.79 ns |  1.09 |    0.09 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET Framework 4.8 | .NET Framework 4.8 | Swift     | 31.76 ns | 0.660 ns | 0.810 ns | 31.78 ns |  1.30 |    0.08 | 0.0268 |     168 B |        1.05 |
|            |                    |                    |           |          |          |          |          |       |         |        |           |             |
| Initialize | .NET 10.0          | .NET 10.0          | Wikipedia | 23.98 ns | 0.500 ns | 0.863 ns | 23.93 ns |  1.00 |    0.05 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET 8.0           | .NET 8.0           | Wikipedia | 24.58 ns | 0.454 ns | 0.379 ns | 24.38 ns |  1.03 |    0.04 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia | 31.64 ns | 0.648 ns | 1.027 ns | 31.23 ns |  1.32 |    0.06 | 0.0268 |     168 B |        1.05 |
