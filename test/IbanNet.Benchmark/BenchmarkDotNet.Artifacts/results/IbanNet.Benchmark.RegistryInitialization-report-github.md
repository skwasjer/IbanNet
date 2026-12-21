```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method     | Job                | Runtime            | args      | Mean     | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |------------------- |------------------- |---------- |---------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| Initialize | .NET 8.0           | .NET 8.0           | Swift     | 26.68 ns | 0.536 ns | 0.501 ns |  0.99 |    0.02 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET 10.0          | .NET 10.0          | Swift     | 26.83 ns | 0.358 ns | 0.299 ns |  1.00 |    0.02 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET Framework 4.8 | .NET Framework 4.8 | Swift     | 32.26 ns | 0.199 ns | 0.177 ns |  1.20 |    0.01 | 0.0268 |     168 B |        1.05 |
|            |                    |                    |           |          |          |          |       |         |        |           |             |
| Initialize | .NET 10.0          | .NET 10.0          | Wikipedia | 25.30 ns | 0.225 ns | 0.200 ns |  1.00 |    0.01 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET 8.0           | .NET 8.0           | Wikipedia | 26.06 ns | 0.156 ns | 0.130 ns |  1.03 |    0.01 | 0.0255 |     160 B |        1.00 |
| Initialize | .NET Framework 4.8 | .NET Framework 4.8 | Wikipedia | 32.14 ns | 0.172 ns | 0.143 ns |  1.27 |    0.01 | 0.0268 |     168 B |        1.05 |
