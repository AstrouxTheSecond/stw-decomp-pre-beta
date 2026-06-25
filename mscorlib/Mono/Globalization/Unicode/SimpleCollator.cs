using System;
using System.Globalization;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x2000028")]
	internal class SimpleCollator
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x8AB620", Offset = "0x8AAA20", VA = "0x108AB620")]
		public SimpleCollator(CultureInfo culture)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x8AB440", Offset = "0x8AA840", VA = "0x108AB440")]
		private unsafe void SetCJKTable(CultureInfo culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x8A8B70", Offset = "0x8A7F70", VA = "0x108A8B70")]
		private static CultureInfo GetNeutralCulture(CultureInfo info)
		{
			return null;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x8A6E10", Offset = "0x8A6210", VA = "0x108A6E10")]
		private byte Category(int cp)
		{
			return 0;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x8AA500", Offset = "0x8A9900", VA = "0x108AA500")]
		private byte Level1(int cp)
		{
			return 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x8AA590", Offset = "0x8A9990", VA = "0x108AA590")]
		private byte Level2(int cp, SimpleCollator.ExtenderType ext)
		{
			return 0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x8A9AF0", Offset = "0x8A8EF0", VA = "0x108A9AF0")]
		private static bool IsHalfKana(int cp, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x8A8900", Offset = "0x8A7D00", VA = "0x108A8900")]
		private Contraction GetContraction(string s, int start, int end)
		{
			return null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x8A89A0", Offset = "0x8A7DA0", VA = "0x108A89A0")]
		private Contraction GetContraction(string s, int start, int end, Contraction[] clist)
		{
			return null;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x8A9120", Offset = "0x8A8520", VA = "0x108A9120")]
		private Contraction GetTailContraction(string s, int start, int end)
		{
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x8A91C0", Offset = "0x8A85C0", VA = "0x108A91C0")]
		private Contraction GetTailContraction(string s, int start, int end, Contraction[] clist)
		{
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x8A8640", Offset = "0x8A7A40", VA = "0x108A8640")]
		private int FilterOptions(int i, CompareOptions opt)
		{
			return 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x8A8AB0", Offset = "0x8A7EB0", VA = "0x108A8AB0")]
		private SimpleCollator.ExtenderType GetExtenderType(int i)
		{
			return SimpleCollator.ExtenderType.None;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x8AB560", Offset = "0x8AA960", VA = "0x108AB560")]
		private static byte ToDashTypeValue(SimpleCollator.ExtenderType ext, CompareOptions opt)
		{
			return 0;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x8A8490", Offset = "0x8A7890", VA = "0x108A8490")]
		private int FilterExtender(int i, SimpleCollator.ExtenderType ext, CompareOptions opt)
		{
			return 0;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x8A9B60", Offset = "0x8A8F60", VA = "0x108A9B60")]
		private static bool IsIgnorable(int i, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x8A9D20", Offset = "0x8A9120", VA = "0x108A9D20")]
		private bool IsSafe(int i)
		{
			return default(bool);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x8A8C00", Offset = "0x8A8000", VA = "0x108A8C00")]
		public SortKey GetSortKey(string s, CompareOptions options)
		{
			return null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x8A8C30", Offset = "0x8A8030", VA = "0x108A8C30")]
		public SortKey GetSortKey(string s, int start, int length, CompareOptions options)
		{
			return null;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x8A8E20", Offset = "0x8A8220", VA = "0x108A8E20")]
		private void GetSortKey(string s, int start, int end, SortKeyBuffer buf, CompareOptions opt)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x8A7F80", Offset = "0x8A7380", VA = "0x108A7F80")]
		private void FillSortKeyRaw(int i, SimpleCollator.ExtenderType ext, SortKeyBuffer buf, CompareOptions opt)
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x8A83E0", Offset = "0x8A77E0", VA = "0x108A83E0")]
		private void FillSurrogateSortKeyRaw(int i, SortKeyBuffer buf)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x8A7ED0", Offset = "0x8A72D0", VA = "0x108A7ED0")]
		internal int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x8A6EA0", Offset = "0x8A62A0", VA = "0x108A6EA0")]
		private unsafe void ClearBuffer(byte* buffer, int size)
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x8A6EE0", Offset = "0x8A62E0", VA = "0x108A6EE0")]
		private int CompareInternal(string s1, int idx1, int len1, string s2, int idx2, int len2, out bool targetConsumed, out bool sourceConsumed, bool skipHeadingExtenders, bool immediateBreakup, ref SimpleCollator.Context ctx)
		{
			return 0;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x8A6EC0", Offset = "0x8A62C0", VA = "0x108A6EC0")]
		private int CompareFlagPair(bool b1, bool b2)
		{
			return 0;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x8A9BE0", Offset = "0x8A8FE0", VA = "0x108A9BE0")]
		public bool IsPrefix(string src, string target, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x8A9C10", Offset = "0x8A9010", VA = "0x108A9C10")]
		public bool IsPrefix(string s, string target, int start, int length, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x8A9CD0", Offset = "0x8A90D0", VA = "0x108A9CD0")]
		private bool IsPrefix(string s, string target, int start, int length, bool skipHeadingExtenders, ref SimpleCollator.Context ctx)
		{
			return default(bool);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x8A9DF0", Offset = "0x8A91F0", VA = "0x108A9DF0")]
		public bool IsSuffix(string src, string target, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x8A9D80", Offset = "0x8A9180", VA = "0x108A9D80")]
		public bool IsSuffix(string s, string target, int start, int length, CompareOptions opt)
		{
			return default(bool);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x8AB300", Offset = "0x8AA700", VA = "0x108AB300")]
		private int QuickIndexOf(string s, string target, int start, int length, out bool testWasUnable)
		{
			return 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x8A98B0", Offset = "0x8A8CB0", VA = "0x108A98B0")]
		public int IndexOf(string s, string target, int start, int length, CompareOptions opt)
		{
			return 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x8A93D0", Offset = "0x8A87D0", VA = "0x108A93D0")]
		private int IndexOfOrdinal(string s, string target, int start, int length)
		{
			return 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x8A9380", Offset = "0x8A8780", VA = "0x108A9380")]
		private int IndexOfOrdinal(string s, char target, int start, int length)
		{
			return 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x8A9460", Offset = "0x8A8860", VA = "0x108A9460")]
		private unsafe int IndexOfSortKey(string s, int start, int length, byte* sortkey, char target, int ti, bool noLv4, ref SimpleCollator.Context ctx)
		{
			return 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x8A94B0", Offset = "0x8A88B0", VA = "0x108A94B0")]
		private unsafe int IndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx)
		{
			return 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x8AA3C0", Offset = "0x8A97C0", VA = "0x108AA3C0")]
		public int LastIndexOf(string s, string target, int start, int length, CompareOptions opt)
		{
			return 0;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x8A9E60", Offset = "0x8A9260", VA = "0x108A9E60")]
		private int LastIndexOfOrdinal(string s, string target, int start, int length)
		{
			return 0;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x8A9F50", Offset = "0x8A9350", VA = "0x108A9F50")]
		private unsafe int LastIndexOfSortKey(string s, int start, int orgStart, int length, byte* sortkey, int ti, bool noLv4, ref SimpleCollator.Context ctx)
		{
			return 0;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x8A9FB0", Offset = "0x8A93B0", VA = "0x108A9FB0")]
		private unsafe int LastIndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx)
		{
			return 0;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x8AAFE0", Offset = "0x8AA3E0", VA = "0x108AAFE0")]
		private unsafe bool MatchesForward(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx)
		{
			return default(bool);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x8AACE0", Offset = "0x8AA0E0", VA = "0x108AACE0")]
		private unsafe bool MatchesForwardCore(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx)
		{
			return default(bool);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x8AB130", Offset = "0x8AA530", VA = "0x108AB130")]
		private unsafe bool MatchesPrimitive(CompareOptions opt, byte* source, int si, SimpleCollator.ExtenderType ext, byte* target, int ti, bool noLv4)
		{
			return default(bool);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x8AAB90", Offset = "0x8A9F90", VA = "0x108AAB90")]
		private unsafe bool MatchesBackward(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx)
		{
			return default(bool);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x8AA700", Offset = "0x8A9B00", VA = "0x108AA700")]
		private unsafe bool MatchesBackwardCore(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx)
		{
			return default(bool);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x8AB580", Offset = "0x8AA980", VA = "0x108AB580")]
		static SimpleCollator()
		{
		}

		// Token: 0x04000082 RID: 130
		[Token(Token = "0x4000082")]
		private static bool QuickCheckDisabled;

		// Token: 0x04000083 RID: 131
		[Token(Token = "0x4000083")]
		private static SimpleCollator invariant;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000084")]
		private readonly TextInfo textInfo;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000085")]
		private readonly CodePointIndexer cjkIndexer;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000086")]
		private readonly Contraction[] contractions;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000087")]
		private readonly Level2Map[] level2Maps;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000088")]
		private readonly byte[] unsafeFlags;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000089")]
		private unsafe readonly byte* cjkCatTable;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400008A")]
		private unsafe readonly byte* cjkLv1Table;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400008B")]
		private unsafe readonly byte* cjkLv2Table;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400008C")]
		private readonly CodePointIndexer cjkLv2Indexer;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400008D")]
		private readonly int lcid;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400008E")]
		private readonly bool frenchSort;

		// Token: 0x0400008F RID: 143
		[Token(Token = "0x400008F")]
		private const int UnsafeFlagLength = default(int);

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000029")]
		internal struct Context
		{
			// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0x89AB20", Offset = "0x899F20", VA = "0x1089AB20")]
			public unsafe Context(CompareOptions opt, byte* alwaysMatchFlags, byte* neverMatchFlags, byte* buffer1, byte* buffer2, byte* prev1)
			{
			}

			// Token: 0x04000090 RID: 144
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000090")]
			public readonly CompareOptions Option;

			// Token: 0x04000091 RID: 145
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000091")]
			public unsafe readonly byte* NeverMatchFlags;

			// Token: 0x04000092 RID: 146
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000092")]
			public unsafe readonly byte* AlwaysMatchFlags;

			// Token: 0x04000093 RID: 147
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000093")]
			public unsafe byte* Buffer1;

			// Token: 0x04000094 RID: 148
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000094")]
			public unsafe byte* Buffer2;

			// Token: 0x04000095 RID: 149
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000095")]
			public int PrevCode;

			// Token: 0x04000096 RID: 150
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000096")]
			public unsafe byte* PrevSortKey;
		}

		// Token: 0x0200002A RID: 42
		[Token(Token = "0x200002A")]
		private struct PreviousInfo
		{
			// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000C7")]
			[Address(RVA = "0x8A3B30", Offset = "0x8A2F30", VA = "0x108A3B30")]
			public PreviousInfo(bool dummy)
			{
			}

			// Token: 0x04000097 RID: 151
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000097")]
			public int Code;

			// Token: 0x04000098 RID: 152
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000098")]
			public unsafe byte* SortKey;
		}

		// Token: 0x0200002B RID: 43
		[Token(Token = "0x200002B")]
		private struct Escape
		{
			// Token: 0x04000099 RID: 153
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000099")]
			public string Source;

			// Token: 0x0400009A RID: 154
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400009A")]
			public int Index;

			// Token: 0x0400009B RID: 155
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400009B")]
			public int Start;

			// Token: 0x0400009C RID: 156
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400009C")]
			public int End;

			// Token: 0x0400009D RID: 157
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400009D")]
			public int Optional;
		}

		// Token: 0x0200002C RID: 44
		[Token(Token = "0x200002C")]
		private enum ExtenderType
		{
			// Token: 0x0400009F RID: 159
			[Token(Token = "0x400009F")]
			None,
			// Token: 0x040000A0 RID: 160
			[Token(Token = "0x40000A0")]
			Simple,
			// Token: 0x040000A1 RID: 161
			[Token(Token = "0x40000A1")]
			Voiced,
			// Token: 0x040000A2 RID: 162
			[Token(Token = "0x40000A2")]
			Conditional,
			// Token: 0x040000A3 RID: 163
			[Token(Token = "0x40000A3")]
			Buggy
		}
	}
}
