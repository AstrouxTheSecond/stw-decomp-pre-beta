using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000036 RID: 54
	[Token(Token = "0x2000025")]
	[Serializable]
	public class TMP_FontFeatureTable
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003F")]
		public List<TMP_GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
		{
			[Token(Token = "0x6000140")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x334DB0", Offset = "0x3341B0", VA = "0x10334DB0")]
		public TMP_FontFeatureTable()
		{
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x334C30", Offset = "0x334030", VA = "0x10334C30")]
		public void SortGlyphPairAdjustmentRecords()
		{
		}

		// Token: 0x04000134 RID: 308
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000100")]
		[SerializeField]
		internal List<TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;

		// Token: 0x04000135 RID: 309
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000101")]
		internal Dictionary<uint, TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookupDictionary;

		// Token: 0x02000037 RID: 55
		[Token(Token = "0x2000087")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000607")]
			[Address(RVA = "0x349C60", Offset = "0x349060", VA = "0x10349C60")]
			static <>c()
			{
			}

			// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000608")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00002910 File Offset: 0x00000B10
			[Token(Token = "0x6000609")]
			[Address(RVA = "0x349A10", Offset = "0x348E10", VA = "0x10349A10")]
			internal uint <SortGlyphPairAdjustmentRecords>b__6_0(TMP_GlyphPairAdjustmentRecord s)
			{
				return 0U;
			}

			// Token: 0x0600017C RID: 380 RVA: 0x00002928 File Offset: 0x00000B28
			[Token(Token = "0x600060A")]
			[Address(RVA = "0x349A30", Offset = "0x348E30", VA = "0x10349A30")]
			internal uint <SortGlyphPairAdjustmentRecords>b__6_1(TMP_GlyphPairAdjustmentRecord s)
			{
				return 0U;
			}

			// Token: 0x04000136 RID: 310
			[Token(Token = "0x40005A3")]
			public static readonly TMP_FontFeatureTable.<>c <>9;

			// Token: 0x04000137 RID: 311
			[Token(Token = "0x40005A4")]
			public static Func<TMP_GlyphPairAdjustmentRecord, uint> <>9__6_0;

			// Token: 0x04000138 RID: 312
			[Token(Token = "0x40005A5")]
			public static Func<TMP_GlyphPairAdjustmentRecord, uint> <>9__6_1;
		}
	}
}
