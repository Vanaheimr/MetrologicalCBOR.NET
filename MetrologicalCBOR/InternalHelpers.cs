/*
 * Copyright (c) 2010-2026 GraphDefined GmbH <achim.friedland@graphdefined.com>
 * This file is part of MetrologicalCBOR.NET <https://github.com/Vanaheimr/MetrologicalCBOR.NET>
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#region Usings

using System.Globalization;

using Newtonsoft.Json.Linq;

#endregion

namespace org.GraphDefined.Vanaheimr.MetrologicalCBOR
{

    internal static class InternalHelpers
    {

        internal static String ToHexString(this Byte[] ByteArray,
                                           Boolean     ToLower = true)

            => ToLower
                   ? Convert.ToHexStringLower(ByteArray)
                   : Convert.ToHexString(ByteArray);


        internal static String ToBase64URL(this Byte[] ByteArray)

            => Convert.ToBase64String(ByteArray)
                      .Replace('+', '-')
                      .Replace('/', '_')
                      .TrimEnd('=');


        internal static Int64 ToUnixTimestamp(this DateTime DateTime)

            => (Int64) Math.Floor(DateTime.Subtract(DateTime.UnixEpoch).TotalSeconds);


        internal static Int64 ToUnixTimestamp(this DateTimeOffset DateTime)

            => (Int64) Math.Floor(DateTime.Subtract(DateTimeOffset.UnixEpoch).TotalSeconds);


        internal static String ToISO8601(this DateTime  DateTime,
                                         Boolean        Fractions = true)

            => DateTime.ToUniversalTime()
                       .ToString("yyyy-MM-ddTHH:mm:ss" + (Fractions ? ".fff" : String.Empty), CultureInfo.InvariantCulture) + "Z";


        internal static String ToISO8601(this DateTimeOffset  DateTimeOffset,
                                         Boolean              Fractions = true)

            => DateTimeOffset.ToUniversalTime()
                             .ToString("yyyy-MM-ddTHH:mm:ss" + (Fractions ? ".fff" : String.Empty), CultureInfo.InvariantCulture) + "Z";


        internal static Decimal AsDecimal(this Double Value)

            => Double.IsFinite(Value)
                   ? Decimal.Parse(Value.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture)
                   : throw new OverflowException($"{Value.ToString(CultureInfo.InvariantCulture)} is no decimal!");


        internal static Decimal AsDecimal(this Single Value)

            => Single.IsFinite(Value)
                   ? Decimal.Parse(Value.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture)
                   : throw new OverflowException($"{Value.ToString(CultureInfo.InvariantCulture)} is no decimal!");


        internal static Decimal AsDecimal(this JToken Token)

            => Token switch {
                   JValue { Value: Double doubleValue } => doubleValue.AsDecimal(),
                   JValue { Value: Single singleValue } => singleValue.AsDecimal(),
                   _                                    => Token.Value<Decimal>()
               };

    }

    internal static class MathHelpers
    {

        internal static Decimal Pow10(Int32 Exponent)
        {

            if (Exponent < -28 || Exponent > 28)
                throw new ArgumentOutOfRangeException(
                          nameof(Exponent),
                          Exponent,
                          "The exponent must be between -28 and 28!"
                      );

            if (Exponent == 0)
                return 1m;

            Decimal result = 1m;
            var absExponent = Math.Abs(Exponent);

            for (var i = 0; i < absExponent; i++)
                result = (Exponent > 0)
                             ? result * 10m
                             : result / 10m;

            return result;

        }

        internal static Boolean TryAddExponent(Int32?     BaseExponent,
                                               Int32      UnitExponent,
                                               out Int32  Exponent)
        {

            Exponent = default;

            try
            {
                Exponent = checked((BaseExponent ?? 0) + UnitExponent);
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }

        }

    }

}
