using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphRect : IEquatable<GlyphRect>
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x17000014")]
		public int x
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x17000015")]
		public int y
		{
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x17000016")]
		public int width
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x17000017")]
		public int height
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x17000018")]
		public static GlyphRect zero
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0x105AF40", Offset = "0x105A340", VA = "0x1105AF40")]
			get
			{
				return default(GlyphRect);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x5AC2D0", Offset = "0x5AB6D0", VA = "0x105AC2D0")]
		public GlyphRect(int x, int y, int width, int height)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x105AE90", Offset = "0x105A290", VA = "0x1105AE90", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x105ADB0", Offset = "0x105A1B0", VA = "0x1105ADB0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x105AE10", Offset = "0x105A210", VA = "0x1105AE10", Slot = "4")]
		public bool Equals(GlyphRect other)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x105AEF0", Offset = "0x105A2F0", VA = "0x1105AEF0")]
		static GlyphRect()
		{
		}

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1E9A0", Offset = "0x1DDA0")]
		private int m_X;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000016")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1EA80", Offset = "0x1DE80")]
		private int m_Y;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000017")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1EC40", Offset = "0x1E040")]
		private int m_Width;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000018")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1EC80", Offset = "0x1E080")]
		private int m_Height;

		// Token: 0x04000019 RID: 25
		[Token(Token = "0x4000019")]
		private static readonly GlyphRect s_ZeroGlyphRect;
	}
}
