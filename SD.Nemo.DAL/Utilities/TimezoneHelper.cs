using System;
using System.Collections.Generic;

namespace SD.Nemo.DAL.Utilities
{
    /// <summary>
    /// Utility class for timezone-related operations
    /// </summary>
    public static class TimezoneHelper
    {
        /// <summary>
        /// Resolves a timezone string to a TimeZoneInfo object with support for various formats
        /// </summary>
        /// <param name="tzId">Timezone identifier (e.g., "IST", "India Standard Time", "Asia/Kolkata")</param>
        /// <returns>TimeZoneInfo object, defaults to UTC if timezone cannot be resolved</returns>
        public static TimeZoneInfo ResolveTimeZone(string? tzId)
        {
            if (string.IsNullOrWhiteSpace(tzId))
                return TimeZoneInfo.Utc;

            // Clean up the timezone string - remove extra descriptions
            var cleanTzId = tzId.Trim();
            
            // Handle formats like "IST (Indian Standard Time, UTC+5:30)"
            if (cleanTzId.Contains("("))
            {
                // Extract the part before the parenthesis
                var beforeParen = cleanTzId.Split('(')[0].Trim();
                if (!string.IsNullOrWhiteSpace(beforeParen))
                    cleanTzId = beforeParen;
            }

            // Map common abbreviations and IANA IDs to Windows timezone IDs
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "IST", "India Standard Time" },
                { "Asia/Kolkata", "India Standard Time" },
                { "Asia/Calcutta", "India Standard Time" },
                { "Indian Standard Time", "India Standard Time" },
                { "India Standard Time", "India Standard Time" }
            };

            // Try to find a mapping
            if (map.TryGetValue(cleanTzId, out var mappedId))
                cleanTzId = mappedId;

            // Try Windows timezone ID first (works on Windows)
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(cleanTzId);
            }
            catch (TimeZoneNotFoundException)
            {
                // If not found, try common alternatives
                if (cleanTzId.Contains("IST", StringComparison.OrdinalIgnoreCase) || 
                    cleanTzId.Contains("India", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    }
                    catch
                    {
                        // Fallback to UTC+5:30 offset if India Standard Time not found
                        return TimeZoneInfo.CreateCustomTimeZone("IST", TimeSpan.FromHours(5.5), "IST", "IST");
                    }
                }
                
                return TimeZoneInfo.Utc;
            }
        }

        /// <summary>
        /// Converts epoch timestamp (Unix seconds) to local DateTime using the specified timezone
        /// </summary>
        /// <param name="epochSeconds">Unix timestamp in seconds</param>
        /// <param name="timezone">Timezone to convert to</param>
        /// <returns>DateTime in the specified timezone, or null if epochSeconds is 0 or less</returns>
        public static DateTime? ConvertEpochToLocalTime(long epochSeconds, TimeZoneInfo timezone)
        {
            if (epochSeconds <= 0)
                return null;

            try
            {
                // Convert epoch to UTC DateTime
                var utcDateTime = DateTimeOffset.FromUnixTimeSeconds(epochSeconds).UtcDateTime;
                
                // Convert UTC to local timezone
                return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timezone);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Converts epoch timestamp (Unix seconds) to local DateTime using timezone from company
        /// </summary>
        /// <param name="epochSeconds">Unix timestamp in seconds</param>
        /// <param name="companyTimezone">Company timezone string</param>
        /// <returns>DateTime in the company timezone, or null if epochSeconds is 0 or less</returns>
        public static DateTime? ConvertEpochToLocalTime(long epochSeconds, string? companyTimezone)
        {
            if (epochSeconds <= 0)
                return null;

            var timezone = ResolveTimeZone(companyTimezone);
            return ConvertEpochToLocalTime(epochSeconds, timezone);
        }
        /// <summary>
        /// Converts a local DateTime in the specified timezone to Unix timestamp (seconds)
        /// </summary>
        /// <param name="localTime">The local time</param>
        /// <param name="timezone">The timezone of the local time</param>
        /// <returns>Unix timestamp in seconds</returns>
        public static long ConvertLocalTimeToEpoch(DateTime localTime, TimeZoneInfo timezone)
        {
            // If it's already UTC, we just convert to Unix timestamp directly
            if (localTime.Kind == DateTimeKind.Utc)
            {
                return new DateTimeOffset(localTime).ToUnixTimeSeconds();
            }

            // Treat incoming time as Unspecified kind if it's Local (to avoid double conversion)
            DateTime localDateTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
            
            // Convert local timezone to UTC
            DateTime utcDateTime = TimeZoneInfo.ConvertTimeToUtc(localDateTime, timezone);
            
            // Convert to Unix timestamp
            return new DateTimeOffset(utcDateTime).ToUnixTimeSeconds();
        }

        /// <summary>
        /// Converts a local DateTime to Unix timestamp (seconds) using timezone from company
        /// </summary>
        /// <param name="localTime">The local time</param>
        /// <param name="companyTimezone">Company timezone string</param>
        /// <returns>Unix timestamp in seconds</returns>
        public static long ConvertLocalTimeToEpoch(DateTime localTime, string? companyTimezone)
        {
            var timezone = ResolveTimeZone(companyTimezone);
            return ConvertLocalTimeToEpoch(localTime, timezone);
        }
    }
}

