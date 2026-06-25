using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000054")]
	[Serializable]
	public class TMP_TextElement
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x17000132")]
		public TextElementType elementType
		{
			[Token(Token = "0x6000479")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return (TextElementType)0;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x000040F8 File Offset: 0x000022F8
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000133")]
		public uint unicode
		{
			[Token(Token = "0x600047A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x600047B")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000134")]
		public TMP_Asset textAsset
		{
			[Token(Token = "0x600047C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600047D")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000135")]
		public Glyph glyph
		{
			[Token(Token = "0x600047E")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x600047F")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00004110 File Offset: 0x00002310
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000136")]
		public uint glyphIndex
		{
			[Token(Token = "0x6000480")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x6000481")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00004128 File Offset: 0x00002328
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000137")]
		public float scale
		{
			[Token(Token = "0x6000482")]
			[Address(RVA = "0x1A20E0", Offset = "0x1A14E0", VA = "0x101A20E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000483")]
			[Address(RVA = "0x315880", Offset = "0x314C80", VA = "0x10315880")]
			set
			{
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000484")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TMP_TextElement()
		{
		}

		// Token: 0x040004BF RID: 1215
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400042C")]
		[SerializeField]
		protected TextElementType m_ElementType;

		// Token: 0x040004C0 RID: 1216
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400042D")]
		[SerializeField]
		internal uint m_Unicode;

		// Token: 0x040004C1 RID: 1217
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400042E")]
		internal TMP_Asset m_TextAsset;

		// Token: 0x040004C2 RID: 1218
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400042F")]
		internal Glyph m_Glyph;

		// Token: 0x040004C3 RID: 1219
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000430")]
		[SerializeField]
		internal uint m_GlyphIndex;

		// Token: 0x040004C4 RID: 1220
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000431")]
		[SerializeField]
		internal float m_Scale;
	}
}
