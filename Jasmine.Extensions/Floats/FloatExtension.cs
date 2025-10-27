using System;

namespace Jasmine.Extensions.Floats
{
    public static class FloatExtension
    {
        /// <summary>
        /// Rounds a single-precision floating-point value to a specified number of fractional digits, using midpoint
        /// rounding away from zero.
        /// </summary>
        /// <remarks>This method uses <see cref="MidpointRounding.AwayFromZero"/> to round midpoint
        /// values. If <paramref name="digits"/> is outside the range 0 to 7, an <see
        /// cref="ArgumentOutOfRangeException"/> is thrown.</remarks>
        /// <param name="value">The single-precision floating-point number to round.</param>
        /// <param name="digits">The number of decimal places in the returned value. Must be between 0 and 7, inclusive.</param>
        /// <returns>A single-precision floating-point number rounded to the specified number of fractional digits.</returns>
        public static float ToFixed(this float value, int digits) => (float)Math.Round(value, digits, MidpointRounding.AwayFromZero);

    }
}
