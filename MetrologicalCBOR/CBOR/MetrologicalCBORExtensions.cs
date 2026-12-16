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

using System.Diagnostics.CodeAnalysis;

#endregion

namespace org.GraphDefined.Vanaheimr.MetrologicalCBOR
{

    /// <summary>
    /// CBOR writer/reader conveniences for metrological values (tag 44252).
    /// </summary>
    public static class MetrologicalCBORExtensions
    {

        #region WriteMetrologicalValue  (this CBORWriter, MetrologicalValue, SymbolicUnit = false)

        /// <summary>
        /// Write the given metrological value (tag 44252).
        /// </summary>
        /// <param name="CBORWriter">A CBOR writer.</param>
        /// <param name="MetrologicalValue">A metrological value.</param>
        /// <param name="SymbolicUnit">Whether to write the unit as its symbol text instead of its numeric identification.</param>
        public static void WriteMetrologicalValue(this CBORWriter    CBORWriter,
                                                  MetrologicalValue  MetrologicalValue,
                                                  Boolean            SymbolicUnit = false)
        {
            MetrologicalValue.WriteTo(CBORWriter, SymbolicUnit);
        }

        #endregion

        #region TryReadMetrologicalValue(this CBORReader, out MetrologicalValue, out ErrorResponse)

        /// <summary>
        /// Try to read a metrological value (tag 44252).
        /// Note: Malformed CBOR data throws a CBORException;
        /// false is only returned for semantic errors like
        /// unknown units or non-canonical SI prefixes.
        /// </summary>
        /// <param name="CBORReader">A CBOR reader.</param>
        /// <param name="MetrologicalValue">The parsed metrological value.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryReadMetrologicalValue(this ref CBORReader               CBORReader,
                                                       out MetrologicalValue             MetrologicalValue,
                                                       [NotNullWhen(false)] out String?  ErrorResponse)
        {

            var cbor = CBORValue.ReadFrom(ref CBORReader);

            return MetrologicalValue.TryParse(cbor,
                                              out MetrologicalValue,
                                              out ErrorResponse);

        }

        #endregion

    }

}
