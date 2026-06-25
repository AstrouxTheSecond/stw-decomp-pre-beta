using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphValueRecord : IEquatable<GlyphValueRecord>
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000023CC File Offset: 0x000005CC
		[Token(Token = "0x17000023")]
		public float xPlacement
		{
			[Token(Token = "0x6000044")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000023E4 File Offset: 0x000005E4
		[Token(Token = "0x17000024")]
		public float yPlacement
		{
			[Token(Token = "0x6000045")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000023FC File Offset: 0x000005FC
		[Token(Token = "0x17000025")]
		public float xAdvance
		{
			[Token(Token = "0x6000046")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002414 File Offset: 0x00000614
		[Token(Token = "0x17000026")]
		public float yAdvance
		{
			[Token(Token = "0x6000047")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x105B080", Offset = "0x105A480", VA = "0x1105B080", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x105B020", Offset = "0x105A420", VA = "0x1105B020", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x105AFA0", Offset = "0x105A3A0", VA = "0x1105AFA0", Slot = "4")]
		public bool Equals(GlyphValueRecord other)
		{
			return default(bool);
		}

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000028")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x206F0", Offset = "0x1FAF0")]
		private float m_XPlacement;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000029")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20780", Offset = "0x1FB80")]
		private float m_YPlacement;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002A")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x208B0", Offset = "0x1FCB0")]
		private float m_XAdvance;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002B")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20970", Offset = "0x1FD70")]
		private float m_YAdvance;
	}
}
