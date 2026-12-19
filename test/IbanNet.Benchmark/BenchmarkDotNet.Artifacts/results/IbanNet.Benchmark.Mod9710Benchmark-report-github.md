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
| Test   | .NET 10.0          | .NET 10.0          | 0123456789012345 | 18.38 ns | 0.114 ns | 0.107 ns |  1.00 |    0.01 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 0123456789012345 | 19.89 ns | 0.355 ns | 0.297 ns |  1.08 |    0.02 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 0123456789012345 | 26.73 ns | 0.115 ns | 0.096 ns |  1.45 |    0.01 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | 01234567ABCDEFGH | 23.01 ns | 0.200 ns | 0.177 ns |  1.00 |    0.01 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | 01234567ABCDEFGH | 32.09 ns | 0.264 ns | 0.247 ns |  1.39 |    0.01 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | 01234567ABCDEFGH | 35.74 ns | 0.452 ns | 0.423 ns |  1.55 |    0.02 |         - |          NA |
|        |                    |                    |                  |          |          |          |       |         |           |             |
| Test   | .NET 10.0          | .NET 10.0          | ABCDEFGHIJKLMNOP | 23.05 ns | 0.189 ns | 0.147 ns |  1.00 |    0.01 |         - |          NA |
| Test   | .NET 8.0           | .NET 8.0           | ABCDEFGHIJKLMNOP | 24.60 ns | 0.266 ns | 0.249 ns |  1.07 |    0.01 |         - |          NA |
| Test   | .NET Framework 4.8 | .NET Framework 4.8 | ABCDEFGHIJKLMNOP | 40.94 ns | 0.270 ns | 0.239 ns |  1.78 |    0.01 |         - |          NA |
