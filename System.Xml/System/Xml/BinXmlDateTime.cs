using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000027 RID: 39
	[Token(Token = "0x2000027")]
	internal abstract class BinXmlDateTime
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x6475F0", Offset = "0x6469F0", VA = "0x106475F0")]
		private static void Write2Dig(StringBuilder sb, int val)
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x6476E0", Offset = "0x646AE0", VA = "0x106476E0")]
		private static void Write4DigNeg(StringBuilder sb, int val)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x647650", Offset = "0x646A50", VA = "0x10647650")]
		private static void Write3Dec(StringBuilder sb, int val)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x6477E0", Offset = "0x646BE0", VA = "0x106477E0")]
		private static void WriteDate(StringBuilder sb, int yr, int mnth, int day)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x647D60", Offset = "0x647160", VA = "0x10647D60")]
		private static void WriteTime(StringBuilder sb, int hr, int min, int sec, int ms)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x6479B0", Offset = "0x646DB0", VA = "0x106479B0")]
		private static void WriteTimeFullPrecision(StringBuilder sb, int hr, int min, int sec, int fraction)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x647B90", Offset = "0x646F90", VA = "0x10647B90")]
		private static void WriteTimeZone(StringBuilder sb, TimeSpan zone)
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x647C40", Offset = "0x647040", VA = "0x10647C40")]
		private static void WriteTimeZone(StringBuilder sb, bool negTimeZone, int hr, int min)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x6467E0", Offset = "0x645BE0", VA = "0x106467E0")]
		private static void BreakDownXsdDateTime(long val, out int yr, out int mnth, out int day, out int hr, out int min, out int sec, out int ms)
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x646A00", Offset = "0x645E00", VA = "0x10646A00")]
		private static void BreakDownXsdDate(long val, out int yr, out int mnth, out int day, out bool negTimeZone, out int hr, out int min)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x646BD0", Offset = "0x645FD0", VA = "0x10646BD0")]
		private static void BreakDownXsdTime(long val, out int hr, out int min, out int sec, out int ms)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x647F10", Offset = "0x647310", VA = "0x10647F10")]
		public static string XsdDateTimeToString(long val)
		{
			return null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x6481B0", Offset = "0x6475B0", VA = "0x106481B0")]
		public static string XsdDateToString(long val)
		{
			return null;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x648E40", Offset = "0x648240", VA = "0x10648E40")]
		public static string XsdTimeToString(long val)
		{
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x6473E0", Offset = "0x6467E0", VA = "0x106473E0")]
		public static string SqlDateTimeToString(int dateticks, uint timeticks)
		{
			return null;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x647310", Offset = "0x646710", VA = "0x10647310")]
		public static DateTime SqlDateTimeToDateTime(int dateticks, uint timeticks)
		{
			return default(DateTime);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x647500", Offset = "0x646900", VA = "0x10647500")]
		public static string SqlSmallDateTimeToString(short dateticks, ushort timeticks)
		{
			return null;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x647490", Offset = "0x646890", VA = "0x10647490")]
		public static DateTime SqlSmallDateTimeToDateTime(short dateticks, ushort timeticks)
		{
			return default(DateTime);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x648970", Offset = "0x647D70", VA = "0x10648970")]
		public static DateTime XsdKatmaiDateToDateTime(byte[] data, int offset)
		{
			return default(DateTime);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x6487C0", Offset = "0x647BC0", VA = "0x106487C0")]
		public static DateTime XsdKatmaiDateTimeToDateTime(byte[] data, int offset)
		{
			return default(DateTime);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x648CD0", Offset = "0x6480D0", VA = "0x10648CD0")]
		public static DateTime XsdKatmaiTimeToDateTime(byte[] data, int offset)
		{
			return default(DateTime);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x6483F0", Offset = "0x6477F0", VA = "0x106483F0")]
		public static DateTimeOffset XsdKatmaiDateOffsetToDateTimeOffset(byte[] data, int offset)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x648590", Offset = "0x647990", VA = "0x10648590")]
		public static DateTimeOffset XsdKatmaiDateTimeOffsetToDateTimeOffset(byte[] data, int offset)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x648B20", Offset = "0x647F20", VA = "0x10648B20")]
		public static DateTimeOffset XsdKatmaiTimeOffsetToDateTimeOffset(byte[] data, int offset)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x6489F0", Offset = "0x647DF0", VA = "0x106489F0")]
		public static string XsdKatmaiDateToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x648850", Offset = "0x647C50", VA = "0x10648850")]
		public static string XsdKatmaiDateTimeToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x648D20", Offset = "0x648120", VA = "0x10648D20")]
		public static string XsdKatmaiTimeToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x648460", Offset = "0x647860", VA = "0x10648460")]
		public static string XsdKatmaiDateOffsetToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x648680", Offset = "0x647A80", VA = "0x10648680")]
		public static string XsdKatmaiDateTimeOffsetToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x648B90", Offset = "0x647F90", VA = "0x10648B90")]
		public static string XsdKatmaiTimeOffsetToString(byte[] data, int offset)
		{
			return null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x646EE0", Offset = "0x6462E0", VA = "0x10646EE0")]
		private static long GetKatmaiDateTicks(byte[] data, ref int pos)
		{
			return 0L;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x646F80", Offset = "0x646380", VA = "0x10646F80")]
		private static long GetKatmaiTimeTicks(byte[] data, ref int pos)
		{
			return 0L;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x6472B0", Offset = "0x6466B0", VA = "0x106472B0")]
		private static long GetKatmaiTimeZoneTicks(byte[] data, int pos)
		{
			return 0L;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x646E30", Offset = "0x646230", VA = "0x10646E30")]
		private static int GetFractions(DateTime dt)
		{
			return 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x646D80", Offset = "0x646180", VA = "0x10646D80")]
		private static int GetFractions(DateTimeOffset dt)
		{
			return 0;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x649060", Offset = "0x648460", VA = "0x10649060")]
		static BinXmlDateTime()
		{
		}

		// Token: 0x0400011B RID: 283
		[Token(Token = "0x400011B")]
		internal static int[] KatmaiTimeScaleMultiplicator;

		// Token: 0x0400011C RID: 284
		[Token(Token = "0x400011C")]
		private static readonly double SQLTicksPerMillisecond;

		// Token: 0x0400011D RID: 285
		[Token(Token = "0x400011D")]
		public static readonly int SQLTicksPerSecond;

		// Token: 0x0400011E RID: 286
		[Token(Token = "0x400011E")]
		public static readonly int SQLTicksPerMinute;

		// Token: 0x0400011F RID: 287
		[Token(Token = "0x400011F")]
		public static readonly int SQLTicksPerHour;

		// Token: 0x04000120 RID: 288
		[Token(Token = "0x4000120")]
		private static readonly int SQLTicksPerDay;
	}
}
