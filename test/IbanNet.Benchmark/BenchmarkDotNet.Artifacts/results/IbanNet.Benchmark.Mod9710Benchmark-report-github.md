```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]             : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10.0          : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 8.0           : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  .NET Framework 4.8 : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256


```
| Method | Job                | Runtime            | buffer           | Mean     | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|------- |------------------- |------------------- |----------------- |---------:|---------:|---------:|------:|--------:|----------:|------------:|
| Test   | .NET 10.0          | .NET 10.0          | 0123456789012345 | 18.49 ns | 0.312 ns | 0.260 ns |  1.00 |    0.02 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 0123456789012345 | 20.61 ns | 0.388 ns | 0.363 ns |  1.11 |    0.02 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 0123456789012345 | 27.61 ns | 0.409 ns | 0.342 ns |  1.49 |    0.03 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | 01234567ABCDEFGH | 24.05 ns | 0.463 ns | 0.411 ns |  1.00 |    0.02 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 01234567ABCDEFGH | 32.88 ns | 0.192 ns | 0.150 ns |  1.37 |    0.02 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 01234567ABCDEFGH | 36.59 ns | 0.264 ns | 0.234 ns |  1.52 |    0.03 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | ABCDEFGHIJKLMNOP | 24.01 ns | 0.303 ns | 0.269 ns |  1.00 |    0.02 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | ABCDEFGHIJKLMNOP | 26.34 ns | 0.511 ns | 0.453 ns |  1.10 |    0.02 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | ABCDEFGHIJKLMNOP | 41.77 ns | 0.412 ns | 0.385 ns |  1.74 |    0.02 |         - |          NA |
