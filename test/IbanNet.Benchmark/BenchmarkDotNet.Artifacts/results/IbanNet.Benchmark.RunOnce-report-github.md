```

BenchmarkDotNet v0.15.7, Windows 10 (10.0.19045.7417/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.301
  [Host]             : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.28 (8.0.28, 8.0.2826.26413), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9332.0), X64 RyuJIT VectorSize=256


```
| Method   | Job                | Runtime            | Mean     | Error   | StdDev  | Ratio | Gen0   | Allocated | Alloc Ratio |
|--------- |------------------- |------------------- |---------:|--------:|--------:|------:|-------:|----------:|------------:|
| Validate | .NET 10.0          | .NET 10.0          | 139.9 ns | 0.97 ns | 0.75 ns |  1.00 | 0.0088 |      56 B |        1.00 |
| Validate | .NET 8.0           | .NET 8.0           | 157.5 ns | 0.64 ns | 0.54 ns |  1.13 | 0.0088 |      56 B |        1.00 |
| Validate | .NET Framework 4.8 | .NET Framework 4.8 | 251.1 ns | 1.03 ns | 0.97 ns |  1.79 | 0.0086 |      56 B |        1.00 |
