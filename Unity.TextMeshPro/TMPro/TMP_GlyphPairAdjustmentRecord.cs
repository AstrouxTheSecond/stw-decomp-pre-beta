using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x2000029")]
	[Serializable]
	public class TMP_GlyphPairAdjustmentRecord
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000029E8 File Offset: 0x00000BE8
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000046")]
		public TMP_GlyphAdjustmentRecord firstAdjustmentRecord
		{
			[Token(Token = "0x6000156")]
			[Address(RVA = "0x3355B0", Offset = "0x3349B0", VA = "0x103355B0")]
			get
			{
				return default(TMP_GlyphAdjustmentRecord);
			}
			[Token(Token = "0x6000157")]
			[Address(RVA = "0x3355F0", Offset = "0x3349F0", VA = "0x103355F0")]
			set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002A00 File Offset: 0x00000C00
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000047")]
		public TMP_GlyphAdjustmentRecord secondAdjustmentRecord
		{
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x3355D0", Offset = "0x3349D0", VA = "0x103355D0")]
			get
			{
				return default(TMP_GlyphAdjustmentRecord);
			}
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x335610", Offset = "0x334A10", VA = "0x10335610")]
			set
			{
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002A18 File Offset: 0x00000C18
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000048")]
		public FontFeatureLookupFlags featureLookupFlags
		{
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return FontFeatureLookupFlags.None;
			}
			[Token(Token = "0x600015B")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x335570", Offset = "0x334970", VA = "0x10335570")]
		public TMP_GlyphPairAdjustmentRecord(TMP_GlyphAdjustmentRecord firstAdjustmentRecord, TMP_GlyphAdjustmentRecord secondAdjustmentRecord)
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015D")]
		[Address(RVA = "0x3354B0", Offset = "0x3348B0", VA = "0x103354B0")]
		internal TMP_GlyphPairAdjustmentRecord(GlyphPairAdjustmentRecord glyphPairAdjustmentRecord)
		{
		}

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400010C")]
		[SerializeField]
		internal TMP_GlyphAdjustmentRecord m_FirstAdjustmentRecord;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400010D")]
		[SerializeField]
		internal TMP_GlyphAdjustmentRecord m_SecondAdjustmentRecord;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400010E")]
		[SerializeField]
		internal FontFeatureLookupFlags m_FeatureLookupFlags;
	}
}
