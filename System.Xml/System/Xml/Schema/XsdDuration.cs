using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000283 RID: 643
	[Token(Token = "0x2000283")]
	internal struct XsdDuration
	{
		// Token: 0x060019E0 RID: 6624 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019E0")]
		[Address(RVA = "0x519800", Offset = "0x518C00", VA = "0x10519800")]
		public XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds)
		{
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019E1")]
		[Address(RVA = "0x5197E0", Offset = "0x518BE0", VA = "0x105197E0")]
		public XsdDuration(TimeSpan timeSpan)
		{
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019E2")]
		[Address(RVA = "0x519560", Offset = "0x518960", VA = "0x10519560")]
		public XsdDuration(TimeSpan timeSpan, XsdDuration.DurationType durationType)
		{
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019E3")]
		[Address(RVA = "0x5197C0", Offset = "0x518BC0", VA = "0x105197C0")]
		public XsdDuration(string s)
		{
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019E4")]
		[Address(RVA = "0x519950", Offset = "0x518D50", VA = "0x10519950")]
		public XsdDuration(string s, XsdDuration.DurationType durationType)
		{
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x0000AC98 File Offset: 0x00008E98
		[Token(Token = "0x170006C9")]
		public bool IsNegative
		{
			[Token(Token = "0x60019E5")]
			[Address(RVA = "0x519A00", Offset = "0x518E00", VA = "0x10519A00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x0000ACB0 File Offset: 0x00008EB0
		[Token(Token = "0x170006CA")]
		public int Years
		{
			[Token(Token = "0x60019E6")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		[Token(Token = "0x170006CB")]
		public int Months
		{
			[Token(Token = "0x60019E7")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x0000ACE0 File Offset: 0x00008EE0
		[Token(Token = "0x170006CC")]
		public int Days
		{
			[Token(Token = "0x60019E8")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x0000ACF8 File Offset: 0x00008EF8
		[Token(Token = "0x170006CD")]
		public int Hours
		{
			[Token(Token = "0x60019E9")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x0000AD10 File Offset: 0x00008F10
		[Token(Token = "0x170006CE")]
		public int Minutes
		{
			[Token(Token = "0x60019EA")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x0000AD28 File Offset: 0x00008F28
		[Token(Token = "0x170006CF")]
		public int Seconds
		{
			[Token(Token = "0x60019EB")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x0000AD40 File Offset: 0x00008F40
		[Token(Token = "0x170006D0")]
		public int Nanoseconds
		{
			[Token(Token = "0x60019EC")]
			[Address(RVA = "0x519A20", Offset = "0x518E20", VA = "0x10519A20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x0000AD58 File Offset: 0x00008F58
		[Token(Token = "0x60019ED")]
		[Address(RVA = "0x518460", Offset = "0x517860", VA = "0x10518460")]
		public TimeSpan ToTimeSpan()
		{
			return default(TimeSpan);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0000AD70 File Offset: 0x00008F70
		[Token(Token = "0x60019EE")]
		[Address(RVA = "0x518400", Offset = "0x517800", VA = "0x10518400")]
		public TimeSpan ToTimeSpan(XsdDuration.DurationType durationType)
		{
			return default(TimeSpan);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019EF")]
		[Address(RVA = "0x518C90", Offset = "0x518090", VA = "0x10518C90")]
		internal Exception TryToTimeSpan(out TimeSpan result)
		{
			return null;
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F0")]
		[Address(RVA = "0x518CB0", Offset = "0x5180B0", VA = "0x10518CB0")]
		internal Exception TryToTimeSpan(XsdDuration.DurationType durationType, out TimeSpan result)
		{
			return null;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F1")]
		[Address(RVA = "0x5183E0", Offset = "0x5177E0", VA = "0x105183E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F2")]
		[Address(RVA = "0x518080", Offset = "0x517480", VA = "0x10518080")]
		internal string ToString(XsdDuration.DurationType durationType)
		{
			return null;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F3")]
		[Address(RVA = "0x518C70", Offset = "0x518070", VA = "0x10518C70")]
		internal static Exception TryParse(string s, out XsdDuration result)
		{
			return null;
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F4")]
		[Address(RVA = "0x518600", Offset = "0x517A00", VA = "0x10518600")]
		internal static Exception TryParse(string s, XsdDuration.DurationType durationType, out XsdDuration result)
		{
			return null;
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019F5")]
		[Address(RVA = "0x5184C0", Offset = "0x5178C0", VA = "0x105184C0")]
		private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits)
		{
			return null;
		}

		// Token: 0x04000E45 RID: 3653
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E45")]
		private int years;

		// Token: 0x04000E46 RID: 3654
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000E46")]
		private int months;

		// Token: 0x04000E47 RID: 3655
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E47")]
		private int days;

		// Token: 0x04000E48 RID: 3656
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E48")]
		private int hours;

		// Token: 0x04000E49 RID: 3657
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E49")]
		private int minutes;

		// Token: 0x04000E4A RID: 3658
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E4A")]
		private int seconds;

		// Token: 0x04000E4B RID: 3659
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E4B")]
		private uint nanoseconds;

		// Token: 0x02000284 RID: 644
		[Token(Token = "0x2000284")]
		private enum Parts
		{
			// Token: 0x04000E4D RID: 3661
			[Token(Token = "0x4000E4D")]
			HasNone,
			// Token: 0x04000E4E RID: 3662
			[Token(Token = "0x4000E4E")]
			HasYears,
			// Token: 0x04000E4F RID: 3663
			[Token(Token = "0x4000E4F")]
			HasMonths,
			// Token: 0x04000E50 RID: 3664
			[Token(Token = "0x4000E50")]
			HasDays = 4,
			// Token: 0x04000E51 RID: 3665
			[Token(Token = "0x4000E51")]
			HasHours = 8,
			// Token: 0x04000E52 RID: 3666
			[Token(Token = "0x4000E52")]
			HasMinutes = 16,
			// Token: 0x04000E53 RID: 3667
			[Token(Token = "0x4000E53")]
			HasSeconds = 32
		}

		// Token: 0x02000285 RID: 645
		[Token(Token = "0x2000285")]
		public enum DurationType
		{
			// Token: 0x04000E55 RID: 3669
			[Token(Token = "0x4000E55")]
			Duration,
			// Token: 0x04000E56 RID: 3670
			[Token(Token = "0x4000E56")]
			YearMonthDuration,
			// Token: 0x04000E57 RID: 3671
			[Token(Token = "0x4000E57")]
			DayTimeDuration
		}
	}
}
