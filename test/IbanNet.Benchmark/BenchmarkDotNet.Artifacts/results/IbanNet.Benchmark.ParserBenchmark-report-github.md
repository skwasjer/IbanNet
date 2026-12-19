```

BenchmarkDotNet v0.15.7, Windows 10 (10.0.19045.6575/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.100
  [Host]             : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9310.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | iban                 | normalization | Mean     | Error   | StdDev  | Ratio | Gen0   | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |--------------------- |-------------- |---------:|--------:|--------:|------:|-------:|----------:|------------:|
| Parse  | .NET 10.0          | .NET 10.0          | ad948(...)apwdv [25] | True          | 212.9 ns | 0.65 ns | 0.57 ns |  1.00 | 0.0381 |     240 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | ad948(...)apwdv [25] | True          | 361.0 ns | 2.33 ns | 2.18 ns |  1.70 | 0.0391 |     249 B |        1.04 |
|        |                    |                    |                      |               |          |         |         |       |        |           |             |
| Parse  | .NET 10.0          | .NET 10.0          | AD948(...)APWDV [24] | False         | 207.5 ns | 0.42 ns | 0.37 ns |  1.00 | 0.0253 |     160 B |        1.00 |
| Parse  | .NET Framework 4.8 | .NET Framework 4.8 | AD948(...)APWDV [24] | False         | 345.0 ns | 3.15 ns | 2.95 ns |  1.66 | 0.0253 |     160 B |        1.00 |
