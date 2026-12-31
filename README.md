# Metrological CBOR for C# / .NET

[![CI](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/ci.yml/badge.svg?branch=master&event=push)](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/ci.yml?query=branch%3Amaster+event%3Apush)
[![Nightly](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/nightly.yml/badge.svg?branch=master)](https://github.com/Vanaheimr/MetrologicalCBOR.NET/actions/workflows/nightly.yml?query=branch%3Amaster)
[![Conformance CI](https://github.com/Vanaheimr/MCBORConformanceTests/actions/workflows/ci.yml/badge.svg?branch=master&event=push)](https://github.com/Vanaheimr/MCBORConformanceTests/actions/workflows/ci.yml?query=branch%3Amaster+event%3Apush)

C# / .NET implementation of **RFC 8949 Deterministic CBOR**, **Metrological CBOR (CBOR Tag 44252 / `0xACDC`)**, the **Metrological Text Format**, and lossless **CBOR ↔ JSON** document conversion.

Extracted from [Vanaheimr Styx](https://github.com/Vanaheimr/Styx) as a standalone library in the `org.GraphDefined.Vanaheimr.MetrologicalCBOR` namespace, continuously cross-verified against the TypeScript ([MetrologicalCBOR.TS](https://github.com/Vanaheimr/MetrologicalCBOR.TS)), Python ([MetrologicalCBOR.PY](https://github.com/Vanaheimr/MetrologicalCBOR.PY)), and Rust ([MetrologicalCBOR.RS](https://github.com/Vanaheimr/MetrologicalCBOR.RS)) implementations via [MCBORConformanceTests](https://github.com/Vanaheimr/MCBORConformanceTests).

## Exact measurement input

The value, uncertainty magnitude and coverage factor must fit a 96-bit
decimal coefficient at the stated scale (0 to 28). Even trailing zeros
count. For example, `1e-28 A` fits and `1e-29 A` fails. Automatic JSON
recognition keeps an unrepresentable reading as its original string.
For JObject input, use a decimal point and omit grouping separators.
Prefer strings or Decimal tokens when the original scale matters. A
binary floating-point token has already lost its input spelling.

## Features

- **RFC 8949 Deterministic CBOR**: `CBORReader`, `CBORWriter`, immutable `CBORValue` document model, diagnostic notation (`ToDiagnosticString()`), strict duplicate-key & resource-limit validation.
- **Metrological CBOR (Tag 44252)**: `MetrologicalValue`, `UnitOfMeasure`, `UnitExpression`, `SIPrefix`, `MeasurementUncertainty` (GUM k-factor, confidence probability, distribution) preserving exact decimal scale and SI prefixes.
- **Strongly-Typed SI Units & Uncertainty Helpers**: `Watt`, `WattHour`, `Volt`, `Ampere`, `VoltAmpere`, `VoltAmpereReactive`, `Ohm`, `Hertz`, `Farad`, `Henry`, `Siemens`, `Celsius`, `Kelvin`, `Meter`, `SquareMeter`, `QubicMeter`, `Kilogram`, `Tonne`, `BitPerSecond`, `BytePerSecond` implementing `IMetrology<T>` (generic math, `ISpanParsable<T>`, `ISpanFormattable`), `StdDev<T>`, and direct bridges (`AsMetrologicalValue`, `TryToWatt`, …) to `MetrologicalValue`.
- **Text & JSON Mapping**: canonical metrological text parsing/formatting and `CBORJSON` document conversion (both `Newtonsoft.Json.Linq.JToken` and direct UTF-8 `System.Text.Json`).

## Usage Examples

### 1. Creating, Serializing, and Comparing Metrological Values (Tag 44252)

Decimal precision and SI prefixes are preserved verbatim on the wire (`5.0 mA` stays `5.0 mA` and never silently becomes `0.005 A`), while `EquivalentTo(...)` compares physical quantities exactly without floating-point rounding.

```csharp
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

// A calibrated voltage reading: (230.00 ±0.12) V, k=2 (95% confidence, normal distribution)
var uncertainty = new MeasurementUncertainty(
    Value:               0.12m,
    CoverageFactor:      2m,
    CoverageProbability: 0.95,
    Distribution:        UncertaintyDistribution.Normal
);

var voltage = new MetrologicalValue(
    Value:       230.00m,
    Unit:        UnitOfMeasure.Volt,
    Uncertainty: uncertainty
);

// Encode to deterministic CBOR (tag 44252 / 0xACDC) and decode back
byte[] cborBytes = voltage.ToByteArray();
MetrologicalValue decoded = MetrologicalValue.Parse(cborBytes);

Console.WriteLine(decoded);                                 // (230.00 ±0.12) V, k=2, p=0.95, normal
Console.WriteLine(decoded.Uncertainty?.StandardUncertainty); // 0.06

// Representation equality vs. physical equivalence
var fiveMilliAmps = new MetrologicalValue(5.0m,   UnitOfMeasure.Ampere, SIPrefix.Milli);
var fiveThousandths = new MetrologicalValue(0.005m, UnitOfMeasure.Ampere);

Console.WriteLine(fiveMilliAmps.Equals(fiveThousandths));       // False (different prefix & scale)
Console.WriteLine(fiveMilliAmps.EquivalentTo(fiveThousandths)); // True  (identical physical quantity)

// Explicit SI prefix conversion
MetrologicalValue inAmps = fiveMilliAmps.ConvertTo(SIPrefix.None);
Console.WriteLine(inAmps);                                      // 0.0050 A
```

### 2. Parsing and Formatting the Metrological Text Format

```csharp
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

// Simple readings, uncertainties, and compound SI unit expressions
var energy  = MetrologicalValue.Parse("12.345 kWh");
var grid    = MetrologicalValue.Parse("(230.00 ±0.12) V, k=2");
var gravity = MetrologicalValue.Parse("9.81 m·s^-2");

// Safe parsing for untrusted input
if (MetrologicalValue.TryParse("11.0 kW", out var power, out var error))
{
    Console.WriteLine($"{power.Value} {power.Prefix.Symbol}{power.Unit}"); // 11.0 kW
}
else
{
    Console.WriteLine($"Invalid reading: {error}");
}
```

### 3. Strongly-Typed SI Units, Arithmetic, and `StdDev<T>`

Use the strongly-typed SI structs (`WattHour`, `Watt`, `Volt`, `Ampere`, …) for type-safe domain arithmetic and statistics, then bridge directly to `MetrologicalValue` for CBOR serialization.

```csharp
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

var start = WattHour.FromKWh(1234.560m);
var end   = WattHour.FromKWh(1259.810m);
var delta = end - start;

Console.WriteLine($"Charged: {delta.kWh} kWh ({delta.Value} Wh)"); // Charged: 25.250 kWh (25250.000 Wh)

// Compute mean and sample standard deviation across repeated measurements
WattHour[] samples = [
    WattHour.FromWh(25_248m),
    WattHour.FromWh(25_251m),
    WattHour.FromWh(25_250m),
    WattHour.FromWh(25_251m)
];

StdDev<WattHour> stats = samples.StdDev(IsSampleData: true);

// Bridge directly to MetrologicalValue (kWh) and back
MetrologicalValue reading = delta.AsMetrologicalValue(SIPrefix.Kilo);
byte[] wire = reading.ToByteArray();

if (MetrologicalValue.Parse(wire).TryToWattHour(out var roundTripped))
{
    Console.WriteLine($"Round-tripped: {roundTripped.kWh} kWh");
}
```

### 4. CBOR Documents and Lossless CBOR ↔ JSON Conversion

`CBORJSON` follows RFC 8949 Section 6.1 and maps CBOR tag 44252 to a single canonical metrological text string in JSON — so JSON documents stay human-readable and round-trip back to byte-identical deterministic CBOR.

```csharp
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

// Build a deterministic CBOR meter-reading document
var document = CBORValue.FromMap([
    new KeyValuePair<CBORValue, CBORValue>(
        CBORValue.FromText("meter"),
        CBORValue.FromText("1ISA0000000042")
    ),
    new KeyValuePair<CBORValue, CBORValue>(
        CBORValue.FromText("energy"),
        MetrologicalValue.Parse("1234.567 kWh").ToCBOR()
    ),
    new KeyValuePair<CBORValue, CBORValue>(
        CBORValue.FromText("voltage"),
        MetrologicalValue.Parse("(230.0 ±0.5) V, k=2").ToCBOR()
    )
]);

byte[] cbor = document.ToByteArray(CBORWriterOptions.Canonical);

// Inspect RFC 8949 diagnostic notation
Console.WriteLine(document.ToDiagnosticString());

// Convert CBOR -> UTF-8 JSON text -> back to identical CBOR bytes
string json = CBORJSON.ToJSONText(cbor);
// {"meter":"1ISA0000000042","energy":"1234.567 kWh","voltage":"(230.0 ±0.5) V, k=2"}

CBORValue fromJson = CBORJSON.ToCBOR(json);
byte[] roundTripped = fromJson.ToByteArray(CBORWriterOptions.Canonical);

Console.WriteLine($"Byte-for-byte identical: {cbor.SequenceEqual(roundTripped)}"); // True
```

### 5. Low-Level `CBORWriter` / `CBORReader` with Strict Limits

For streaming or untrusted network payloads, use `CBORReader` with `CBORReaderOptions` and the `MetrologicalCBORExtensions` helpers.

```csharp
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

var writer = new CBORWriter(CBORWriterOptions.Canonical);
writer.WriteStartMap(2);
writer.WriteTextString("id");
writer.WriteUInt64(42);
writer.WriteTextString("power");
writer.WriteMetrologicalValue(MetrologicalValue.Parse("22.0 kW"));
writer.WriteEndMap();

byte[] bytes = writer.ToByteArray();

var options = new CBORReaderOptions
{
    MaxDepth             = 32,
    DuplicateKeyPolicy   = CBORDuplicateKeyPolicy.Error,
    RequireDeterministic = true
};

var reader = new CBORReader(bytes, options);
if (reader.ReadStartMap() is int count)
{
    for (int i = 0; i < count; i++)
    {
        string key = reader.ReadTextString();
        if (key == "power" && reader.TryReadMetrologicalValue(out var power, out var err))
            Console.WriteLine($"Power: {power}");
        else
            _ = CBORValue.ReadFrom(ref reader);
    }
}
```

## JSON output limits

`CBORJSONOptions.MaxOutputLength` defaults to 67,108,864 UTF-16 code units.
The text, UTF-8 and streaming APIs include escapes, punctuation and indentation.
The JToken API counts member names and string values. Exceeding the limit
throws `CBORJSONLimitException`. Discard any partial stream on failure.

## Build & Test

```bash
dotnet build MetrologicalCBOR.slnx --configuration Release
dotnet test MetrologicalCBORTests/MetrologicalCBORTests.csproj --configuration Release
```

## License

Apache License 2.0 — see [LICENSE](LICENSE).
