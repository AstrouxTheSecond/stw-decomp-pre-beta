using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000027")]
	[Serializable]
	public struct TMP_GlyphValueRecord
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000040")]
		public float xPlacement
		{
			[Token(Token = "0x6000144")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000145")]
			[Address(RVA = "0x1A6600", Offset = "0x1A5A00", VA = "0x101A6600")]
			set
			{
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00002958 File Offset: 0x00000B58
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000041")]
		public float yPlacement
		{
			[Token(Token = "0x6000146")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000147")]
			[Address(RVA = "0x1A6620", Offset = "0x1A5A20", VA = "0x101A6620")]
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		public float xAdvance
		{
			[Token(Token = "0x6000148")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000149")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			set
			{
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000043")]
		public float yAdvance
		{
			[Token(Token = "0x600014A")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600014B")]
			[Address(RVA = "0x1A65C0", Offset = "0x1A59C0", VA = "0x101A65C0")]
			set
			{
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public TMP_GlyphValueRecord(float xPlacement, float yPlacement, float xAdvance, float yAdvance)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
		internal TMP_GlyphValueRecord(GlyphValueRecord_Legacy valueRecord)
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x2B09A0", Offset = "0x2AFDA0", VA = "0x102B09A0")]
		internal TMP_GlyphValueRecord(GlyphValueRecord valueRecord)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x335640", Offset = "0x334A40", VA = "0x10335640")]
		public static TMP_GlyphValueRecord operator +(TMP_GlyphValueRecord a, TMP_GlyphValueRecord b)
		{
			return default(TMP_GlyphValueRecord);
		}

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000106")]
		[SerializeField]
		internal float m_XPlacement;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000107")]
		[SerializeField]
		internal float m_YPlacement;

		// Token: 0x0400013F RID: 319
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000108")]
		[SerializeField]
		internal float m_XAdvance;

		// Token: 0x04000140 RID: 320
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000109")]
		[SerializeField]
		internal float m_YAdvance;
	}
}
