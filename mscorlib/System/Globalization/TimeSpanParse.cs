using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002D8 RID: 728
	[Token(Token = "0x20002D8")]
	internal static class TimeSpanParse
	{
		// Token: 0x06001A1E RID: 6686 RVA: 0x000118B0 File Offset: 0x0000FAB0
		[Token(Token = "0x6001A1E")]
		[Address(RVA = "0x86A6A0", Offset = "0x869AA0", VA = "0x1086A6A0")]
		private static bool TryTimeToTicks(bool positive, TimeSpanParse.TimeSpanToken days, TimeSpanParse.TimeSpanToken hours, TimeSpanParse.TimeSpanToken minutes, TimeSpanParse.TimeSpanToken seconds, TimeSpanParse.TimeSpanToken fraction, out long result)
		{
			return default(bool);
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x000118C8 File Offset: 0x0000FAC8
		[Token(Token = "0x6001A1F")]
		[Address(RVA = "0x867BD0", Offset = "0x866FD0", VA = "0x10867BD0")]
		internal static TimeSpan Parse(string input, IFormatProvider formatProvider)
		{
			return default(TimeSpan);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000118E0 File Offset: 0x0000FAE0
		[Token(Token = "0x6001A20")]
		[Address(RVA = "0x86A4A0", Offset = "0x8698A0", VA = "0x1086A4A0")]
		private static bool TryParseTimeSpan(string input, TimeSpanParse.TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000118F8 File Offset: 0x0000FAF8
		[Token(Token = "0x6001A21")]
		[Address(RVA = "0x867C70", Offset = "0x867070", VA = "0x10867C70")]
		private static bool ProcessTerminalState(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00011910 File Offset: 0x0000FB10
		[Token(Token = "0x6001A22")]
		[Address(RVA = "0x867E20", Offset = "0x867220", VA = "0x10867E20")]
		private static bool ProcessTerminal_DHMSF(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x00011928 File Offset: 0x0000FB28
		[Token(Token = "0x6001A23")]
		[Address(RVA = "0x8683F0", Offset = "0x8677F0", VA = "0x108683F0")]
		private static bool ProcessTerminal_HMS_F_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x00011940 File Offset: 0x0000FB40
		[Token(Token = "0x6001A24")]
		[Address(RVA = "0x869310", Offset = "0x868710", VA = "0x10869310")]
		private static bool ProcessTerminal_HM_S_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x00011958 File Offset: 0x0000FB58
		[Token(Token = "0x6001A25")]
		[Address(RVA = "0x86A190", Offset = "0x869590", VA = "0x1086A190")]
		private static bool ProcessTerminal_HM(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x00011970 File Offset: 0x0000FB70
		[Token(Token = "0x6001A26")]
		[Address(RVA = "0x868100", Offset = "0x867500", VA = "0x10868100")]
		private static bool ProcessTerminal_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			return default(bool);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A27")]
		[Address(RVA = "0x86A900", Offset = "0x869D00", VA = "0x1086A900")]
		static TimeSpanParse()
		{
		}

		// Token: 0x04000E62 RID: 3682
		[Token(Token = "0x4000E62")]
		private static readonly TimeSpanParse.TimeSpanToken zero;

		// Token: 0x020002D9 RID: 729
		[Token(Token = "0x20002D9")]
		private enum TimeSpanThrowStyle
		{
			// Token: 0x04000E64 RID: 3684
			[Token(Token = "0x4000E64")]
			None,
			// Token: 0x04000E65 RID: 3685
			[Token(Token = "0x4000E65")]
			All
		}

		// Token: 0x020002DA RID: 730
		[Token(Token = "0x20002DA")]
		private enum ParseFailureKind
		{
			// Token: 0x04000E67 RID: 3687
			[Token(Token = "0x4000E67")]
			None,
			// Token: 0x04000E68 RID: 3688
			[Token(Token = "0x4000E68")]
			ArgumentNull,
			// Token: 0x04000E69 RID: 3689
			[Token(Token = "0x4000E69")]
			Format,
			// Token: 0x04000E6A RID: 3690
			[Token(Token = "0x4000E6A")]
			FormatWithParameter,
			// Token: 0x04000E6B RID: 3691
			[Token(Token = "0x4000E6B")]
			Overflow
		}

		// Token: 0x020002DB RID: 731
		[Token(Token = "0x20002DB")]
		[Flags]
		private enum TimeSpanStandardStyles
		{
			// Token: 0x04000E6D RID: 3693
			[Token(Token = "0x4000E6D")]
			None = 0,
			// Token: 0x04000E6E RID: 3694
			[Token(Token = "0x4000E6E")]
			Invariant = 1,
			// Token: 0x04000E6F RID: 3695
			[Token(Token = "0x4000E6F")]
			Localized = 2,
			// Token: 0x04000E70 RID: 3696
			[Token(Token = "0x4000E70")]
			RequireFull = 4,
			// Token: 0x04000E71 RID: 3697
			[Token(Token = "0x4000E71")]
			Any = 3
		}

		// Token: 0x020002DC RID: 732
		[Token(Token = "0x20002DC")]
		private enum TTT
		{
			// Token: 0x04000E73 RID: 3699
			[Token(Token = "0x4000E73")]
			None,
			// Token: 0x04000E74 RID: 3700
			[Token(Token = "0x4000E74")]
			End,
			// Token: 0x04000E75 RID: 3701
			[Token(Token = "0x4000E75")]
			Num,
			// Token: 0x04000E76 RID: 3702
			[Token(Token = "0x4000E76")]
			Sep,
			// Token: 0x04000E77 RID: 3703
			[Token(Token = "0x4000E77")]
			NumOverflow
		}

		// Token: 0x020002DD RID: 733
		[Token(Token = "0x20002DD")]
		private struct TimeSpanToken
		{
			// Token: 0x06001A28 RID: 6696 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A28")]
			[Address(RVA = "0x86BE40", Offset = "0x86B240", VA = "0x1086BE40")]
			public TimeSpanToken(int number)
			{
			}

			// Token: 0x06001A29 RID: 6697 RVA: 0x00011988 File Offset: 0x0000FB88
			[Token(Token = "0x6001A29")]
			[Address(RVA = "0x86BD60", Offset = "0x86B160", VA = "0x1086BD60")]
			public bool IsInvalidNumber(int maxValue, int maxPrecision)
			{
				return default(bool);
			}

			// Token: 0x04000E78 RID: 3704
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E78")]
			internal TimeSpanParse.TTT ttt;

			// Token: 0x04000E79 RID: 3705
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000E79")]
			internal int num;

			// Token: 0x04000E7A RID: 3706
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E7A")]
			internal int zeroes;

			// Token: 0x04000E7B RID: 3707
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000E7B")]
			internal string sep;
		}

		// Token: 0x020002DE RID: 734
		[Token(Token = "0x20002DE")]
		private struct TimeSpanTokenizer
		{
			// Token: 0x06001A2A RID: 6698 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A2A")]
			[Address(RVA = "0x86C030", Offset = "0x86B430", VA = "0x1086C030")]
			internal void Init(string input)
			{
			}

			// Token: 0x06001A2B RID: 6699 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A2B")]
			[Address(RVA = "0x86C010", Offset = "0x86B410", VA = "0x1086C010")]
			internal void Init(string input, int startPosition)
			{
			}

			// Token: 0x06001A2C RID: 6700 RVA: 0x000119A0 File Offset: 0x0000FBA0
			[Token(Token = "0x6001A2C")]
			[Address(RVA = "0x86BE70", Offset = "0x86B270", VA = "0x1086BE70")]
			internal TimeSpanParse.TimeSpanToken GetNextToken()
			{
				return default(TimeSpanParse.TimeSpanToken);
			}

			// Token: 0x17000368 RID: 872
			// (get) Token: 0x06001A2D RID: 6701 RVA: 0x000119B8 File Offset: 0x0000FBB8
			[Token(Token = "0x17000368")]
			internal bool EOL
			{
				[Token(Token = "0x6001A2D")]
				[Address(RVA = "0x86C080", Offset = "0x86B480", VA = "0x1086C080")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x06001A2E RID: 6702 RVA: 0x000119D0 File Offset: 0x0000FBD0
			[Token(Token = "0x17000369")]
			internal char NextChar
			{
				[Token(Token = "0x6001A2E")]
				[Address(RVA = "0x86C0A0", Offset = "0x86B4A0", VA = "0x1086C0A0")]
				get
				{
					return '\0';
				}
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x06001A2F RID: 6703 RVA: 0x000119E8 File Offset: 0x0000FBE8
			[Token(Token = "0x1700036A")]
			internal char CurrentChar
			{
				[Token(Token = "0x6001A2F")]
				[Address(RVA = "0x86C050", Offset = "0x86B450", VA = "0x1086C050")]
				get
				{
					return '\0';
				}
			}

			// Token: 0x04000E7C RID: 3708
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E7C")]
			private int m_pos;

			// Token: 0x04000E7D RID: 3709
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000E7D")]
			private string m_value;
		}

		// Token: 0x020002DF RID: 735
		[Token(Token = "0x20002DF")]
		private struct TimeSpanRawInfo
		{
			// Token: 0x1700036B RID: 875
			// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00011A00 File Offset: 0x0000FC00
			[Token(Token = "0x1700036B")]
			internal TimeSpanFormat.FormatLiterals PositiveInvariant
			{
				[Token(Token = "0x6001A30")]
				[Address(RVA = "0x86B970", Offset = "0x86AD70", VA = "0x1086B970")]
				get
				{
					return default(TimeSpanFormat.FormatLiterals);
				}
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00011A18 File Offset: 0x0000FC18
			[Token(Token = "0x1700036C")]
			internal TimeSpanFormat.FormatLiterals NegativeInvariant
			{
				[Token(Token = "0x6001A31")]
				[Address(RVA = "0x86B830", Offset = "0x86AC30", VA = "0x1086B830")]
				get
				{
					return default(TimeSpanFormat.FormatLiterals);
				}
			}

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x06001A32 RID: 6706 RVA: 0x00011A30 File Offset: 0x0000FC30
			[Token(Token = "0x1700036D")]
			internal TimeSpanFormat.FormatLiterals PositiveLocalized
			{
				[Token(Token = "0x6001A32")]
				[Address(RVA = "0x86BA50", Offset = "0x86AE50", VA = "0x1086BA50")]
				get
				{
					return default(TimeSpanFormat.FormatLiterals);
				}
			}

			// Token: 0x1700036E RID: 878
			// (get) Token: 0x06001A33 RID: 6707 RVA: 0x00011A48 File Offset: 0x0000FC48
			[Token(Token = "0x1700036E")]
			internal TimeSpanFormat.FormatLiterals NegativeLocalized
			{
				[Token(Token = "0x6001A33")]
				[Address(RVA = "0x86B910", Offset = "0x86AD10", VA = "0x1086B910")]
				get
				{
					return default(TimeSpanFormat.FormatLiterals);
				}
			}

			// Token: 0x06001A34 RID: 6708 RVA: 0x00011A60 File Offset: 0x0000FC60
			[Token(Token = "0x6001A34")]
			[Address(RVA = "0x86AB30", Offset = "0x869F30", VA = "0x1086AB30")]
			internal bool FullAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A35 RID: 6709 RVA: 0x00011A78 File Offset: 0x0000FC78
			[Token(Token = "0x6001A35")]
			[Address(RVA = "0x86B620", Offset = "0x86AA20", VA = "0x1086B620")]
			internal bool PartialAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A36 RID: 6710 RVA: 0x00011A90 File Offset: 0x0000FC90
			[Token(Token = "0x6001A36")]
			[Address(RVA = "0x86B3D0", Offset = "0x86A7D0", VA = "0x1086B3D0")]
			internal bool FullMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A37 RID: 6711 RVA: 0x00011AA8 File Offset: 0x0000FCA8
			[Token(Token = "0x6001A37")]
			[Address(RVA = "0x86AF60", Offset = "0x86A360", VA = "0x1086AF60")]
			internal bool FullDMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A38 RID: 6712 RVA: 0x00011AC0 File Offset: 0x0000FCC0
			[Token(Token = "0x6001A38")]
			[Address(RVA = "0x86B010", Offset = "0x86A410", VA = "0x1086B010")]
			internal bool FullHMMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A39 RID: 6713 RVA: 0x00011AD8 File Offset: 0x0000FCD8
			[Token(Token = "0x6001A39")]
			[Address(RVA = "0x86ACA0", Offset = "0x86A0A0", VA = "0x1086ACA0")]
			internal bool FullDHMMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A3A RID: 6714 RVA: 0x00011AF0 File Offset: 0x0000FCF0
			[Token(Token = "0x6001A3A")]
			[Address(RVA = "0x86B290", Offset = "0x86A690", VA = "0x1086B290")]
			internal bool FullHMSMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A3B RID: 6715 RVA: 0x00011B08 File Offset: 0x0000FD08
			[Token(Token = "0x6001A3B")]
			[Address(RVA = "0x86ADE0", Offset = "0x86A1E0", VA = "0x1086ADE0")]
			internal bool FullDHMSMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A3C RID: 6716 RVA: 0x00011B20 File Offset: 0x0000FD20
			[Token(Token = "0x6001A3C")]
			[Address(RVA = "0x86B110", Offset = "0x86A510", VA = "0x1086B110")]
			internal bool FullHMSFMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				return default(bool);
			}

			// Token: 0x06001A3D RID: 6717 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A3D")]
			[Address(RVA = "0x86B580", Offset = "0x86A980", VA = "0x1086B580")]
			internal void Init(DateTimeFormatInfo dtfi)
			{
			}

			// Token: 0x06001A3E RID: 6718 RVA: 0x00011B38 File Offset: 0x0000FD38
			[Token(Token = "0x6001A3E")]
			[Address(RVA = "0x86B750", Offset = "0x86AB50", VA = "0x1086B750")]
			internal bool ProcessToken(ref TimeSpanParse.TimeSpanToken tok, ref TimeSpanParse.TimeSpanResult result)
			{
				return default(bool);
			}

			// Token: 0x06001A3F RID: 6719 RVA: 0x00011B50 File Offset: 0x0000FD50
			[Token(Token = "0x6001A3F")]
			[Address(RVA = "0x86AA30", Offset = "0x869E30", VA = "0x1086AA30")]
			private bool AddSep(string sep, ref TimeSpanParse.TimeSpanResult result)
			{
				return default(bool);
			}

			// Token: 0x06001A40 RID: 6720 RVA: 0x00011B68 File Offset: 0x0000FD68
			[Token(Token = "0x6001A40")]
			[Address(RVA = "0x86A950", Offset = "0x869D50", VA = "0x1086A950")]
			private bool AddNum(TimeSpanParse.TimeSpanToken num, ref TimeSpanParse.TimeSpanResult result)
			{
				return default(bool);
			}

			// Token: 0x04000E7E RID: 3710
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E7E")]
			internal TimeSpanParse.TTT lastSeenTTT;

			// Token: 0x04000E7F RID: 3711
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000E7F")]
			internal int tokenCount;

			// Token: 0x04000E80 RID: 3712
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E80")]
			internal int SepCount;

			// Token: 0x04000E81 RID: 3713
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000E81")]
			internal int NumCount;

			// Token: 0x04000E82 RID: 3714
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000E82")]
			internal string[] literals;

			// Token: 0x04000E83 RID: 3715
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000E83")]
			internal TimeSpanParse.TimeSpanToken[] numbers;

			// Token: 0x04000E84 RID: 3716
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000E84")]
			private TimeSpanFormat.FormatLiterals m_posLoc;

			// Token: 0x04000E85 RID: 3717
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000E85")]
			private TimeSpanFormat.FormatLiterals m_negLoc;

			// Token: 0x04000E86 RID: 3718
			[FieldOffset(Offset = "0x50")]
			[Token(Token = "0x4000E86")]
			private bool m_posLocInit;

			// Token: 0x04000E87 RID: 3719
			[FieldOffset(Offset = "0x51")]
			[Token(Token = "0x4000E87")]
			private bool m_negLocInit;

			// Token: 0x04000E88 RID: 3720
			[FieldOffset(Offset = "0x54")]
			[Token(Token = "0x4000E88")]
			private string m_fullPosPattern;

			// Token: 0x04000E89 RID: 3721
			[FieldOffset(Offset = "0x58")]
			[Token(Token = "0x4000E89")]
			private string m_fullNegPattern;
		}

		// Token: 0x020002E0 RID: 736
		[Token(Token = "0x20002E0")]
		private struct TimeSpanResult
		{
			// Token: 0x06001A41 RID: 6721 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A41")]
			[Address(RVA = "0x86BC20", Offset = "0x86B020", VA = "0x1086BC20")]
			internal void Init(TimeSpanParse.TimeSpanThrowStyle canThrow)
			{
			}

			// Token: 0x06001A42 RID: 6722 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A42")]
			[Address(RVA = "0x86BCA0", Offset = "0x86B0A0", VA = "0x1086BCA0")]
			internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID)
			{
			}

			// Token: 0x06001A43 RID: 6723 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A43")]
			[Address(RVA = "0x86BC40", Offset = "0x86B040", VA = "0x1086BC40")]
			internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
			{
			}

			// Token: 0x06001A44 RID: 6724 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A44")]
			[Address(RVA = "0x86BD00", Offset = "0x86B100", VA = "0x1086BD00")]
			internal void SetFailure(TimeSpanParse.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName)
			{
			}

			// Token: 0x06001A45 RID: 6725 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001A45")]
			[Address(RVA = "0x86BAB0", Offset = "0x86AEB0", VA = "0x1086BAB0")]
			internal Exception GetTimeSpanParseException()
			{
				return null;
			}

			// Token: 0x04000E8A RID: 3722
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E8A")]
			internal TimeSpan parsedTimeSpan;

			// Token: 0x04000E8B RID: 3723
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E8B")]
			internal TimeSpanParse.TimeSpanThrowStyle throwStyle;

			// Token: 0x04000E8C RID: 3724
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000E8C")]
			internal TimeSpanParse.ParseFailureKind m_failure;

			// Token: 0x04000E8D RID: 3725
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000E8D")]
			internal string m_failureMessageID;

			// Token: 0x04000E8E RID: 3726
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000E8E")]
			internal object m_failureMessageFormatArgument;

			// Token: 0x04000E8F RID: 3727
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000E8F")]
			internal string m_failureArgumentName;
		}
	}
}
