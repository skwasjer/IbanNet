# IbanNet Benchmark Results

## Running benchmarks

To run the benchmark:
```
cd ./test/IbanNet.Benchmark
dotnet run -c Release -f net10.0 --runtimes net10.0 net80 net48
```

> Tip: exclude TFM's from the runtimes if you are focusing on a specific performance issue, to speed up individual runs. Do run the full benchmark against all TFM's to check for regressions.
