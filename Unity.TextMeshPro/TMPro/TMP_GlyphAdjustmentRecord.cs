using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x0200003A RID: 58
	[Token(Token = "0x2000028")]
	[Serializable]
	public struct TMP_GlyphAdjustmentRecord
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000044")]
		public uint glyphIndex
		{
			[Token(Token = "0x6000150")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x6000151")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000029D0 File Offset: 0x00000BD0
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000045")]
		public TMP_GlyphValueRecord glyphValueRecord
		{
			[Token(Token = "0x6000152")]
			[Address(RVA = "0x2AFEB0", Offset = "0x2AF2B0", VA = "0x102AFEB0")]
			get
			{
				return default(TMP_GlyphValueRecord);
			}
			[Token(Token = "0x6000153")]
			[Address(RVA = "0x2AFF00", Offset = "0x2AF300", VA = "0x102AFF00")]
			set
			{
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x2B0BA0", Offset = "0x2AFFA0", VA = "0x102B0BA0")]
		public TMP_GlyphAdjustmentRecord(uint glyphIndex, TMP_GlyphValueRecord glyphValueRecord)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x335430", Offset = "0x334830", VA = "0x10335430")]
		internal TMP_GlyphAdjustmentRecord(GlyphAdjustmentRecord adjustmentRecord)
		{
		}

		// Token: 0x04000141 RID: 321
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010A")]
		[SerializeField]
		internal uint m_GlyphIndex;

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400010B")]
		[SerializeField]
		internal TMP_GlyphValueRecord m_GlyphValueRecord;
	}
}
