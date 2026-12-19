```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | iban                 | normalization | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |--------------------- |-------------- |---------:|--------:|--------:|------:|--------:|-------:|----------:|------------:|
| Parse  | .NET 10.0          | .NET 10.0          | ad919(...)aqxdw [25] | True          | 218.7 ns | 4.39 ns | 5.71 ns |  1.00 |    0.04 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET 8.0           | .NET 8.0           | ad919(...)aqxdw [25] | True          | 267.8 ns | 4.46 ns | 4.17 ns |  1.23 |    0.04 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | ad919(...)aqxdw [25] | True          | 358.2 ns | 5.59 ns | 5.23 ns |  1.64 |    0.05 | 0.0391 |     249 B |        1.56 |
|        |                    |                    |                      |               |          |         |         |       |         |        |           |             |
| Parse  | .NET 10.0          | .NET 10.0          | AD919(...)AQXDW [24] | False         | 219.1 ns | 3.17 ns | 2.96 ns |  1.00 |    0.02 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET 8.0           | .NET 8.0           | AD919(...)AQXDW [24] | False         | 263.8 ns | 4.19 ns | 3.71 ns |  1.20 |    0.02 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | AD919(...)AQXDW [24] | False         | 346.4 ns | 4.84 ns | 3.78 ns |  1.58 |    0.03 | 0.0253 |     160 B |        1.00 |
