# Vanaheimr Metrological CBOR (.NET)

[![CI](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/ci.yml/badge.svg)](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/ci.yml)
[![Nightly](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/nightly.yml/badge.svg)](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/nightly.yml)
[![.NET](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](LICENSE)

C# / .NET implementation of **RFC 8949 Deterministic CBOR**, **Metrological CBOR (CBOR Tag 44252 / `0xACDC`)**, the **Metrological Text Format**, and lossless **CBOR ↔ JSON** document conversion.

Extracted from [Vanaheimr Styx](https://github.com/Vanaheimr/Styx) as a standalone library in the `org.GraphDefined.Vanaheimr.MetrologicalCBOR` namespace, continuously cross-verified against the TypeScript ([MetrologicalCBOR.TS](https://github.com/Vanaheimr/MetrologicalCBOR.TS)), Python ([MetrologicalCBOR.PY](https://github.com/Vanaheimr/MetrologicalCBOR.PY)), and Rust ([MetrologicalCBOR.RS](https://github.com/Vanaheimr/MetrologicalCBOR.RS)) implementations via [MCBORConformanceTests](https://github.com/Vanaheimr/MCBORConformanceTests).

## Features

- **RFC 8949 Deterministic CBOR**: `CBORReader`, `CBORWriter`, immutable `CBORValue` document model, diagnostic notation (`CBORDiagnosticNotation`), strict duplicate-key & resource-limit validation.
- **Metrological CBOR (Tag 44252)**: `MetrologicalValue`, `UnitOfMeasure`, `UnitExpression`, `SIPrefix`, `MeasurementUncertainty` (GUM k-factor, confidence probability, distribution) preserving exact decimal scale and SI prefixes.
- **Strongly-Typed SI Units & Uncertainty Helpers**: `Watt`, `WattHour`, `Volt`, `Ampere`, `VoltAmpere`, `VoltAmpereReactive`, `Ohm`, `Hertz`, `Farad`, `Henry`, `Siemens`, `Celsius`, `Kelvin`, `Meter`, `SquareMeter`, `QubicMeter`, `Kilogram`, `Tonne`, `BitPerSecond`, `BytePerSecond` implementing `IMetrology<T>` (generic math, `ISpanParsable<T>`, `ISpanFormattable`), `StdDev<T>`, and direct bridges (`AsMetrologicalValue`, `TryToWatt`, …) to `MetrologicalValue`.
- **Text & JSON Mapping**: canonical metrological text parsing/formatting and `CBORJSON` document conversion (both `Newtonsoft.Json.Linq.JToken` and direct UTF-8 `System.Text.Json`).

## Build & Test

```bash
dotnet build MetrologicalCBOR.slnx --configuration Release
dotnet test MetrologicalCBORTests/MetrologicalCBORTests.csproj --configuration Release
```

## License

Apache License 2.0 — see [LICENSE](LICENSE).
