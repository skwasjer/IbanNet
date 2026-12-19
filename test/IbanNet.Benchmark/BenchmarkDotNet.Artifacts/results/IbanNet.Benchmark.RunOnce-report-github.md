```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method   | Job                | Runtime            | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------- |------------------- |------------------- |---------:|--------:|--------:|------:|--------:|-------:|----------:|------------:|
| Validate | .NET 10.0          | .NET 10.0          | 148.6 ns | 1.68 ns | 1.57 ns |  1.00 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | 171.9 ns | 1.32 ns | 1.17 ns |  1.16 |    0.01 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | 279.5 ns | 4.63 ns | 4.33 ns |  1.88 |    0.03 | 0.0086 |      56 B |        1.00 |
