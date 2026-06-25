using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000007")]
	[Serializable]
	public struct ColorBlock : IEquatable<ColorBlock>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002148 File Offset: 0x00000348
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000009")]
		public Color normalColor
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x48FAE0", Offset = "0x48EEE0", VA = "0x1048FAE0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600002C")]
			[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002160 File Offset: 0x00000360
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000A")]
		public Color highlightedColor
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x48FAC0", Offset = "0x48EEC0", VA = "0x1048FAC0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x48FC30", Offset = "0x48F030", VA = "0x1048FC30")]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002178 File Offset: 0x00000378
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000B")]
		public Color pressedColor
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x2B0E00", Offset = "0x2B0200", VA = "0x102B0E00")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x48FC40", Offset = "0x48F040", VA = "0x1048FC40")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002190 File Offset: 0x00000390
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000C")]
		public Color selectedColor
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x48FB00", Offset = "0x48EF00", VA = "0x1048FB00")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x48FC50", Offset = "0x48F050", VA = "0x1048FC50")]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000021A8 File Offset: 0x000003A8
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000D")]
		public Color disabledColor
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x48FAA0", Offset = "0x48EEA0", VA = "0x1048FAA0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x48FC00", Offset = "0x48F000", VA = "0x1048FC00")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000021C0 File Offset: 0x000003C0
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000E")]
		public float colorMultiplier
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x48FBE0", Offset = "0x48EFE0", VA = "0x1048FBE0")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000021D8 File Offset: 0x000003D8
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000F")]
		public float fadeDuration
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1A2610", Offset = "0x1A1A10", VA = "0x101A2610")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x48FC10", Offset = "0x48F010", VA = "0x1048FC10")]
			set
			{
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x17000010")]
		public static ColorBlock defaultColorBlock
		{
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x48F940", Offset = "0x48ED40", VA = "0x1048F940")]
			get
			{
				return default(ColorBlock);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x48F810", Offset = "0x48EC10", VA = "0x1048F810", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x48F710", Offset = "0x48EB10", VA = "0x1048F710", Slot = "4")]
		public bool Equals(ColorBlock other)
		{
			return default(bool);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x48FB20", Offset = "0x48EF20", VA = "0x1048FB20")]
		public static bool operator ==(ColorBlock point1, ColorBlock point2)
		{
			return default(bool);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x48FB80", Offset = "0x48EF80", VA = "0x1048FB80")]
		public static bool operator !=(ColorBlock point1, ColorBlock point2)
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x48F8B0", Offset = "0x48ECB0", VA = "0x1048F8B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001B")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22970", Offset = "0x21D70")]
		private Color m_NormalColor;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001C")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22A00", Offset = "0x21E00")]
		private Color m_HighlightedColor;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001D")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22AD0", Offset = "0x21ED0")]
		private Color m_PressedColor;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400001E")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22C10", Offset = "0x22010")]
		private Color m_SelectedColor;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400001F")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22CD0", Offset = "0x220D0")]
		private Color m_DisabledColor;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000020")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x22E60", Offset = "0x22260")]
		private float m_ColorMultiplier;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000021")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22F90", Offset = "0x22390")]
		private float m_FadeDuration;
	}
}
