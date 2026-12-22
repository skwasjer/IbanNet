```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | iban                 | normalization | Mean     | Error   | StdDev  | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |--------------------- |-------------- |---------:|--------:|--------:|------:|--------:|-------:|----------:|------------:|
| Parse  | .NET 10.0          | .NET 10.0          | ad919(...)aqxdw [25] | True          | 221.9 ns | 4.42 ns | 4.34 ns |  1.00 |    0.03 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | ad919(...)aqxdw [25] | True          | 351.6 ns | 3.36 ns | 3.15 ns |  1.58 |    0.03 | 0.0391 |     249 B |        1.56 |
|        |                    |                    |                      |               |          |         |         |       |         |        |           |             |
| Parse  | .NET 10.0          | .NET 10.0          | AD919(...)AQXDW [24] | False         | 212.8 ns | 3.95 ns | 3.51 ns |  1.00 |    0.02 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | AD919(...)AQXDW [24] | False         | 356.0 ns | 4.43 ns | 3.93 ns |  1.67 |    0.03 | 0.0253 |     160 B |        1.00 |
