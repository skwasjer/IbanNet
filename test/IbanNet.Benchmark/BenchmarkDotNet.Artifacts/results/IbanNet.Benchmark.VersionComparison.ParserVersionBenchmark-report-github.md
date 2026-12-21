```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]         : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  v5.19.2-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  current-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  v5.19.2-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  current-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  v5.19.2-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256
  current-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256

IterationCount=3  LaunchCount=1  WarmupCount=3  

```
| Method | Job            | Runtime            | Arguments                 | testCase             | Mean       | Error        | StdDev      | Ratio | RatioSD |
|------- |--------------- |------------------- |-------------------------- |--------------------- |-----------:|-------------:|------------:|------:|--------:|
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 1,762.3 ns |    104.76 ns |     5.74 ns |  1.00 |    0.00 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid checksum     | 1,798.5 ns |  1,008.09 ns |    55.26 ns |  1.02 |    0.03 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 6,066.0 ns |    341.83 ns |    18.74 ns |  1.00 |    0.00 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid checksum     | 6,279.0 ns |  1,982.96 ns |   108.69 ns |  1.04 |    0.02 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 7,034.8 ns |  5,194.59 ns |   284.73 ns |  1.00 |    0.05 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid checksum     | 7,100.0 ns |  6,088.26 ns |   333.72 ns |  1.01 |    0.05 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid length       | 1,933.3 ns |    218.70 ns |    11.99 ns |  1.00 |    0.06 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid length       | 1,940.7 ns |  2,456.63 ns |   134.66 ns |  1.00 |    0.08 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid length       | 6,047.1 ns |  1,070.63 ns |    58.68 ns |  0.86 |    0.12 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid length       | 7,134.8 ns |  1,131.87 ns |    62.04 ns |  0.98 |    0.01 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid length       | 7,177.6 ns | 19,426.47 ns | 1,064.83 ns |  1.02 |    0.19 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid length       | 7,260.3 ns |    925.92 ns |    50.75 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lowercase, grouped   |   182.1 ns |     29.02 ns |     1.59 ns |  0.92 |    0.01 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   197.9 ns |     16.30 ns |     0.89 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lowercase, grouped   |   230.4 ns |     20.80 ns |     1.14 ns |  0.94 |    0.00 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   245.2 ns |     13.92 ns |     0.76 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lowercase, grouped   |   320.0 ns |     20.13 ns |     1.10 ns |  0.89 |    0.01 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   359.7 ns |     39.57 ns |     2.17 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lower(...)space [31] |   212.4 ns |    538.91 ns |    29.54 ns |  0.96 |    0.12 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   220.4 ns |      5.19 ns |     0.28 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lower(...)space [31] |   232.4 ns |     18.03 ns |     0.99 ns |  0.90 |    0.00 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   258.1 ns |     17.17 ns |     0.94 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lower(...)space [31] |   327.3 ns |     29.19 ns |     1.60 ns |  0.90 |    0.00 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   364.2 ns |     14.24 ns |     0.78 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unexp(...)ation [22] | 1,767.2 ns |    132.32 ns |     7.25 ns |  0.99 |    0.00 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 1,793.5 ns |    116.11 ns |     6.36 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 5,888.6 ns |    532.62 ns |    29.19 ns |  1.00 |    0.01 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unexp(...)ation [22] | 6,597.2 ns | 18,499.86 ns | 1,014.04 ns |  1.12 |    0.15 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unexp(...)ation [22] | 7,018.5 ns |  1,912.03 ns |   104.80 ns |  0.96 |    0.10 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 7,349.2 ns | 16,509.12 ns |   904.92 ns |  1.01 |    0.15 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unknown country      | 1,869.8 ns |    373.93 ns |    20.50 ns |  0.86 |    0.14 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unknown country      | 2,224.9 ns |  8,286.30 ns |   454.20 ns |  1.03 |    0.25 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unknown country      | 6,043.3 ns |  2,874.95 ns |   157.59 ns |  0.87 |    0.12 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unknown country      | 7,023.7 ns | 18,693.35 ns | 1,024.65 ns |  1.02 |    0.19 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unknown country      | 7,079.9 ns |    418.77 ns |    22.95 ns |  1.00 |    0.00 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unknown country      | 7,695.3 ns | 10,166.77 ns |   557.28 ns |  1.09 |    0.07 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Valid                |   187.1 ns |      7.91 ns |     0.43 ns |  0.92 |    0.02 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Valid                |   204.4 ns |     76.55 ns |     4.20 ns |  1.00 |    0.03 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Valid                |   234.9 ns |    124.21 ns |     6.81 ns |  1.00 |    0.04 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Valid                |   249.7 ns |    574.14 ns |    31.47 ns |  1.06 |    0.12 |
|        |                |                    |                           |                      |            |              |             |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Valid                |   296.5 ns |     21.79 ns |     1.19 ns |  0.86 |    0.01 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Valid                |   343.4 ns |     34.34 ns |     1.88 ns |  1.00 |    0.01 |
