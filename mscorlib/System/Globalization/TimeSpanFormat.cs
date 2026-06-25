using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002D5 RID: 725
	[Token(Token = "0x20002D5")]
	internal static class TimeSpanFormat
	{
		// Token: 0x06001A11 RID: 6673 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A11")]
		[Address(RVA = "0x867B20", Offset = "0x866F20", VA = "0x10867B20")]
		private static string IntToString(int n, int digits)
		{
			return null;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A12")]
		[Address(RVA = "0x867930", Offset = "0x866D30", VA = "0x10867930")]
		internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider)
		{
			return null;
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A13")]
		[Address(RVA = "0x867460", Offset = "0x866860", VA = "0x10867460")]
		private static string FormatStandard(TimeSpan value, bool isInvariant, string format, TimeSpanFormat.Pattern pattern)
		{
			return null;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A14")]
		[Address(RVA = "0x866C80", Offset = "0x866080", VA = "0x10866C80")]
		internal static string FormatCustomized(TimeSpan value, string format, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A15")]
		[Address(RVA = "0x867B40", Offset = "0x866F40", VA = "0x10867B40")]
		static TimeSpanFormat()
		{
		}

		// Token: 0x04000E55 RID: 3669
		[Token(Token = "0x4000E55")]
		internal static readonly TimeSpanFormat.FormatLiterals PositiveInvariantFormatLiterals;

		// Token: 0x04000E56 RID: 3670
		[Token(Token = "0x4000E56")]
		internal static readonly TimeSpanFormat.FormatLiterals NegativeInvariantFormatLiterals;

		// Token: 0x020002D6 RID: 726
		[Token(Token = "0x20002D6")]
		internal enum Pattern
		{
			// Token: 0x04000E58 RID: 3672
			[Token(Token = "0x4000E58")]
			None,
			// Token: 0x04000E59 RID: 3673
			[Token(Token = "0x4000E59")]
			Minimum,
			// Token: 0x04000E5A RID: 3674
			[Token(Token = "0x4000E5A")]
			Full
		}

		// Token: 0x020002D7 RID: 727
		[Token(Token = "0x20002D7")]
		internal struct FormatLiterals
		{
			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06001A16 RID: 6678 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000362")]
			internal string Start
			{
				[Token(Token = "0x6001A16")]
				[Address(RVA = "0x85DFB0", Offset = "0x85D3B0", VA = "0x1085DFB0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x06001A17 RID: 6679 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000363")]
			internal string DayHourSep
			{
				[Token(Token = "0x6001A17")]
				[Address(RVA = "0x85DEC0", Offset = "0x85D2C0", VA = "0x1085DEC0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06001A18 RID: 6680 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000364")]
			internal string HourMinuteSep
			{
				[Token(Token = "0x6001A18")]
				[Address(RVA = "0x85DF20", Offset = "0x85D320", VA = "0x1085DF20")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000365 RID: 869
			// (get) Token: 0x06001A19 RID: 6681 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000365")]
			internal string MinuteSecondSep
			{
				[Token(Token = "0x6001A19")]
				[Address(RVA = "0x85DF50", Offset = "0x85D350", VA = "0x1085DF50")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000366 RID: 870
			// (get) Token: 0x06001A1A RID: 6682 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000366")]
			internal string SecondFractionSep
			{
				[Token(Token = "0x6001A1A")]
				[Address(RVA = "0x85DF80", Offset = "0x85D380", VA = "0x1085DF80")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000367 RID: 871
			// (get) Token: 0x06001A1B RID: 6683 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000367")]
			internal string End
			{
				[Token(Token = "0x6001A1B")]
				[Address(RVA = "0x85DEF0", Offset = "0x85D2F0", VA = "0x1085DEF0")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001A1C RID: 6684 RVA: 0x00011898 File Offset: 0x0000FA98
			[Token(Token = "0x6001A1C")]
			[Address(RVA = "0x85D790", Offset = "0x85CB90", VA = "0x1085D790")]
			internal static TimeSpanFormat.FormatLiterals InitInvariant(bool isNegative)
			{
				return default(TimeSpanFormat.FormatLiterals);
			}

			// Token: 0x06001A1D RID: 6685 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A1D")]
			[Address(RVA = "0x85DAA0", Offset = "0x85CEA0", VA = "0x1085DAA0")]
			internal void Init(string format, bool useInvariantFieldLengths)
			{
			}

			// Token: 0x04000E5B RID: 3675
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E5B")]
			internal string AppCompatLiteral;

			// Token: 0x04000E5C RID: 3676
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000E5C")]
			internal int dd;

			// Token: 0x04000E5D RID: 3677
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E5D")]
			internal int hh;

			// Token: 0x04000E5E RID: 3678
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000E5E")]
			internal int mm;

			// Token: 0x04000E5F RID: 3679
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000E5F")]
			internal int ss;

			// Token: 0x04000E60 RID: 3680
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000E60")]
			internal int ff;

			// Token: 0x04000E61 RID: 3681
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000E61")]
			private string[] literals;
		}
	}
}
