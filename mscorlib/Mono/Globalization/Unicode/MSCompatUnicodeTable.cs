using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	internal class MSCompatUnicodeTable
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x8A1B50", Offset = "0x8A0F50", VA = "0x108A1B50")]
		public static TailoringInfo GetTailoringInfo(int lcid)
		{
			return null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x8A0F90", Offset = "0x8A0390", VA = "0x108A0F90")]
		public static void BuildTailoringTables(CultureInfo culture, TailoringInfo t, ref Contraction[] contractions, ref Level2Map[] diacriticals)
		{
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x8A2150", Offset = "0x8A1550", VA = "0x108A2150")]
		private unsafe static void SetCJKReferences(string name, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x8A1440", Offset = "0x8A0840", VA = "0x108A1440")]
		public static byte Category(int cp)
		{
			return 0;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x8A1FA0", Offset = "0x8A13A0", VA = "0x108A1FA0")]
		public static byte Level1(int cp)
		{
			return 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x8A2030", Offset = "0x8A1430", VA = "0x108A2030")]
		public static byte Level2(int cp)
		{
			return 0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x8A20C0", Offset = "0x8A14C0", VA = "0x108A20C0")]
		public static byte Level3(int cp)
		{
			return 0;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x8A1D60", Offset = "0x8A1160", VA = "0x108A1D60")]
		public static bool IsIgnorable(int cp, byte flag)
		{
			return default(bool);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x8A1D10", Offset = "0x8A1110", VA = "0x108A1D10")]
		public static bool IsIgnorableNonSpacing(int cp)
		{
			return default(bool);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x8A2380", Offset = "0x8A1780", VA = "0x108A2380")]
		public static int ToKanaTypeInsensitive(int i)
		{
			return 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x8A23A0", Offset = "0x8A17A0", VA = "0x108A23A0")]
		public static int ToWidthCompat(int i)
		{
			return 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x8A1C30", Offset = "0x8A1030", VA = "0x108A1C30")]
		public static bool HasSpecialWeight(char c)
		{
			return default(bool);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x8A1CB0", Offset = "0x8A10B0", VA = "0x108A1CB0")]
		public static bool IsHalfWidthKana(char c)
		{
			return default(bool);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x8A1CE0", Offset = "0x8A10E0", VA = "0x108A1CE0")]
		public static bool IsHiragana(char c)
		{
			return default(bool);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x8A1E60", Offset = "0x8A1260", VA = "0x108A1E60")]
		public static bool IsJapaneseSmallLetter(char c)
		{
			return default(bool);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x17000012")]
		public static bool IsReady
		{
			[Token(Token = "0x600008A")]
			[Address(RVA = "0x8A2910", Offset = "0x8A1D10", VA = "0x108A2910")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x8A1AE0", Offset = "0x8A0EE0", VA = "0x108A1AE0")]
		private static IntPtr GetResource(string name)
		{
			return 0;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x8A2530", Offset = "0x8A1930", VA = "0x108A2530")]
		private unsafe static uint UInt32FromBytePtr(byte* raw, uint idx)
		{
			return 0U;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x8A2560", Offset = "0x8A1960", VA = "0x108A2560")]
		static MSCompatUnicodeTable()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x8A1990", Offset = "0x8A0D90", VA = "0x108A1990")]
		public unsafe static void FillCJK(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x8A14D0", Offset = "0x8A08D0", VA = "0x108A14D0")]
		private unsafe static void FillCJKCore(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer cjkLv2Indexer, ref byte* lv2Table)
		{
		}

		// Token: 0x04000061 RID: 97
		[Token(Token = "0x4000061")]
		public static int MaxExpansionLength;

		// Token: 0x04000062 RID: 98
		[Token(Token = "0x4000062")]
		private unsafe static readonly byte* ignorableFlags;

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000063")]
		private unsafe static readonly byte* categories;

		// Token: 0x04000064 RID: 100
		[Token(Token = "0x4000064")]
		private unsafe static readonly byte* level1;

		// Token: 0x04000065 RID: 101
		[Token(Token = "0x4000065")]
		private unsafe static readonly byte* level2;

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x4000066")]
		private unsafe static readonly byte* level3;

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x4000067")]
		private unsafe static byte* cjkCHScategory;

		// Token: 0x04000068 RID: 104
		[Token(Token = "0x4000068")]
		private unsafe static byte* cjkCHTcategory;

		// Token: 0x04000069 RID: 105
		[Token(Token = "0x4000069")]
		private unsafe static byte* cjkJAcategory;

		// Token: 0x0400006A RID: 106
		[Token(Token = "0x400006A")]
		private unsafe static byte* cjkKOcategory;

		// Token: 0x0400006B RID: 107
		[Token(Token = "0x400006B")]
		private unsafe static byte* cjkCHSlv1;

		// Token: 0x0400006C RID: 108
		[Token(Token = "0x400006C")]
		private unsafe static byte* cjkCHTlv1;

		// Token: 0x0400006D RID: 109
		[Token(Token = "0x400006D")]
		private unsafe static byte* cjkJAlv1;

		// Token: 0x0400006E RID: 110
		[Token(Token = "0x400006E")]
		private unsafe static byte* cjkKOlv1;

		// Token: 0x0400006F RID: 111
		[Token(Token = "0x400006F")]
		private unsafe static byte* cjkKOlv2;

		// Token: 0x04000070 RID: 112
		[Token(Token = "0x4000070")]
		private static readonly char[] tailoringArr;

		// Token: 0x04000071 RID: 113
		[Token(Token = "0x4000071")]
		private static readonly TailoringInfo[] tailoringInfos;

		// Token: 0x04000072 RID: 114
		[Token(Token = "0x4000072")]
		private static object forLock;

		// Token: 0x04000073 RID: 115
		[Token(Token = "0x4000073")]
		public static readonly bool isReady;

		// Token: 0x02000025 RID: 37
		[Token(Token = "0x2000025")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000090")]
			[Address(RVA = "0x8AC600", Offset = "0x8ABA00", VA = "0x108AC600")]
			static <>c()
			{
			}

			// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000092 RID: 146 RVA: 0x000024F0 File Offset: 0x000006F0
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x8AC5D0", Offset = "0x8AB9D0", VA = "0x108AC5D0")]
			internal int <BuildTailoringTables>b__17_0(Level2Map a, Level2Map b)
			{
				return 0;
			}

			// Token: 0x04000074 RID: 116
			[Token(Token = "0x4000074")]
			public static readonly MSCompatUnicodeTable.<>c <>9;

			// Token: 0x04000075 RID: 117
			[Token(Token = "0x4000075")]
			public static Comparison<Level2Map> <>9__17_0;
		}
	}
}
