# Working on MetrologicalCBOR.NET

This library implements CBOR (RFC 8949) and Metrological CBOR (tag 44252) for
.NET. The [specification](https://github.com/OpenChargingTechnology/Whitepapers/tree/master/MetrologicalCBOR)
decides what is correct. Use English for code, comments, documentation and
commit messages.

## Find the right file

| Area | Files in `MetrologicalCBOR/` |
| --- | --- |
| Reading and writing CBOR | `CBOR/CBORReader.cs`, `CBOR/CBORWriter.cs` and their options |
| CBOR documents | `CBOR/CBORValue.cs`, `CBOR/CBORMap.cs`, `CBOR/CBORArray.cs`, `CBOR/CBORDiagnosticNotation.cs` |
| Tag 44252 on the wire | `CBOR/MetrologicalCBORExtensions.cs` |
| CBOR and JSON | `CBOR/CBORJSON.cs` (whole documents), `CBOR/CBORJSONTextEncoder.cs`, `CBOR/CBORJSONConverter.cs` (older one-way conversion) |
| Values, units and uncertainty | `Metrology/MetrologicalValue.cs`, `Metrology/UnitOfMeasure.cs`, `Metrology/UnitExpression.cs`, `Metrology/SIPrefix.cs`, `Metrology/MeasurementUncertainty.cs` |
| Typed quantities such as `Watt` | the other files in `Metrology/`, bridged by `CBOR/MetrologyCBORExtensions.cs` |

Tests are in `MetrologicalCBORTests/` with the same two folders. Signatures,
encryption and certificates belong in [COSE.NET](https://github.com/Vanaheimr/COSE.NET).

## Rules to keep

- Never change a reading. `5` and `5.0` are different values on the wire,
  absent uncertainty is not zero uncertainty, and nothing is rounded silently.
  Use `Decimal` and integers, not `Double`, on the way between CBOR, text and JSON.
- The writer uses the shortest form of numbers and lengths by default. It sorts
  map keys and refuses indefinite lengths only with
  `CBORWriterOptions.Deterministic`. A change to the bytes of either mode breaks
  signatures made over them.
- Keep the reader's limits on depth, items and string length. Check a declared
  length before allocating memory for it.
- Parse and format with `CultureInfo.InvariantCulture`.
- `TryParse` methods return `false` and an error response. They do not throw
  for bad input.
- Unit numbers come from the specification. Do not add or renumber one here.
- COSE.NET builds on this library. Removing or renaming a public member breaks it.

## Build and test

You need the .NET 11 SDK.

```sh
dotnet build MetrologicalCBOR.slnx --configuration Release
dotnet test MetrologicalCBORTests/MetrologicalCBORTests.csproj --configuration Release
```

- Release builds treat warnings as errors. Build Release before you hand over.
- Run one test class with `--filter FullyQualifiedName~CBORReaderTests`.
- `SpecificationVectorTests` needs the vectors of the specification. Set
  `MCBOR_TEST_VECTORS` to its `MetrologicalCBOR/test-vectors` folder or copy the
  files to `spec/test-vectors/`, which git ignores. Without them the run still
  passes. It reports one ignored test and leaves out about 150 others.
- Package versions are in `Directory.Packages.props`, not in the projects.
- Run benchmarks with
  `dotnet run --project MetrologicalCBORBenchmarks --configuration Release -- --filter "*"`.

## Style

Follow `.editorconfig` and the code around you: framework type names (`String`,
`Int32`, `Boolean`), aligned columns, `#region` blocks, XML documentation on
public members and parameters in PascalCase. New files start with the Apache
2.0 header of the existing ones.

## Prepare the change

- Add a test that fails without the change, with the expected bytes written out
  and not computed by the writer under test.
- [MCBORConformanceTests](https://github.com/Vanaheimr/MCBORConformanceTests)
  compares this library with those in TypeScript, Python and Rust. Run it for
  changes to encoding, text, JSON or limits.
- Update the examples in [README.md](README.md) if they are affected.
- Vulnerabilities are reported privately. See [SECURITY.md](SECURITY.md).
- State which checks you ran and which you left out.
