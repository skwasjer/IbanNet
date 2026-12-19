```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]         : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  v5.19.2-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  current-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  current-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  v5.19.2-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  v5.19.2-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256
  current-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256

IterationCount=3  LaunchCount=1  WarmupCount=3  

```
| Method | Job            | Runtime            | Arguments                 | testCase             | Mean       | Error       | StdDev    | Ratio | RatioSD |
|------- |--------------- |------------------- |-------------------------- |--------------------- |-----------:|------------:|----------:|------:|--------:|
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 1,726.0 ns |   516.87 ns |  28.33 ns |  1.00 |    0.02 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid checksum     | 1,780.7 ns |   582.70 ns |  31.94 ns |  1.03 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid checksum     | 5,604.4 ns |   681.40 ns |  37.35 ns |  0.97 |    0.01 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 5,793.2 ns | 1,326.28 ns |  72.70 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 6,591.3 ns | 2,883.44 ns | 158.05 ns |  1.00 |    0.03 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid checksum     | 6,632.3 ns | 1,849.17 ns | 101.36 ns |  1.01 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid length       | 1,877.5 ns |   522.63 ns |  28.65 ns |  1.00 |    0.02 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid length       | 1,906.1 ns |   956.30 ns |  52.42 ns |  1.02 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid length       | 5,770.1 ns |   928.38 ns |  50.89 ns |  0.91 |    0.04 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid length       | 6,326.0 ns | 5,158.33 ns | 282.75 ns |  1.00 |    0.05 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid length       | 6,987.7 ns | 1,377.74 ns |  75.52 ns |  1.00 |    0.01 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid length       | 7,154.8 ns | 1,568.20 ns |  85.96 ns |  1.02 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lowercase, grouped   |   175.8 ns |    68.03 ns |   3.73 ns |  0.89 |    0.05 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   198.0 ns |   235.96 ns |  12.93 ns |  1.00 |    0.08 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lowercase, grouped   |   227.6 ns |   100.60 ns |   5.51 ns |  0.96 |    0.03 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   236.4 ns |    76.81 ns |   4.21 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lowercase, grouped   |   308.5 ns |   127.08 ns |   6.97 ns |  0.87 |    0.03 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   354.6 ns |   187.82 ns |  10.29 ns |  1.00 |    0.04 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lower(...)space [31] |   190.6 ns |   146.50 ns |   8.03 ns |  0.96 |    0.04 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   197.5 ns |    27.06 ns |   1.48 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lower(...)space [31] |   230.1 ns |    49.18 ns |   2.70 ns |  0.96 |    0.04 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   241.3 ns |   211.66 ns |  11.60 ns |  1.00 |    0.06 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lower(...)space [31] |   319.6 ns |   164.22 ns |   9.00 ns |  0.92 |    0.02 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   348.2 ns |    66.89 ns |   3.67 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 1,765.5 ns |   876.98 ns |  48.07 ns |  1.00 |    0.03 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unexp(...)ation [22] | 1,768.3 ns |   804.72 ns |  44.11 ns |  1.00 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unexp(...)ation [22] | 5,745.5 ns |   733.70 ns |  40.22 ns |  0.98 |    0.01 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 5,833.8 ns | 1,172.57 ns |  64.27 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 6,643.3 ns | 1,724.32 ns |  94.52 ns |  1.00 |    0.02 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unexp(...)ation [22] | 6,959.5 ns |   933.44 ns |  51.16 ns |  1.05 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unknown country      | 1,824.9 ns |   662.61 ns |  36.32 ns |  0.99 |    0.02 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unknown country      | 1,844.9 ns |   445.03 ns |  24.39 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unknown country      | 5,740.1 ns | 2,213.62 ns | 121.34 ns |  1.00 |    0.03 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unknown country      | 5,921.9 ns |   534.41 ns |  29.29 ns |  1.03 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unknown country      | 7,003.6 ns | 3,189.85 ns | 174.85 ns |  1.00 |    0.03 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unknown country      | 7,073.0 ns | 1,411.04 ns |  77.34 ns |  1.01 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Valid                |   180.8 ns |   111.72 ns |   6.12 ns |  0.95 |    0.03 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Valid                |   190.0 ns |    30.33 ns |   1.66 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Valid                |   213.9 ns |    68.82 ns |   3.77 ns |  0.93 |    0.02 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Valid                |   230.7 ns |    76.73 ns |   4.21 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Valid                |   289.8 ns |    56.15 ns |   3.08 ns |  0.81 |    0.01 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Valid                |   358.0 ns |    88.49 ns |   4.85 ns |  1.00 |    0.02 |
