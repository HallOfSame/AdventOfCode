using System;

namespace Helpers.Extensions
{
    public static class IntExtensions
    {
        extension(int number)
        {
            /// <summary>
            /// Replaces every digit that is <paramref name="target"/> in <paramref name="number"/> with <paramref name="replacement"/>.
            /// </summary>
            public int ReplaceDigit(int target, int replacement)
            {
                if (number < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(number), "Only supports positive values");
                }

                var result = 0;
                var multiplier = 1;

                while (number > 0)
                {
                    var digit = number % 10;

                    if (digit == target)
                    {
                        digit = replacement;
                    }

                    result += digit * multiplier;
                    multiplier *= 10;
                    number /= 10;
                }

                return result;
            }

            public int AddDigit(int digit)
            {
                return number * 10 + digit;
            }
        }
    }
}
