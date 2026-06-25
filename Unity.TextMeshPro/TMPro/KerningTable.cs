using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x2000022")]
	[Serializable]
	public class KerningTable
	{
		// Token: 0x06000158 RID: 344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x2B13F0", Offset = "0x2B07F0", VA = "0x102B13F0")]
		public KerningTable()
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x2B1030", Offset = "0x2B0430", VA = "0x102B1030")]
		public void AddKerningPair()
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x2B0F30", Offset = "0x2B0330", VA = "0x102B0F30")]
		public int AddKerningPair(uint first, uint second, float offset)
		{
			return 0;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x2B0E30", Offset = "0x2B0230", VA = "0x102B0E30")]
		public int AddGlyphPairAdjustmentRecord(uint first, GlyphValueRecord_Legacy firstAdjustments, uint second, GlyphValueRecord_Legacy secondAdjustments)
		{
			return 0;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x2B11B0", Offset = "0x2B05B0", VA = "0x102B11B0")]
		public void RemoveKerningPair(int left, int right)
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x2B1160", Offset = "0x2B0560", VA = "0x102B1160")]
		public void RemoveKerningPair(int index)
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x2B1270", Offset = "0x2B0670", VA = "0x102B1270")]
		public void SortKerningPairs()
		{
		}

		// Token: 0x04000126 RID: 294
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000FB")]
		public List<KerningPair> kerningPairs;

		// Token: 0x02000030 RID: 48
		[Token(Token = "0x2000083")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005FD")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass3_0()
			{
			}

			// Token: 0x06000160 RID: 352 RVA: 0x00002898 File Offset: 0x00000A98
			[Token(Token = "0x60005FE")]
			[Address(RVA = "0x2C20C0", Offset = "0x2C14C0", VA = "0x102C20C0")]
			internal bool <AddKerningPair>b__0(KerningPair item)
			{
				return default(bool);
			}

			// Token: 0x04000127 RID: 295
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400059A")]
			public uint first;

			// Token: 0x04000128 RID: 296
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400059B")]
			public uint second;
		}

		// Token: 0x02000031 RID: 49
		[Token(Token = "0x2000084")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005FF")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x06000162 RID: 354 RVA: 0x000028B0 File Offset: 0x00000AB0
			[Token(Token = "0x6000600")]
			[Address(RVA = "0x2C20C0", Offset = "0x2C14C0", VA = "0x102C20C0")]
			internal bool <AddGlyphPairAdjustmentRecord>b__0(KerningPair item)
			{
				return default(bool);
			}

			// Token: 0x04000129 RID: 297
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400059C")]
			public uint first;

			// Token: 0x0400012A RID: 298
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400059D")]
			public uint second;
		}

		// Token: 0x02000032 RID: 50
		[Token(Token = "0x2000085")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000601")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass5_0()
			{
			}

			// Token: 0x06000164 RID: 356 RVA: 0x000028C8 File Offset: 0x00000AC8
			[Token(Token = "0x6000602")]
			[Address(RVA = "0x2C20F0", Offset = "0x2C14F0", VA = "0x102C20F0")]
			internal bool <RemoveKerningPair>b__0(KerningPair item)
			{
				return default(bool);
			}

			// Token: 0x0400012B RID: 299
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400059E")]
			public int left;

			// Token: 0x0400012C RID: 300
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400059F")]
			public int right;
		}

		// Token: 0x02000033 RID: 51
		[Token(Token = "0x2000086")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000165 RID: 357 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000603")]
			[Address(RVA = "0x2C2240", Offset = "0x2C1640", VA = "0x102C2240")]
			static <>c()
			{
			}

			// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000604")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000167 RID: 359 RVA: 0x000028E0 File Offset: 0x00000AE0
			[Token(Token = "0x6000605")]
			[Address(RVA = "0x2C2080", Offset = "0x2C1480", VA = "0x102C2080")]
			internal uint <SortKerningPairs>b__7_0(KerningPair s)
			{
				return 0U;
			}

			// Token: 0x06000168 RID: 360 RVA: 0x000028F8 File Offset: 0x00000AF8
			[Token(Token = "0x6000606")]
			[Address(RVA = "0x2C20A0", Offset = "0x2C14A0", VA = "0x102C20A0")]
			internal uint <SortKerningPairs>b__7_1(KerningPair s)
			{
				return 0U;
			}

			// Token: 0x0400012D RID: 301
			[Token(Token = "0x40005A0")]
			public static readonly KerningTable.<>c <>9;

			// Token: 0x0400012E RID: 302
			[Token(Token = "0x40005A1")]
			public static Func<KerningPair, uint> <>9__7_0;

			// Token: 0x0400012F RID: 303
			[Token(Token = "0x40005A2")]
			public static Func<KerningPair, uint> <>9__7_1;
		}
	}
}
