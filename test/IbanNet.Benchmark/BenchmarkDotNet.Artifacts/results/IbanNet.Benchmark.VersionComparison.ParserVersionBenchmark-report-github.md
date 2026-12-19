```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.7943/22H2/2022Update)
Intel Core i7-8700K CPU 3.70GHz (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]         : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  current-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  v5.19.2-net100 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  v5.19.2-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  current-net80  : .NET 8.0.34 (8.0.34, 8.0.3426.52217), X64 RyuJIT x86-64-v3
  v5.19.2-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256
  current-net48  : .NET Framework 4.8.1 (4.8.9366.0), X64 RyuJIT VectorSize=256

IterationCount=3  LaunchCount=1  WarmupCount=3  

```
| Method | Job            | Runtime            | Arguments                 | testCase             | Mean       | Error       | StdDev    | Ratio | RatioSD |
|------- |--------------- |------------------- |-------------------------- |--------------------- |-----------:|------------:|----------:|------:|--------:|
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid checksum     | 1,767.6 ns |    72.75 ns |   3.99 ns |  0.98 |    0.01 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 1,803.1 ns |   529.44 ns |  29.02 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 5,658.2 ns |   424.08 ns |  23.25 ns |  1.00 |    0.01 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid checksum     | 5,751.5 ns |   390.84 ns |  21.42 ns |  1.02 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid checksum     | 6,692.5 ns |   195.77 ns |  10.73 ns |  1.00 |    0.00 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid checksum     | 6,748.0 ns |   179.03 ns |   9.81 ns |  1.01 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Invalid length       | 1,813.9 ns |   104.75 ns |   5.74 ns |  1.00 |    0.00 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Invalid length       | 1,818.4 ns |   166.25 ns |   9.11 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Invalid length       | 5,862.9 ns |   779.36 ns |  42.72 ns |  1.00 |    0.01 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Invalid length       | 5,892.7 ns |   108.17 ns |   5.93 ns |  1.01 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Invalid length       | 7,000.2 ns |   359.98 ns |  19.73 ns |  1.00 |    0.00 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Invalid length       | 7,259.3 ns | 4,051.78 ns | 222.09 ns |  1.04 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lowercase, grouped   |   178.1 ns |     4.99 ns |   0.27 ns |  0.89 |    0.00 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   200.9 ns |     1.49 ns |   0.08 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   256.2 ns |   142.34 ns |   7.80 ns |  1.00 |    0.04 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lowercase, grouped   |   265.7 ns |    50.21 ns |   2.75 ns |  1.04 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lowercase, grouped   |   312.3 ns |    46.00 ns |   2.52 ns |  0.84 |    0.01 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lowercase, grouped   |   372.6 ns |    82.88 ns |   4.54 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Lower(...)space [31] |   182.8 ns |    50.23 ns |   2.75 ns |  0.83 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Lower(...)space [31] |   220.1 ns |    57.35 ns |   3.14 ns |  0.87 |    0.03 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   220.1 ns |   187.44 ns |  10.27 ns |  1.00 |    0.06 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   254.0 ns |   155.80 ns |   8.54 ns |  1.00 |    0.04 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Lower(...)space [31] |   318.9 ns |    47.09 ns |   2.58 ns |  0.85 |    0.01 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Lower(...)space [31] |   377.2 ns |    59.37 ns |   3.25 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unexp(...)ation [22] | 1,723.1 ns |   155.14 ns |   8.50 ns |  0.99 |    0.00 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 1,742.3 ns |    69.86 ns |   3.83 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unexp(...)ation [22] | 5,777.6 ns |   222.53 ns |  12.20 ns |  0.99 |    0.01 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 5,813.3 ns |   683.52 ns |  37.47 ns |  1.00 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unexp(...)ation [22] | 6,602.4 ns |   583.00 ns |  31.96 ns |  1.00 |    0.01 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unexp(...)ation [22] | 6,732.0 ns |   317.05 ns |  17.38 ns |  1.02 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Unknown country      | 1,804.0 ns |    78.53 ns |   4.30 ns |  1.00 |    0.00 |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Unknown country      | 1,834.8 ns |   243.90 ns |  13.37 ns |  1.02 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Unknown country      | 5,736.3 ns |   427.90 ns |  23.45 ns |  1.00 |    0.01 |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Unknown country      | 5,744.7 ns |   308.55 ns |  16.91 ns |  1.00 |    0.00 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Unknown country      | 6,905.1 ns | 1,007.72 ns |  55.24 ns |  1.00 |    0.01 |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Unknown country      | 6,951.5 ns |   727.52 ns |  39.88 ns |  1.01 |    0.01 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net100 | .NET 10.0          | /p:IbanNetVersion=current | Valid                |   184.9 ns |    16.96 ns |   0.93 ns |  0.91 |    0.04 |
| Parse  | v5.19.2-net100 | .NET 10.0          | /p:IbanNetVersion=5.19.2  | Valid                |   203.4 ns |   189.41 ns |  10.38 ns |  1.00 |    0.06 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net80  | .NET 8.0           | /p:IbanNetVersion=current | Valid                |   223.4 ns |    59.06 ns |   3.24 ns |  0.97 |    0.02 |
| Parse  | v5.19.2-net80  | .NET 8.0           | /p:IbanNetVersion=5.19.2  | Valid                |   229.2 ns |    71.65 ns |   3.93 ns |  1.00 |    0.02 |
|        |                |                    |                           |                      |            |             |           |       |         |
| Parse  | current-net48  | .NET Framework 4.8 | /p:IbanNetVersion=current | Valid                |   317.9 ns |   240.64 ns |  13.19 ns |  0.97 |    0.04 |
| Parse  | v5.19.2-net48  | .NET Framework 4.8 | /p:IbanNetVersion=5.19.2  | Valid                |   328.9 ns |   190.84 ns |  10.46 ns |  1.00 |    0.04 |
