``` ini

BenchmarkDotNet=v0.13.2, OS=Windows 11 (10.0.26200.8655)
Unknown processor
.NET SDK=10.0.203
  [Host]     : .NET 10.0.7 (10.0.726.21808), X64 RyuJIT AVX2
  Job-XQRTUT : .NET 10.0.7 (10.0.726.21808), X64 RyuJIT AVX2

IterationCount=5  WarmupCount=3  

```
|                                    Method |            Mean |          Error |         StdDev |          Median | Allocated |
|------------------------------------------ |----------------:|---------------:|---------------:|----------------:|----------:|
|                  &#39;AddV1: Simple addition&#39; |       0.0227 ns |      0.0837 ns |      0.0217 ns |       0.0143 ns |         - |
|    &#39;AddV2: Simple addition (alternative)&#39; |       0.2553 ns |      1.1390 ns |      0.2958 ns |       0.1509 ns |         - |
| &#39;FactorialRecursive: Recursive factorial&#39; |      18.7418 ns |      3.4449 ns |      0.8946 ns |      19.0638 ns |         - |
| &#39;FactorialIterative: Iterative factorial&#39; |       5.3889 ns |      2.0039 ns |      0.3101 ns |       5.3892 ns |         - |
|         &#39;IsPrimeBasic: Basic prime check&#39; | 271,478.7598 ns | 74,147.9285 ns | 19,255.9816 ns | 279,314.8438 ns |         - |
| &#39;IsPrimeOptimized: Optimized prime check&#39; |     330.6168 ns |     12.0388 ns |      3.1264 ns |     330.6808 ns |         - |
|      &#39;PowerMath: Math.Pow implementation&#39; |      20.8908 ns |      3.3367 ns |      0.8665 ns |      20.8569 ns |         - |
| &#39;PowerLoop: Loop-based power calculation&#39; |       6.2955 ns |      3.0376 ns |      0.7889 ns |       5.8255 ns |         - |
