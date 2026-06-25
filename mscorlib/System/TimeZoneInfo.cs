using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Microsoft.Win32;

namespace System
{
	/// <summary>Represents any time zone in the world.</summary>
	// Token: 0x0200013E RID: 318
	[Token(Token = "0x200013E")]
	[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
	[Serializable]
	public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback
	{
		// Token: 0x06000C02 RID: 3074 RVA: 0x0000A908 File Offset: 0x00008B08
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0x9E2960", Offset = "0x9E1D60", VA = "0x109E2960")]
		internal static bool UtcOffsetOutOfRange(TimeSpan offset)
		{
			return default(bool);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0x9DAD30", Offset = "0x9DA130", VA = "0x109DAD30")]
		private static List<TimeZoneInfo.AdjustmentRule> CreateAdjustmentRule(int year, out long[] data, out string[] names, string standardNameCurrentYear, string daylightNameCurrentYear)
		{
			return null;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x9DB530", Offset = "0x9DA930", VA = "0x109DB530")]
		private static TimeZoneInfo CreateLocalUnity()
		{
			return null;
		}

		// Token: 0x06000C05 RID: 3077
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0x9DCCD0", Offset = "0x9DC0D0", VA = "0x109DCCD0")]
		internal static extern uint EnumDynamicTimeZoneInformation(uint dwIndex, out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation);

		// Token: 0x06000C06 RID: 3078
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x9DDE10", Offset = "0x9DD210", VA = "0x109DDE10")]
		internal static extern uint GetDynamicTimeZoneInformation(out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation);

		// Token: 0x06000C07 RID: 3079
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0x9DDD40", Offset = "0x9DD140", VA = "0x109DDD40")]
		internal static extern uint GetDynamicTimeZoneInformationWin32(out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation);

		// Token: 0x06000C08 RID: 3080
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x9DDC50", Offset = "0x9DD050", VA = "0x109DDC50")]
		internal static extern uint GetDynamicTimeZoneInformationEffectiveYears(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation, out uint FirstYear, out uint LastYear);

		// Token: 0x06000C09 RID: 3081
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0x9DEF40", Offset = "0x9DE340", VA = "0x109DEF40")]
		internal static extern bool GetTimeZoneInformationForYear(ushort wYear, ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pdtzi, out TimeZoneInfo.TIME_ZONE_INFORMATION ptzi);

		// Token: 0x06000C0A RID: 3082 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0x9DAA50", Offset = "0x9D9E50", VA = "0x109DAA50")]
		internal static TimeZoneInfo.AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, DateTime startDate, DateTime endDate, int defaultBaseUtcOffset)
		{
			return null;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0000A920 File Offset: 0x00008B20
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0x9E1930", Offset = "0x9E0D30", VA = "0x109E1930")]
		private static bool TransitionTimeFromTimeZoneInformation(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, out TimeZoneInfo.TransitionTime transitionTime, bool readStartDate)
		{
			return default(bool);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x9E1D10", Offset = "0x9E1110", VA = "0x109E1D10")]
		internal static TimeZoneInfo TryCreateTimeZone(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation)
		{
			return null;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x9DDFE0", Offset = "0x9DD3E0", VA = "0x109DDFE0")]
		internal static TimeZoneInfo GetLocalTimeZoneInfoWinRTFallback()
		{
			return null;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x9DE170", Offset = "0x9DD570", VA = "0x109DE170")]
		internal static string GetLocalTimeZoneKeyNameWin32Fallback()
		{
			return null;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x9DD060", Offset = "0x9DC460", VA = "0x109DD060")]
		internal static TimeZoneInfo FindSystemTimeZoneByIdWinRTFallback(string id)
		{
			return null;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0x9DEC80", Offset = "0x9DE080", VA = "0x109DEC80")]
		internal static List<TimeZoneInfo> GetSystemTimeZonesWinRTFallback()
		{
			return null;
		}

		/// <summary>Gets the time difference between the current time zone's standard time and Coordinated Universal Time (UTC).</summary>
		/// <returns>An object that indicates the time difference between the current time zone's standard time and Coordinated Universal Time (UTC).</returns>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0000A938 File Offset: 0x00008B38
		[Token(Token = "0x170000F5")]
		public TimeSpan BaseUtcOffset
		{
			[Token(Token = "0x6000C11")]
			[Address(RVA = "0x605D70", Offset = "0x605170", VA = "0x10605D70")]
			get
			{
				return default(TimeSpan);
			}
		}

		/// <summary>Gets the general display name that represents the time zone.</summary>
		/// <returns>The time zone's general display name.</returns>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000F6")]
		public string DisplayName
		{
			[Token(Token = "0x6000C12")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the time zone identifier.</summary>
		/// <returns>The time zone identifier.</returns>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000F7")]
		public string Id
		{
			[Token(Token = "0x6000C13")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.TimeZoneInfo" /> object that represents the local time zone.</summary>
		/// <returns>An object that represents the local time zone.</returns>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000F8")]
		public static TimeZoneInfo Local
		{
			[Token(Token = "0x6000C14")]
			[Address(RVA = "0x9E3900", Offset = "0x9E2D00", VA = "0x109E3900")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C15 RID: 3093
		[Token(Token = "0x6000C15")]
		[Address(RVA = "0x9E3DF0", Offset = "0x9E31F0", VA = "0x109E3DF0")]
		private static extern int readlink(string path, byte[] buffer, int buflen);

		// Token: 0x06000C16 RID: 3094 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C16")]
		[Address(RVA = "0x9E3C00", Offset = "0x9E3000", VA = "0x109E3C00")]
		private static string readlink(string path)
		{
			return null;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0000A950 File Offset: 0x00008B50
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0x9E2290", Offset = "0x9E1690", VA = "0x109E2290")]
		private static bool TryGetNameFromPath(string path, out string name)
		{
			return default(bool);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C18")]
		[Address(RVA = "0x9DC690", Offset = "0x9DBA90", VA = "0x109DC690")]
		private static TimeZoneInfo CreateLocal()
		{
			return null;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C19")]
		[Address(RVA = "0x9DCFC0", Offset = "0x9DC3C0", VA = "0x109DCFC0")]
		private static TimeZoneInfo FindSystemTimeZoneByIdCore(string id)
		{
			return null;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C1A")]
		[Address(RVA = "0x9DE320", Offset = "0x9DD720", VA = "0x109DE320")]
		private static void GetSystemTimeZonesCore(List<TimeZoneInfo> systemTimeZones)
		{
		}

		/// <summary>Gets a value indicating whether the time zone has any daylight saving time rules.</summary>
		/// <returns>
		///   <see langword="true" /> if the time zone supports daylight saving time; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0000A968 File Offset: 0x00008B68
		[Token(Token = "0x170000F9")]
		public bool SupportsDaylightSavingTime
		{
			[Token(Token = "0x6000C1B")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a <see cref="T:System.TimeZoneInfo" /> object that represents the Coordinated Universal Time (UTC) zone.</summary>
		/// <returns>An object that represents the Coordinated Universal Time (UTC) zone.</returns>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000FA")]
		public static TimeZoneInfo Utc
		{
			[Token(Token = "0x6000C1C")]
			[Address(RVA = "0x9E3B50", Offset = "0x9E2F50", VA = "0x109E3B50")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000FB")]
		private static string TimeZoneDirectory
		{
			[Token(Token = "0x6000C1D")]
			[Address(RVA = "0x9E3990", Offset = "0x9E2D90", VA = "0x109E3990")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x0000A980 File Offset: 0x00008B80
		[Token(Token = "0x170000FC")]
		private static bool IsWindows
		{
			[Token(Token = "0x6000C1E")]
			[Address(RVA = "0x9E3760", Offset = "0x9E2B60", VA = "0x109E3760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C1F")]
		[Address(RVA = "0x9E1A80", Offset = "0x9E0E80", VA = "0x109E1A80")]
		private static string TrimSpecial(string str)
		{
			return null;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000FD")]
		private static RegistryKey TimeZoneKey
		{
			[Token(Token = "0x6000C20")]
			[Address(RVA = "0x9E39E0", Offset = "0x9E2DE0", VA = "0x109E39E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000FE")]
		private static RegistryKey LocalZoneKey
		{
			[Token(Token = "0x6000C21")]
			[Address(RVA = "0x9E3790", Offset = "0x9E2B90", VA = "0x109E3790")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0000A998 File Offset: 0x00008B98
		[Token(Token = "0x6000C22")]
		[Address(RVA = "0x9E1B80", Offset = "0x9E0F80", VA = "0x109E1B80")]
		private static bool TryAddTicks(DateTime date, long ticks, out DateTime result, DateTimeKind kind = DateTimeKind.Unspecified)
		{
			return default(bool);
		}

		/// <summary>Converts a time from one time zone to another.</summary>
		/// <param name="dateTime">The date and time to convert.</param>
		/// <param name="sourceTimeZone">The time zone of <paramref name="dateTime" />.</param>
		/// <param name="destinationTimeZone">The time zone to convert <paramref name="dateTime" /> to.</param>
		/// <returns>The date and time in the destination time zone that corresponds to the <paramref name="dateTime" /> parameter in the source time zone.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.DateTime.Kind" /> property of the <paramref name="dateTime" /> parameter is <see cref="F:System.DateTimeKind.Local" />, but the <paramref name="sourceTimeZone" /> parameter does not equal <see cref="F:System.DateTimeKind.Local" />.  
		///  -or-  
		///  The <see cref="P:System.DateTime.Kind" /> property of the <paramref name="dateTime" /> parameter is <see cref="F:System.DateTimeKind.Utc" />, but the <paramref name="sourceTimeZone" /> parameter does not equal <see cref="P:System.TimeZoneInfo.Utc" />.  
		///  -or-  
		///  The <paramref name="dateTime" /> parameter is an invalid time (that is, it represents a time that does not exist because of a time zone's adjustment rules).</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="sourceTimeZone" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="destinationTimeZone" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000C23 RID: 3107 RVA: 0x0000A9B0 File Offset: 0x00008BB0
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x9DA840", Offset = "0x9D9C40", VA = "0x109DA840")]
		public static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone)
		{
			return default(DateTime);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0x9DA510", Offset = "0x9D9910", VA = "0x109DA510")]
		private DateTime ConvertTimeFromUtc(DateTime dateTime)
		{
			return default(DateTime);
		}

		/// <summary>Converts a Coordinated Universal Time (UTC) to the time in a specified time zone.</summary>
		/// <param name="dateTime">The Coordinated Universal Time (UTC).</param>
		/// <param name="destinationTimeZone">The time zone to convert <paramref name="dateTime" /> to.</param>
		/// <returns>The date and time in the destination time zone. Its <see cref="P:System.DateTime.Kind" /> property is <see cref="F:System.DateTimeKind.Utc" /> if <paramref name="destinationTimeZone" /> is <see cref="P:System.TimeZoneInfo.Utc" />; otherwise, its <see cref="P:System.DateTime.Kind" /> property is <see cref="F:System.DateTimeKind.Unspecified" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.DateTime.Kind" /> property of <paramref name="dateTime" /> is <see cref="F:System.DateTimeKind.Local" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="destinationTimeZone" /> is <see langword="null" />.</exception>
		// Token: 0x06000C25 RID: 3109 RVA: 0x0000A9E0 File Offset: 0x00008BE0
		[Token(Token = "0x6000C25")]
		[Address(RVA = "0x9DA4A0", Offset = "0x9D98A0", VA = "0x109DA4A0")]
		public static DateTime ConvertTimeFromUtc(DateTime dateTime, TimeZoneInfo destinationTimeZone)
		{
			return default(DateTime);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0000A9F8 File Offset: 0x00008BF8
		[Token(Token = "0x6000C26")]
		[Address(RVA = "0x9DA670", Offset = "0x9D9A70", VA = "0x109DA670")]
		internal static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			return default(DateTime);
		}

		/// <summary>Converts the time in a specified time zone to Coordinated Universal Time (UTC).</summary>
		/// <param name="dateTime">The date and time to convert.</param>
		/// <param name="sourceTimeZone">The time zone of <paramref name="dateTime" />.</param>
		/// <returns>The Coordinated Universal Time (UTC) that corresponds to the <paramref name="dateTime" /> parameter. The <see cref="T:System.DateTime" /> object's <see cref="P:System.DateTime.Kind" /> property is always set to <see cref="F:System.DateTimeKind.Utc" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dateTime" />.<see langword="Kind" /> is <see cref="F:System.DateTimeKind.Utc" /> and <paramref name="sourceTimeZone" /> does not equal <see cref="P:System.TimeZoneInfo.Utc" />.  
		/// -or-  
		/// <paramref name="dateTime" />.<see langword="Kind" /> is <see cref="F:System.DateTimeKind.Local" /> and <paramref name="sourceTimeZone" /> does not equal <see cref="P:System.TimeZoneInfo.Local" />.  
		/// -or-  
		/// <paramref name="sourceTimeZone" /><see langword=".IsInvalidDateTime(" /><paramref name="dateTime" /><see langword=")" /> returns <see langword="true" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceTimeZone" /> is <see langword="null" />.</exception>
		// Token: 0x06000C27 RID: 3111 RVA: 0x0000AA10 File Offset: 0x00008C10
		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x9DA820", Offset = "0x9D9C20", VA = "0x109DA820")]
		public static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone)
		{
			return default(DateTime);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0000AA28 File Offset: 0x00008C28
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x9DA690", Offset = "0x9D9A90", VA = "0x109DA690")]
		private static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfoOptions flags)
		{
			return default(DateTime);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0000AA40 File Offset: 0x00008C40
		[Token(Token = "0x6000C29")]
		[Address(RVA = "0x9DDA80", Offset = "0x9DCE80", VA = "0x109DDA80")]
		internal static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst)
		{
			return default(TimeSpan);
		}

		/// <summary>Creates a custom time zone with a specified identifier, an offset from Coordinated Universal Time (UTC), a display name, and a standard time display name.</summary>
		/// <param name="id">The time zone's identifier.</param>
		/// <param name="baseUtcOffset">An object that represents the time difference between this time zone and Coordinated Universal Time (UTC).</param>
		/// <param name="displayName">The display name of the new time zone.</param>
		/// <param name="standardDisplayName">The name of the new time zone's standard time.</param>
		/// <returns>The new time zone.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="id" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="id" /> parameter is an empty string ("").  
		///  -or-  
		///  The <paramref name="baseUtcOffset" /> parameter does not represent a whole number of minutes.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="baseUtcOffset" /> parameter is greater than 14 hours or less than -14 hours.</exception>
		// Token: 0x06000C2A RID: 3114 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C2A")]
		[Address(RVA = "0x9DB4D0", Offset = "0x9DA8D0", VA = "0x109DB4D0")]
		public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName)
		{
			return null;
		}

		/// <summary>Creates a custom time zone with a specified identifier, an offset from Coordinated Universal Time (UTC), a display name, a standard time name, a daylight saving time name, and daylight saving time rules.</summary>
		/// <param name="id">The time zone's identifier.</param>
		/// <param name="baseUtcOffset">An object that represents the time difference between this time zone and Coordinated Universal Time (UTC).</param>
		/// <param name="displayName">The display name of the new time zone.</param>
		/// <param name="standardDisplayName">The new time zone's standard time name.</param>
		/// <param name="daylightDisplayName">The daylight saving time name of the new time zone.</param>
		/// <param name="adjustmentRules">An array that augments the base UTC offset for a particular period.</param>
		/// <returns>A <see cref="T:System.TimeZoneInfo" /> object that represents the new time zone.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="id" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="id" /> parameter is an empty string ("").  
		///  -or-  
		///  The <paramref name="baseUtcOffset" /> parameter does not represent a whole number of minutes.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="baseUtcOffset" /> parameter is greater than 14 hours or less than -14 hours.</exception>
		/// <exception cref="T:System.InvalidTimeZoneException">The adjustment rules specified in the <paramref name="adjustmentRules" /> parameter overlap.  
		///  -or-  
		///  The adjustment rules specified in the <paramref name="adjustmentRules" /> parameter are not in chronological order.  
		///  -or-  
		///  One or more elements in <paramref name="adjustmentRules" /> are <see langword="null" />.  
		///  -or-  
		///  A date can have multiple adjustment rules applied to it.  
		///  -or-  
		///  The sum of the <paramref name="baseUtcOffset" /> parameter and the <see cref="P:System.TimeZoneInfo.AdjustmentRule.DaylightDelta" /> value of one or more objects in the <paramref name="adjustmentRules" /> array is greater than 14 hours or less than -14 hours.</exception>
		// Token: 0x06000C2B RID: 3115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C2B")]
		[Address(RVA = "0x9DB470", Offset = "0x9DA870", VA = "0x109DB470")]
		public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules)
		{
			return null;
		}

		/// <summary>Creates a custom time zone with a specified identifier, an offset from Coordinated Universal Time (UTC), a display name, a standard time name, a daylight saving time name, daylight saving time rules, and a value that indicates whether the returned object reflects daylight saving time information.</summary>
		/// <param name="id">The time zone's identifier.</param>
		/// <param name="baseUtcOffset">A <see cref="T:System.TimeSpan" /> object that represents the time difference between this time zone and Coordinated Universal Time (UTC).</param>
		/// <param name="displayName">The display name of the new time zone.</param>
		/// <param name="standardDisplayName">The standard time name of the new time zone.</param>
		/// <param name="daylightDisplayName">The daylight saving time name of the new time zone.</param>
		/// <param name="adjustmentRules">An array of <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> objects that augment the base UTC offset for a particular period.</param>
		/// <param name="disableDaylightSavingTime">
		///   <see langword="true" /> to discard any daylight saving time-related information present in <paramref name="adjustmentRules" /> with the new object; otherwise, <see langword="false" />.</param>
		/// <returns>The new time zone. If the <paramref name="disableDaylightSavingTime" /> parameter is <see langword="true" />, the returned object has no daylight saving time data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="id" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="id" /> parameter is an empty string ("").  
		///  -or-  
		///  The <paramref name="baseUtcOffset" /> parameter does not represent a whole number of minutes.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="baseUtcOffset" /> parameter is greater than 14 hours or less than -14 hours.</exception>
		/// <exception cref="T:System.InvalidTimeZoneException">The adjustment rules specified in the <paramref name="adjustmentRules" /> parameter overlap.  
		///  -or-  
		///  The adjustment rules specified in the <paramref name="adjustmentRules" /> parameter are not in chronological order.  
		///  -or-  
		///  One or more elements in <paramref name="adjustmentRules" /> are <see langword="null" />.  
		///  -or-  
		///  A date can have multiple adjustment rules applied to it.  
		///  -or-  
		///  The sum of the <paramref name="baseUtcOffset" /> parameter and the <see cref="P:System.TimeZoneInfo.AdjustmentRule.DaylightDelta" /> value of one or more objects in the <paramref name="adjustmentRules" /> array is greater than 14 hours or less than -14 hours.</exception>
		// Token: 0x06000C2C RID: 3116 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C2C")]
		[Address(RVA = "0x9DB410", Offset = "0x9DA810", VA = "0x109DB410")]
		public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
		{
			return null;
		}

		/// <summary>Determines whether the current <see cref="T:System.TimeZoneInfo" /> object and another object are equal.</summary>
		/// <param name="obj">A second object to compare with the current object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.TimeZoneInfo" /> object that is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C2D RID: 3117 RVA: 0x0000AA58 File Offset: 0x00008C58
		[Token(Token = "0x6000C2D")]
		[Address(RVA = "0x9DCDA0", Offset = "0x9DC1A0", VA = "0x109DCDA0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.TimeZoneInfo" /> object and another <see cref="T:System.TimeZoneInfo" /> object are equal.</summary>
		/// <param name="other">A second object to compare with the current object.</param>
		/// <returns>
		///   <see langword="true" /> if the two <see cref="T:System.TimeZoneInfo" /> objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C2E RID: 3118 RVA: 0x0000AA70 File Offset: 0x00008C70
		[Token(Token = "0x6000C2E")]
		[Address(RVA = "0x9DCE10", Offset = "0x9DC210", VA = "0x109DCE10", Slot = "4")]
		public bool Equals(TimeZoneInfo other)
		{
			return default(bool);
		}

		/// <summary>Instantiates a new <see cref="T:System.TimeZoneInfo" /> object based on its identifier.</summary>
		/// <param name="id">The time zone identifier, which corresponds to the <see cref="P:System.TimeZoneInfo.Id" /> property.</param>
		/// <returns>An object whose identifier is the value of the <paramref name="id" /> parameter.</returns>
		/// <exception cref="T:System.OutOfMemoryException">The system does not have enough memory to hold information about the time zone.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="id" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.TimeZoneNotFoundException">The time zone identifier specified by <paramref name="id" /> was not found. This means that a time zone identifier whose name matches <paramref name="id" /> does not exist, or that the identifier exists but does not contain any time zone data.</exception>
		/// <exception cref="T:System.Security.SecurityException">The process does not have the permissions required to read from the registry key that contains the time zone information.</exception>
		/// <exception cref="T:System.InvalidTimeZoneException">The time zone identifier was found, but the registry data is corrupted.</exception>
		// Token: 0x06000C2F RID: 3119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C2F")]
		[Address(RVA = "0x9DD320", Offset = "0x9DC720", VA = "0x109DD320")]
		public static TimeZoneInfo FindSystemTimeZoneById(string id)
		{
			return null;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C30")]
		[Address(RVA = "0x9DCE50", Offset = "0x9DC250", VA = "0x109DCE50")]
		private static TimeZoneInfo FindSystemTimeZoneByFileName(string id, string filepath)
		{
			return null;
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C31")]
		[Address(RVA = "0x9DD4F0", Offset = "0x9DC8F0", VA = "0x109DD4F0")]
		private static TimeZoneInfo FromRegistryKey(string id, RegistryKey key)
		{
			return null;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C32")]
		[Address(RVA = "0x9E0250", Offset = "0x9DF650", VA = "0x109E0250")]
		private static void ParseRegTzi(List<TimeZoneInfo.AdjustmentRule> adjustmentRules, int start_year, int end_year, byte[] buffer)
		{
		}

		/// <summary>Retrieves an array of <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> objects that apply to the current <see cref="T:System.TimeZoneInfo" /> object.</summary>
		/// <returns>An array of objects for this time zone.</returns>
		/// <exception cref="T:System.OutOfMemoryException">The system does not have enough memory to make an in-memory copy of the adjustment rules.</exception>
		// Token: 0x06000C33 RID: 3123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C33")]
		[Address(RVA = "0x9DD820", Offset = "0x9DCC20", VA = "0x109DD820")]
		public TimeZoneInfo.AdjustmentRule[] GetAdjustmentRules()
		{
			return null;
		}

		/// <summary>Serves as a hash function for hashing algorithms and data structures such as hash tables.</summary>
		/// <returns>A 32-bit signed integer that serves as the hash code for this <see cref="T:System.TimeZoneInfo" /> object.</returns>
		// Token: 0x06000C34 RID: 3124 RVA: 0x0000AA88 File Offset: 0x00008C88
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x9DDEE0", Offset = "0x9DD2E0", VA = "0x109DDEE0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the current <see cref="T:System.TimeZoneInfo" /> object.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="context">The destination for this serialization (see <see cref="T:System.Runtime.Serialization.StreamingContext" />).</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000C35 RID: 3125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C35")]
		[Address(RVA = "0x9E1690", Offset = "0x9E0A90", VA = "0x109E1690", Slot = "5")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a sorted collection of all the time zones about which information is available on the local system.</summary>
		/// <returns>A read-only collection of <see cref="T:System.TimeZoneInfo" /> objects.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to store all time zone information.</exception>
		/// <exception cref="T:System.Security.SecurityException">The user does not have permission to read from the registry keys that contain time zone information.</exception>
		// Token: 0x06000C36 RID: 3126 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C36")]
		[Address(RVA = "0x9DEEB0", Offset = "0x9DE2B0", VA = "0x109DEEB0")]
		public static ReadOnlyCollection<TimeZoneInfo> GetSystemTimeZones()
		{
			return null;
		}

		/// <summary>Calculates the offset or difference between the time in this time zone and Coordinated Universal Time (UTC) for a particular date and time.</summary>
		/// <param name="dateTime">The date and time to determine the offset for.</param>
		/// <returns>An object that indicates the time difference between the two time zones.</returns>
		// Token: 0x06000C37 RID: 3127 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		[Token(Token = "0x6000C37")]
		[Address(RVA = "0x9DF4F0", Offset = "0x9DE8F0", VA = "0x109DF4F0")]
		public TimeSpan GetUtcOffset(DateTime dateTime)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0000AAB8 File Offset: 0x00008CB8
		[Token(Token = "0x6000C38")]
		[Address(RVA = "0x9DF520", Offset = "0x9DE920", VA = "0x109DF520")]
		private TimeSpan GetUtcOffset(DateTime dateTime, out bool isDST, bool forOffset = false)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		[Token(Token = "0x6000C39")]
		[Address(RVA = "0x9DF270", Offset = "0x9DE670", VA = "0x109DF270")]
		private static TimeSpan GetUtcOffsetHelper(DateTime dateTime, TimeZoneInfo tz, out bool isDST, bool forOffset = false)
		{
			return default(TimeSpan);
		}

		/// <summary>Indicates whether the current object and another <see cref="T:System.TimeZoneInfo" /> object have the same adjustment rules.</summary>
		/// <param name="other">A second object to compare with the current <see cref="T:System.TimeZoneInfo" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the two time zones have identical adjustment rules and an identical base offset; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="other" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000C3A RID: 3130 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		[Token(Token = "0x6000C3A")]
		[Address(RVA = "0x9DF600", Offset = "0x9DEA00", VA = "0x109DF600")]
		public bool HasSameRules(TimeZoneInfo other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a particular date and time in a particular time zone is ambiguous and can be mapped to two or more Coordinated Universal Time (UTC) times.</summary>
		/// <param name="dateTime">A date and time value.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="dateTime" /> parameter is ambiguous; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.DateTime.Kind" /> property of the <paramref name="dateTime" /> value is <see cref="F:System.DateTimeKind.Local" /> and <paramref name="dateTime" /> is an invalid time.</exception>
		// Token: 0x06000C3B RID: 3131 RVA: 0x0000AB00 File Offset: 0x00008D00
		[Token(Token = "0x6000C3B")]
		[Address(RVA = "0x9DFAC0", Offset = "0x9DEEC0", VA = "0x109DFAC0")]
		public bool IsAmbiguousTime(DateTime dateTime)
		{
			return default(bool);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0000AB18 File Offset: 0x00008D18
		[Token(Token = "0x6000C3C")]
		[Address(RVA = "0x9DF930", Offset = "0x9DED30", VA = "0x109DF930")]
		private bool IsAmbiguousLocalDstFromUtc(DateTime dateTime)
		{
			return default(bool);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0000AB30 File Offset: 0x00008D30
		[Token(Token = "0x6000C3D")]
		[Address(RVA = "0x9DFEA0", Offset = "0x9DF2A0", VA = "0x109DFEA0")]
		private bool IsInDST(TimeZoneInfo.AdjustmentRule rule, DateTime dateTime)
		{
			return default(bool);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0000AB48 File Offset: 0x00008D48
		[Token(Token = "0x6000C3E")]
		[Address(RVA = "0x9DFCD0", Offset = "0x9DF0D0", VA = "0x109DFCD0")]
		private bool IsInDSTForYear(TimeZoneInfo.AdjustmentRule rule, DateTime dateTime, int year)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a particular date and time is invalid.</summary>
		/// <param name="dateTime">A date and time value.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="dateTime" /> is invalid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C3F RID: 3135 RVA: 0x0000AB60 File Offset: 0x00008D60
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0x9DFF60", Offset = "0x9DF360", VA = "0x109DFF60")]
		public bool IsInvalidTime(DateTime dateTime)
		{
			return default(bool);
		}

		/// <summary>Runs when the deserialization of an object has been completed.</summary>
		/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.TimeZoneInfo" /> object contains invalid or corrupted data.</exception>
		// Token: 0x06000C40 RID: 3136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C40")]
		[Address(RVA = "0x9E15A0", Offset = "0x9E09A0", VA = "0x109E15A0", Slot = "6")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C41")]
		[Address(RVA = "0x9E2B90", Offset = "0x9E1F90", VA = "0x109E2B90")]
		private static void Validate(string id, TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule[] adjustmentRules)
		{
		}

		/// <summary>Returns the current <see cref="T:System.TimeZoneInfo" /> object's display name.</summary>
		/// <returns>The value of the <see cref="P:System.TimeZoneInfo.DisplayName" /> property of the current <see cref="T:System.TimeZoneInfo" /> object.</returns>
		// Token: 0x06000C42 RID: 3138 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C42")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C43")]
		[Address(RVA = "0x9E3000", Offset = "0x9E2400", VA = "0x109E3000")]
		private TimeZoneInfo(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0x9E3270", Offset = "0x9E2670", VA = "0x109E3270")]
		private TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
		{
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0x9DD8A0", Offset = "0x9DCCA0", VA = "0x109DD8A0")]
		private TimeZoneInfo.AdjustmentRule GetApplicableRule(DateTime dateTime)
		{
			return null;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0000AB78 File Offset: 0x00008D78
		[Token(Token = "0x6000C46")]
		[Address(RVA = "0x9E24C0", Offset = "0x9E18C0", VA = "0x109E24C0")]
		private bool TryGetTransitionOffset(DateTime dateTime, out TimeSpan offset, out bool isDst, bool forOffset = false)
		{
			return default(bool);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0000AB90 File Offset: 0x00008D90
		[Token(Token = "0x6000C47")]
		[Address(RVA = "0x9E1790", Offset = "0x9E0B90", VA = "0x109E1790")]
		private static DateTime TransitionPoint(TimeZoneInfo.TransitionTime transition, int year)
		{
			return default(DateTime);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C48")]
		[Address(RVA = "0x9E2A60", Offset = "0x9E1E60", VA = "0x109E2A60")]
		private static TimeZoneInfo.AdjustmentRule[] ValidateRules(List<TimeZoneInfo.AdjustmentRule> adjustmentRules)
		{
			return null;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C49")]
		[Address(RVA = "0x9DA260", Offset = "0x9D9660", VA = "0x109DA260")]
		private static TimeZoneInfo BuildFromStream(string id, Stream stream)
		{
			return null;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0x9E29A0", Offset = "0x9E1DA0", VA = "0x109E29A0")]
		private static bool ValidTZFile(byte[] buffer, int length)
		{
			return default(bool);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0000ABC0 File Offset: 0x00008DC0
		[Token(Token = "0x6000C4B")]
		[Address(RVA = "0x9E1560", Offset = "0x9E0960", VA = "0x109E1560")]
		private static int SwapInt32(int i)
		{
			return 0;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		[Token(Token = "0x6000C4C")]
		[Address(RVA = "0x9E14D0", Offset = "0x9E08D0", VA = "0x109E14D0")]
		private static int ReadBigEndianInt32(byte[] buffer, int start)
		{
			return 0;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C4D")]
		[Address(RVA = "0x9E0550", Offset = "0x9DF950", VA = "0x109E0550")]
		private static TimeZoneInfo ParseTZBuffer(string id, byte[] buffer, int length)
		{
			return null;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C4E")]
		[Address(RVA = "0x9E00D0", Offset = "0x9DF4D0", VA = "0x109E00D0")]
		private static Dictionary<int, string> ParseAbbreviations(byte[] buffer, int index, int count)
		{
			return null;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x9E1210", Offset = "0x9E0610", VA = "0x109E1210")]
		private static Dictionary<int, TimeType> ParseTimesTypes(byte[] buffer, int index, int count, Dictionary<int, string> abbreviations)
		{
			return null;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C50")]
		[Address(RVA = "0x9E1380", Offset = "0x9E0780", VA = "0x109E1380")]
		private static List<KeyValuePair<DateTime, TimeType>> ParseTransitions(byte[] buffer, int index, int count, Dictionary<int, TimeType> time_types)
		{
			return null;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0000ABF0 File Offset: 0x00008DF0
		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x9DCC80", Offset = "0x9DC080", VA = "0x109DCC80")]
		private static DateTime DateTimeFromUnixTime(long unix_time)
		{
			return default(DateTime);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0000AC08 File Offset: 0x00008E08
		[Token(Token = "0x6000C52")]
		[Address(RVA = "0x9DE2E0", Offset = "0x9DD6E0", VA = "0x109DE2E0")]
		internal static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0000AC20 File Offset: 0x00008E20
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0x9DF4F0", Offset = "0x9DE8F0", VA = "0x109DF4F0")]
		internal TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0000AC38 File Offset: 0x00008E38
		[Token(Token = "0x6000C54")]
		[Address(RVA = "0x9DF0A0", Offset = "0x9DE4A0", VA = "0x109DF0A0")]
		internal static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C55")]
		[Address(RVA = "0x9E3730", Offset = "0x9E2B30", VA = "0x109E3730")]
		internal TimeZoneInfo()
		{
		}

		// Token: 0x0400050B RID: 1291
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400050B")]
		private TimeSpan baseUtcOffset;

		// Token: 0x0400050C RID: 1292
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400050C")]
		private string daylightDisplayName;

		// Token: 0x0400050D RID: 1293
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400050D")]
		private string displayName;

		// Token: 0x0400050E RID: 1294
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400050E")]
		private string id;

		// Token: 0x0400050F RID: 1295
		[Token(Token = "0x400050F")]
		private static TimeZoneInfo local;

		// Token: 0x04000510 RID: 1296
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000510")]
		private List<KeyValuePair<DateTime, TimeType>> transitions;

		// Token: 0x04000511 RID: 1297
		[Token(Token = "0x4000511")]
		private static bool readlinkNotFound;

		// Token: 0x04000512 RID: 1298
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000512")]
		private string standardDisplayName;

		// Token: 0x04000513 RID: 1299
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000513")]
		private bool supportsDaylightSavingTime;

		// Token: 0x04000514 RID: 1300
		[Token(Token = "0x4000514")]
		private static TimeZoneInfo utc;

		// Token: 0x04000515 RID: 1301
		[Token(Token = "0x4000515")]
		private static string timeZoneDirectory;

		// Token: 0x04000516 RID: 1302
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000516")]
		private TimeZoneInfo.AdjustmentRule[] adjustmentRules;

		// Token: 0x04000517 RID: 1303
		[Token(Token = "0x4000517")]
		private static RegistryKey timeZoneKey;

		// Token: 0x04000518 RID: 1304
		[Token(Token = "0x4000518")]
		private static RegistryKey localZoneKey;

		// Token: 0x04000519 RID: 1305
		[Token(Token = "0x4000519")]
		private static ReadOnlyCollection<TimeZoneInfo> systemTimeZones;

		/// <summary>Provides information about a time zone adjustment, such as the transition to and from daylight saving time.</summary>
		// Token: 0x0200013F RID: 319
		[Token(Token = "0x200013F")]
		[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
		[Serializable]
		public sealed class AdjustmentRule : IEquatable<TimeZoneInfo.AdjustmentRule>, ISerializable, IDeserializationCallback
		{
			/// <summary>Gets the date when the adjustment rule takes effect.</summary>
			/// <returns>A <see cref="T:System.DateTime" /> value that indicates when the adjustment rule takes effect.</returns>
			// Token: 0x170000FF RID: 255
			// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0000AC50 File Offset: 0x00008E50
			[Token(Token = "0x170000FF")]
			public DateTime DateStart
			{
				[Token(Token = "0x6000C56")]
				[Address(RVA = "0x605D70", Offset = "0x605170", VA = "0x10605D70")]
				get
				{
					return default(DateTime);
				}
			}

			/// <summary>Gets the date when the adjustment rule ceases to be in effect.</summary>
			/// <returns>A <see cref="T:System.DateTime" /> value that indicates the end date of the adjustment rule.</returns>
			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0000AC68 File Offset: 0x00008E68
			[Token(Token = "0x17000100")]
			public DateTime DateEnd
			{
				[Token(Token = "0x6000C57")]
				[Address(RVA = "0x6C9380", Offset = "0x6C8780", VA = "0x106C9380")]
				get
				{
					return default(DateTime);
				}
			}

			/// <summary>Gets the amount of time that is required to form the time zone's daylight saving time. This amount of time is added to the time zone's offset from Coordinated Universal Time (UTC).</summary>
			/// <returns>A <see cref="T:System.TimeSpan" /> object that indicates the amount of time to add to the standard time changes as a result of the adjustment rule.</returns>
			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0000AC80 File Offset: 0x00008E80
			[Token(Token = "0x17000101")]
			public TimeSpan DaylightDelta
			{
				[Token(Token = "0x6000C58")]
				[Address(RVA = "0x546610", Offset = "0x545A10", VA = "0x10546610")]
				get
				{
					return default(TimeSpan);
				}
			}

			/// <summary>Gets information about the annual transition from standard time to daylight saving time.</summary>
			/// <returns>A <see cref="T:System.TimeZoneInfo.TransitionTime" /> object that defines the annual transition from a time zone's standard time to daylight saving time.</returns>
			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0000AC98 File Offset: 0x00008E98
			[Token(Token = "0x17000102")]
			public TimeZoneInfo.TransitionTime DaylightTransitionStart
			{
				[Token(Token = "0x6000C59")]
				[Address(RVA = "0x9D4000", Offset = "0x9D3400", VA = "0x109D4000")]
				get
				{
					return default(TimeZoneInfo.TransitionTime);
				}
			}

			/// <summary>Gets information about the annual transition from daylight saving time back to standard time.</summary>
			/// <returns>A <see cref="T:System.TimeZoneInfo.TransitionTime" /> object that defines the annual transition from daylight saving time back to the time zone's standard time.</returns>
			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0000ACB0 File Offset: 0x00008EB0
			[Token(Token = "0x17000103")]
			public TimeZoneInfo.TransitionTime DaylightTransitionEnd
			{
				[Token(Token = "0x6000C5A")]
				[Address(RVA = "0x9D3FE0", Offset = "0x9D33E0", VA = "0x109D3FE0")]
				get
				{
					return default(TimeZoneInfo.TransitionTime);
				}
			}

			/// <summary>Determines whether the current <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> object is equal to a second <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> object.</summary>
			/// <param name="other">The object to compare with the current object.</param>
			/// <returns>
			///   <see langword="true" /> if both <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> objects have equal values; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000C5B RID: 3163 RVA: 0x0000ACC8 File Offset: 0x00008EC8
			[Token(Token = "0x6000C5B")]
			[Address(RVA = "0x9D3600", Offset = "0x9D2A00", VA = "0x109D3600", Slot = "4")]
			public bool Equals(TimeZoneInfo.AdjustmentRule other)
			{
				return default(bool);
			}

			/// <summary>Serves as a hash function for hashing algorithms and data structures such as hash tables.</summary>
			/// <returns>A 32-bit signed integer that serves as the hash code for the current <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> object.</returns>
			// Token: 0x06000C5C RID: 3164 RVA: 0x0000ACE0 File Offset: 0x00008EE0
			[Token(Token = "0x6000C5C")]
			[Address(RVA = "0x9D37C0", Offset = "0x9D2BC0", VA = "0x109D37C0", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x06000C5D RID: 3165 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C5D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			private AdjustmentRule()
			{
			}

			/// <summary>Creates a new adjustment rule for a particular time zone.</summary>
			/// <param name="dateStart">The effective date of the adjustment rule. If the value of the <paramref name="dateStart" /> parameter is <see langword="DateTime.MinValue.Date" />, this is the first adjustment rule in effect for a time zone.</param>
			/// <param name="dateEnd">The last date that the adjustment rule is in force. If the value of the <paramref name="dateEnd" /> parameter is <see langword="DateTime.MaxValue.Date" />, the adjustment rule has no end date.</param>
			/// <param name="daylightDelta">The time change that results from the adjustment. This value is added to the time zone's <see cref="P:System.TimeZoneInfo.BaseUtcOffset" /> property to obtain the correct daylight offset from Coordinated Universal Time (UTC). This value can range from -14 to 14.</param>
			/// <param name="daylightTransitionStart">An object that defines the start of daylight saving time.</param>
			/// <param name="daylightTransitionEnd">An object that defines the end of daylight saving time.</param>
			/// <returns>An object that represents the new adjustment rule.</returns>
			/// <exception cref="T:System.ArgumentException">The <see cref="P:System.DateTime.Kind" /> property of the <paramref name="dateStart" /> or <paramref name="dateEnd" /> parameter does not equal <see cref="F:System.DateTimeKind.Unspecified" />.  
			///  -or-  
			///  The <paramref name="daylightTransitionStart" /> parameter is equal to the <paramref name="daylightTransitionEnd" /> parameter.  
			///  -or-  
			///  The <paramref name="dateStart" /> or <paramref name="dateEnd" /> parameter includes a time of day value.</exception>
			/// <exception cref="T:System.ArgumentOutOfRangeException">
			///   <paramref name="dateEnd" /> is earlier than <paramref name="dateStart" />.  
			/// -or-  
			/// <paramref name="daylightDelta" /> is less than -14 or greater than 14.  
			/// -or-  
			/// The <see cref="P:System.TimeSpan.Milliseconds" /> property of the <paramref name="daylightDelta" /> parameter is not equal to 0.  
			/// -or-  
			/// The <see cref="P:System.TimeSpan.Ticks" /> property of the <paramref name="daylightDelta" /> parameter does not equal a whole number of seconds.</exception>
			// Token: 0x06000C5E RID: 3166 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000C5E")]
			[Address(RVA = "0x9D3480", Offset = "0x9D2880", VA = "0x109D3480")]
			public static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd)
			{
				return null;
			}

			// Token: 0x06000C5F RID: 3167 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000C5F")]
			[Address(RVA = "0x9D3590", Offset = "0x9D2990", VA = "0x109D3590")]
			internal static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta)
			{
				return null;
			}

			// Token: 0x06000C60 RID: 3168 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C60")]
			[Address(RVA = "0x9D3A60", Offset = "0x9D2E60", VA = "0x109D3A60")]
			private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd)
			{
			}

			/// <summary>Runs when the deserialization of a <see cref="T:System.TimeZoneInfo.AdjustmentRule" /> object is completed.</summary>
			/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
			// Token: 0x06000C61 RID: 3169 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C61")]
			[Address(RVA = "0x9D37E0", Offset = "0x9D2BE0", VA = "0x109D37E0", Slot = "6")]
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data that is required to serialize this object.</summary>
			/// <param name="info">The object to populate with data.</param>
			/// <param name="context">The destination for this serialization (see <see cref="T:System.Runtime.Serialization.StreamingContext" />).</param>
			// Token: 0x06000C62 RID: 3170 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C62")]
			[Address(RVA = "0x9D3910", Offset = "0x9D2D10", VA = "0x109D3910", Slot = "5")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x06000C63 RID: 3171 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C63")]
			[Address(RVA = "0x9D3D70", Offset = "0x9D3170", VA = "0x109D3D70")]
			private AdjustmentRule(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x0400051A RID: 1306
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400051A")]
			private DateTime m_dateStart;

			// Token: 0x0400051B RID: 1307
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400051B")]
			private DateTime m_dateEnd;

			// Token: 0x0400051C RID: 1308
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400051C")]
			private TimeSpan m_daylightDelta;

			// Token: 0x0400051D RID: 1309
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400051D")]
			private TimeZoneInfo.TransitionTime m_daylightTransitionStart;

			// Token: 0x0400051E RID: 1310
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x400051E")]
			private TimeZoneInfo.TransitionTime m_daylightTransitionEnd;

			// Token: 0x0400051F RID: 1311
			[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
			[Token(Token = "0x400051F")]
			private TimeSpan m_baseUtcOffsetDelta;
		}

		/// <summary>Provides information about a specific time change, such as the change from daylight saving time to standard time or vice versa, in a particular time zone.</summary>
		// Token: 0x02000140 RID: 320
		[Token(Token = "0x2000140")]
		[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
		[Serializable]
		public struct TransitionTime : IEquatable<TimeZoneInfo.TransitionTime>, ISerializable, IDeserializationCallback
		{
			/// <summary>Gets the hour, minute, and second at which the time change occurs.</summary>
			/// <returns>The time of day at which the time change occurs.</returns>
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0000ACF8 File Offset: 0x00008EF8
			[Token(Token = "0x17000104")]
			public DateTime TimeOfDay
			{
				[Token(Token = "0x6000C64")]
				[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310")]
				get
				{
					return default(DateTime);
				}
			}

			/// <summary>Gets the month in which the time change occurs.</summary>
			/// <returns>The month in which the time change occurs.</returns>
			// Token: 0x17000105 RID: 261
			// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0000AD10 File Offset: 0x00008F10
			[Token(Token = "0x17000105")]
			public int Month
			{
				[Token(Token = "0x6000C65")]
				[Address(RVA = "0x517900", Offset = "0x516D00", VA = "0x10517900")]
				get
				{
					return 0;
				}
			}

			/// <summary>Gets the week of the month in which a time change occurs.</summary>
			/// <returns>The week of the month in which the time change occurs.</returns>
			// Token: 0x17000106 RID: 262
			// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0000AD28 File Offset: 0x00008F28
			[Token(Token = "0x17000106")]
			public int Week
			{
				[Token(Token = "0x6000C66")]
				[Address(RVA = "0x5178F0", Offset = "0x516CF0", VA = "0x105178F0")]
				get
				{
					return 0;
				}
			}

			/// <summary>Gets the day on which the time change occurs.</summary>
			/// <returns>The day on which the time change occurs.</returns>
			// Token: 0x17000107 RID: 263
			// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0000AD40 File Offset: 0x00008F40
			[Token(Token = "0x17000107")]
			public int Day
			{
				[Token(Token = "0x6000C67")]
				[Address(RVA = "0x517890", Offset = "0x516C90", VA = "0x10517890")]
				get
				{
					return 0;
				}
			}

			/// <summary>Gets the day of the week on which the time change occurs.</summary>
			/// <returns>The day of the week on which the time change occurs.</returns>
			// Token: 0x17000108 RID: 264
			// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0000AD58 File Offset: 0x00008F58
			[Token(Token = "0x17000108")]
			public DayOfWeek DayOfWeek
			{
				[Token(Token = "0x6000C68")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return DayOfWeek.Sunday;
				}
			}

			/// <summary>Gets a value indicating whether the time change occurs at a fixed date and time (such as November 1) or a floating date and time (such as the last Sunday of October).</summary>
			/// <returns>
			///   <see langword="true" /> if the time change rule is fixed-date; <see langword="false" /> if the time change rule is floating-date.</returns>
			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0000AD70 File Offset: 0x00008F70
			[Token(Token = "0x17000109")]
			public bool IsFixedDateRule
			{
				[Token(Token = "0x6000C69")]
				[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
				get
				{
					return default(bool);
				}
			}

			/// <summary>Determines whether an object has identical values to the current <see cref="T:System.TimeZoneInfo.TransitionTime" /> object.</summary>
			/// <param name="obj">An object to compare with the current <see cref="T:System.TimeZoneInfo.TransitionTime" /> object.</param>
			/// <returns>
			///   <see langword="true" /> if the two objects are equal; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000C6A RID: 3178 RVA: 0x0000AD88 File Offset: 0x00008F88
			[Token(Token = "0x6000C6A")]
			[Address(RVA = "0x9E4970", Offset = "0x9E3D70", VA = "0x109E4970", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default(bool);
			}

			/// <summary>Determines whether two specified <see cref="T:System.TimeZoneInfo.TransitionTime" /> objects are not equal.</summary>
			/// <param name="t1">The first object to compare.</param>
			/// <param name="t2">The second object to compare.</param>
			/// <returns>
			///   <see langword="true" /> if <paramref name="t1" /> and <paramref name="t2" /> have any different member values; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000C6B RID: 3179 RVA: 0x0000ADA0 File Offset: 0x00008FA0
			[Token(Token = "0x6000C6B")]
			[Address(RVA = "0x9E5050", Offset = "0x9E4450", VA = "0x109E5050")]
			public static bool operator !=(TimeZoneInfo.TransitionTime t1, TimeZoneInfo.TransitionTime t2)
			{
				return default(bool);
			}

			/// <summary>Determines whether the current <see cref="T:System.TimeZoneInfo.TransitionTime" /> object has identical values to a second <see cref="T:System.TimeZoneInfo.TransitionTime" /> object.</summary>
			/// <param name="other">An object to compare to the current instance.</param>
			/// <returns>
			///   <see langword="true" /> if the two objects have identical property values; otherwise, <see langword="false" />.</returns>
			// Token: 0x06000C6C RID: 3180 RVA: 0x0000ADB8 File Offset: 0x00008FB8
			[Token(Token = "0x6000C6C")]
			[Address(RVA = "0x9E48C0", Offset = "0x9E3CC0", VA = "0x109E48C0", Slot = "4")]
			public bool Equals(TimeZoneInfo.TransitionTime other)
			{
				return default(bool);
			}

			/// <summary>Serves as a hash function for hashing algorithms and data structures such as hash tables.</summary>
			/// <returns>A 32-bit signed integer that serves as the hash code for this <see cref="T:System.TimeZoneInfo.TransitionTime" /> object.</returns>
			// Token: 0x06000C6D RID: 3181 RVA: 0x0000ADD0 File Offset: 0x00008FD0
			[Token(Token = "0x6000C6D")]
			[Address(RVA = "0x9E49F0", Offset = "0x9E3DF0", VA = "0x109E49F0", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			/// <summary>Defines a time change that uses a fixed-date rule (that is, a time change that occurs on a specific day of a specific month).</summary>
			/// <param name="timeOfDay">The time at which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.TimeOfDay" /> property.</param>
			/// <param name="month">The month in which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.Month" /> property.</param>
			/// <param name="day">The day of the month on which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.Day" /> property.</param>
			/// <returns>Data about the time change.</returns>
			/// <exception cref="T:System.ArgumentException">The <paramref name="timeOfDay" /> parameter has a non-default date component.  
			///  -or-  
			///  The <paramref name="timeOfDay" /> parameter's <see cref="P:System.DateTime.Kind" /> property is not <see cref="F:System.DateTimeKind.Unspecified" />.  
			///  -or-  
			///  The <paramref name="timeOfDay" /> parameter does not represent a whole number of milliseconds.</exception>
			/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="month" /> parameter is less than 1 or greater than 12.  
			///  -or-  
			///  The <paramref name="day" /> parameter is less than 1 or greater than 31.</exception>
			// Token: 0x06000C6E RID: 3182 RVA: 0x0000ADE8 File Offset: 0x00008FE8
			[Token(Token = "0x6000C6E")]
			[Address(RVA = "0x9E4780", Offset = "0x9E3B80", VA = "0x109E4780")]
			public static TimeZoneInfo.TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day)
			{
				return default(TimeZoneInfo.TransitionTime);
			}

			/// <summary>Defines a time change that uses a floating-date rule (that is, a time change that occurs on a specific day of a specific week of a specific month).</summary>
			/// <param name="timeOfDay">The time at which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.TimeOfDay" /> property.</param>
			/// <param name="month">The month in which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.Month" /> property.</param>
			/// <param name="week">The week of the month in which the time change occurs. Its value can range from 1 to 5, with 5 representing the last week of the month. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.Week" /> property.</param>
			/// <param name="dayOfWeek">The day of the week on which the time change occurs. This parameter corresponds to the <see cref="P:System.TimeZoneInfo.TransitionTime.DayOfWeek" /> property.</param>
			/// <returns>Data about the time change.</returns>
			/// <exception cref="T:System.ArgumentException">The <paramref name="timeOfDay" /> parameter has a non-default date component.  
			///  -or-  
			///  The <paramref name="timeOfDay" /> parameter does not represent a whole number of milliseconds.  
			///  -or-  
			///  The <paramref name="timeOfDay" /> parameter's <see cref="P:System.DateTime.Kind" /> property is not <see cref="F:System.DateTimeKind.Unspecified" />.</exception>
			/// <exception cref="T:System.ArgumentOutOfRangeException">
			///   <paramref name="month" /> is less than 1 or greater than 12.  
			/// -or-  
			/// <paramref name="week" /> is less than 1 or greater than 5.  
			/// -or-  
			/// The <paramref name="dayOfWeek" /> parameter is not a member of the <see cref="T:System.DayOfWeek" /> enumeration.</exception>
			// Token: 0x06000C6F RID: 3183 RVA: 0x0000AE00 File Offset: 0x00009000
			[Token(Token = "0x6000C6F")]
			[Address(RVA = "0x9E47F0", Offset = "0x9E3BF0", VA = "0x109E47F0")]
			public static TimeZoneInfo.TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek)
			{
				return default(TimeZoneInfo.TransitionTime);
			}

			// Token: 0x06000C70 RID: 3184 RVA: 0x0000AE18 File Offset: 0x00009018
			[Token(Token = "0x6000C70")]
			[Address(RVA = "0x9E4850", Offset = "0x9E3C50", VA = "0x109E4850")]
			private static TimeZoneInfo.TransitionTime CreateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule)
			{
				return default(TimeZoneInfo.TransitionTime);
			}

			// Token: 0x06000C71 RID: 3185 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C71")]
			[Address(RVA = "0x9E4C10", Offset = "0x9E4010", VA = "0x109E4C10")]
			private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek)
			{
			}

			/// <summary>Runs when the deserialization of an object has been completed.</summary>
			/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
			// Token: 0x06000C72 RID: 3186 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C72")]
			[Address(RVA = "0x9E4A10", Offset = "0x9E3E10", VA = "0x109E4A10", Slot = "6")]
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data that is required to serialize this object.</summary>
			/// <param name="info">The object to populate with data.</param>
			/// <param name="context">The destination for this serialization (see <see cref="T:System.Runtime.Serialization.StreamingContext" />).</param>
			// Token: 0x06000C73 RID: 3187 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C73")]
			[Address(RVA = "0x9E4B20", Offset = "0x9E3F20", VA = "0x109E4B20", Slot = "5")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x06000C74 RID: 3188 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C74")]
			[Address(RVA = "0x9E4E20", Offset = "0x9E4220", VA = "0x109E4E20")]
			private TransitionTime(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x04000520 RID: 1312
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000520")]
			private DateTime m_timeOfDay;

			// Token: 0x04000521 RID: 1313
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000521")]
			private byte m_month;

			// Token: 0x04000522 RID: 1314
			[Cpp2IlInjected.FieldOffset(Offset = "0x9")]
			[Token(Token = "0x4000522")]
			private byte m_week;

			// Token: 0x04000523 RID: 1315
			[Cpp2IlInjected.FieldOffset(Offset = "0xA")]
			[Token(Token = "0x4000523")]
			private byte m_day;

			// Token: 0x04000524 RID: 1316
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000524")]
			private DayOfWeek m_dayOfWeek;

			// Token: 0x04000525 RID: 1317
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000525")]
			private bool m_isFixedDateRule;
		}

		// Token: 0x02000141 RID: 321
		[Token(Token = "0x2000141")]
		internal struct SYSTEMTIME
		{
			// Token: 0x04000526 RID: 1318
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000526")]
			internal ushort wYear;

			// Token: 0x04000527 RID: 1319
			[Cpp2IlInjected.FieldOffset(Offset = "0x2")]
			[Token(Token = "0x4000527")]
			internal ushort wMonth;

			// Token: 0x04000528 RID: 1320
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000528")]
			internal ushort wDayOfWeek;

			// Token: 0x04000529 RID: 1321
			[Cpp2IlInjected.FieldOffset(Offset = "0x6")]
			[Token(Token = "0x4000529")]
			internal ushort wDay;

			// Token: 0x0400052A RID: 1322
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400052A")]
			internal ushort wHour;

			// Token: 0x0400052B RID: 1323
			[Cpp2IlInjected.FieldOffset(Offset = "0xA")]
			[Token(Token = "0x400052B")]
			internal ushort wMinute;

			// Token: 0x0400052C RID: 1324
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400052C")]
			internal ushort wSecond;

			// Token: 0x0400052D RID: 1325
			[Cpp2IlInjected.FieldOffset(Offset = "0xE")]
			[Token(Token = "0x400052D")]
			internal ushort wMilliseconds;
		}

		// Token: 0x02000142 RID: 322
		[Token(Token = "0x2000142")]
		[StructLayout(0, CharSet = CharSet.Unicode)]
		internal struct TIME_ZONE_INFORMATION
		{
			// Token: 0x0400052E RID: 1326
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400052E")]
			internal int Bias;

			// Token: 0x0400052F RID: 1327
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400052F")]
			internal string StandardName;

			// Token: 0x04000530 RID: 1328
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000530")]
			internal TimeZoneInfo.SYSTEMTIME StandardDate;

			// Token: 0x04000531 RID: 1329
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000531")]
			internal int StandardBias;

			// Token: 0x04000532 RID: 1330
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000532")]
			internal string DaylightName;

			// Token: 0x04000533 RID: 1331
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000533")]
			internal TimeZoneInfo.SYSTEMTIME DaylightDate;

			// Token: 0x04000534 RID: 1332
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000534")]
			internal int DaylightBias;
		}

		// Token: 0x02000143 RID: 323
		[Token(Token = "0x2000143")]
		[StructLayout(0, CharSet = CharSet.Unicode)]
		internal struct DYNAMIC_TIME_ZONE_INFORMATION
		{
			// Token: 0x04000535 RID: 1333
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000535")]
			internal TimeZoneInfo.TIME_ZONE_INFORMATION TZI;

			// Token: 0x04000536 RID: 1334
			[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000536")]
			internal string TimeZoneKeyName;

			// Token: 0x04000537 RID: 1335
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000537")]
			internal byte DynamicDaylightTimeDisabled;
		}

		// Token: 0x02000144 RID: 324
		[Token(Token = "0x2000144")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000C75 RID: 3189 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000C75")]
			[Address(RVA = "0x9E8C10", Offset = "0x9E8010", VA = "0x109E8C10")]
			static <>c()
			{
			}

			// Token: 0x06000C76 RID: 3190 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C76")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000C77 RID: 3191 RVA: 0x0000AE30 File Offset: 0x00009030
			[Token(Token = "0x6000C77")]
			[Address(RVA = "0x9E8BA0", Offset = "0x9E7FA0", VA = "0x109E8BA0")]
			internal int <CreateLocalUnity>b__19_0(TimeZoneInfo.AdjustmentRule rule1, TimeZoneInfo.AdjustmentRule rule2)
			{
				return 0;
			}

			// Token: 0x04000538 RID: 1336
			[Token(Token = "0x4000538")]
			public static readonly TimeZoneInfo.<>c <>9;

			// Token: 0x04000539 RID: 1337
			[Token(Token = "0x4000539")]
			public static Comparison<TimeZoneInfo.AdjustmentRule> <>9__19_0;
		}
	}
}
