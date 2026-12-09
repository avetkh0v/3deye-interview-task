# 3dEYE.FileSorter

```
BenchmarkDotNet v0.15.8, macOS 27.2.1 (26B131) [Darwin 27.2.0]
Unknown processor
.NET SDK 10.0.201
  [Host] : .NET 10.0.5 (10.0.5, 10.0.526.15411), Arm64 RyuJIT armv8.0-a

Job=ShortRun  Toolchain=InProcessEmitToolchain  InvocationCount=1  
IterationCount=2  LaunchCount=1  UnrollFactor=1  
WarmupCount=1  

| Method   | SizeMiB | Workers | Mean     | Error     | StdDev   | Gen0         | Gen1        | Gen2        | Allocated  |
|--------- |-------- |-------- |---------:|----------:|---------:|-------------:|------------:|------------:|-----------:|
| SortFile | 50      | 1       |  1.633 s |  16.385 s | 0.0364 s |   59000.0000 |  18000.0000 |   5000.0000 |  456.44 MB |
| SortFile | 50      | 4       |  1.275 s |  12.409 s | 0.0276 s |   59000.0000 |  19000.0000 |   6000.0000 |  456.44 MB |
| SortFile | 1024    | 1       | 47.904 s | 472.001 s | 1.0485 s | 1185000.0000 | 274000.0000 | 126000.0000 | 9174.85 MB |
| SortFile | 1024    | 4       | 34.912 s | 409.712 s | 0.9102 s | 1152000.0000 | 241000.0000 |  77000.0000 | 9174.71 MB |

```
