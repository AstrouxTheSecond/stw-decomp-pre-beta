using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphMetrics : IEquatable<GlyphMetrics>
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x17000019")]
		public float width
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x1700001A")]
		public float height
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x1700001B")]
		public float horizontalBearingX
		{
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x1700001C")]
		public float horizontalBearingY
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x1700001D")]
		public float horizontalAdvance
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x48B3C0", Offset = "0x48A7C0", VA = "0x1048B3C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x105AD30", Offset = "0x105A130", VA = "0x1105AD30")]
		public GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x105ACD0", Offset = "0x105A0D0", VA = "0x1105ACD0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x105AC60", Offset = "0x105A060", VA = "0x1105AC60", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000233C File Offset: 0x0000053C
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x105ABD0", Offset = "0x1059FD0", VA = "0x1105ABD0", Slot = "4")]
		public bool Equals(GlyphMetrics other)
		{
			return default(bool);
		}

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001A")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1EC40", Offset = "0x1E040")]
		private float m_Width;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400001B")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1ED90", Offset = "0x1E190")]
		private float m_Height;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001C")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1EF80", Offset = "0x1E380")]
		private float m_HorizontalBearingX;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001D")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1F030", Offset = "0x1E430")]
		private float m_HorizontalBearingY;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001E")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1F0F0", Offset = "0x1E4F0")]
		private float m_HorizontalAdvance;
	}
}
