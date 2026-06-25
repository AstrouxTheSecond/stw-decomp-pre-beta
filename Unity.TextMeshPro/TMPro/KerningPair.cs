using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200002E RID: 46
	[Token(Token = "0x2000021")]
	[Serializable]
	public class KerningPair
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000027F0 File Offset: 0x000009F0
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000039")]
		public uint firstGlyph
		{
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x1700003A")]
		public GlyphValueRecord_Legacy firstGlyphAdjustments
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
			get
			{
				return default(GlyphValueRecord_Legacy);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		public uint secondGlyph
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x1700003C")]
		public GlyphValueRecord_Legacy secondGlyphAdjustments
		{
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x2B0E00", Offset = "0x2B0200", VA = "0x102B0E00")]
			get
			{
				return default(GlyphValueRecord_Legacy);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x1700003D")]
		public bool ignoreSpacingAdjustments
		{
			[Token(Token = "0x6000127")]
			[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x2B0D50", Offset = "0x2B0150", VA = "0x102B0D50")]
		public KerningPair()
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x2B0D80", Offset = "0x2B0180", VA = "0x102B0D80")]
		public KerningPair(uint left, uint right, float offset)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x2B0DB0", Offset = "0x2B01B0", VA = "0x102B0DB0")]
		public KerningPair(uint firstGlyph, GlyphValueRecord_Legacy firstGlyphAdjustments, uint secondGlyph, GlyphValueRecord_Legacy secondGlyphAdjustments)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x2B0CE0", Offset = "0x2B00E0", VA = "0x102B0CE0")]
		internal void ConvertLegacyKerningData()
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x2B0CF0", Offset = "0x2B00F0", VA = "0x102B0CF0")]
		static KerningPair()
		{
		}

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F4")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x76C0", Offset = "0x6AC0")]
		private uint m_FirstGlyph;

		// Token: 0x04000120 RID: 288
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000F5")]
		[SerializeField]
		private GlyphValueRecord_Legacy m_FirstGlyphAdjustments;

		// Token: 0x04000121 RID: 289
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000F6")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x7950", Offset = "0x6D50")]
		private uint m_SecondGlyph;

		// Token: 0x04000122 RID: 290
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F7")]
		[SerializeField]
		private GlyphValueRecord_Legacy m_SecondGlyphAdjustments;

		// Token: 0x04000123 RID: 291
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000F8")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x7AE0", Offset = "0x6EE0")]
		public float xOffset;

		// Token: 0x04000124 RID: 292
		[Token(Token = "0x40000F9")]
		internal static KerningPair empty;

		// Token: 0x04000125 RID: 293
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000FA")]
		[SerializeField]
		private bool m_IgnoreSpacingAdjustments;
	}
}
