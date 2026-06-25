using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[UsedByNativeCode]
	[Serializable]
	[StructLayout(0)]
	public class Glyph
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002354 File Offset: 0x00000554
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public uint index
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000236C File Offset: 0x0000056C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public GlyphMetrics metrics
		{
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x3B9480", Offset = "0x3B8880", VA = "0x103B9480")]
			get
			{
				return default(GlyphMetrics);
			}
			[Token(Token = "0x600003A")]
			[Address(RVA = "0xBE6170", Offset = "0xBE5570", VA = "0x10BE6170")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002384 File Offset: 0x00000584
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public GlyphRect glyphRect
		{
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x2B0E00", Offset = "0x2B0200", VA = "0x102B0E00")]
			get
			{
				return default(GlyphRect);
			}
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x48FC40", Offset = "0x48F040", VA = "0x1048FC40")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		public float scale
		{
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x7FBDF0", Offset = "0x7FB1F0", VA = "0x107FBDF0")]
			set
			{
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		public int atlasIndex
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x105B130", Offset = "0x105A530", VA = "0x1105B130")]
		public Glyph()
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x105B0E0", Offset = "0x105A4E0", VA = "0x1105B0E0")]
		internal Glyph(GlyphMarshallingStruct glyphStruct)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x105B0E0", Offset = "0x105A4E0", VA = "0x1105B0E0")]
		public Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
		{
		}

		// Token: 0x0400001F RID: 31
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001F")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1F220", Offset = "0x1E620")]
		private uint m_Index;

		// Token: 0x04000020 RID: 32
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000020")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1F2D0", Offset = "0x1E6D0")]
		private GlyphMetrics m_Metrics;

		// Token: 0x04000021 RID: 33
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000021")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x204E0", Offset = "0x1F8E0")]
		private GlyphRect m_GlyphRect;

		// Token: 0x04000022 RID: 34
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000022")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1DE00", Offset = "0x1D200")]
		private float m_Scale;

		// Token: 0x04000023 RID: 35
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000023")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x205C0", Offset = "0x1F9C0")]
		private int m_AtlasIndex;
	}
}
