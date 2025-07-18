using Microsoft.AspNetCore.Components;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public static class Extensions
    {
        public static MarkupString AsMarkup(this string s) => (MarkupString)s;

        /// <summary>
        /// Maps a Stripe currency code (e.g. "usd", "eur") to your display sign.
        /// Falls back to SignNotAvailable if the code isn’t recognized.
        /// </summary>
        public static string ToCurrencySign(this string? currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                return Constants.StripeExtensions.Currency.SignNotAvailable;

            // normalize to lower‐case for matching
            return currencyCode.ToLowerInvariant() switch
            {
                "usd" => Constants.StripeExtensions.Currency.USD,
                "eur" => Constants.StripeExtensions.Currency.EUR,
                _ => Constants.StripeExtensions.Currency.SignNotAvailable
            };
        }

        /// <summary>
        /// Converts a string into PascalCase by removing separators (space, underscore, dash, etc.)
        /// and capitalizing the first letter of each word.
        /// </summary>
        public static string ToPascalCase(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Split on any non-letter/digit character
            var parts = Regex.Split(input, @"[^A-Za-z0-9]+");
            var sb = new StringBuilder();

            foreach (var part in parts)
            {
                if (part.Length == 0)
                    continue;

                // lowercase the rest, uppercase the first char
                var lower = part.ToLowerInvariant();
                sb.Append(char.ToUpperInvariant(lower[0]));
                if (lower.Length > 1)
                    sb.Append(lower.Substring(1));
            }

            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tuple"></param>
        /// <returns></returns>
        public static TaskAwaiter GetAwaiter(this (Task, Task) tuple) =>
            Task.WhenAll(tuple.Item1, tuple.Item2).GetAwaiter();

    }
}
