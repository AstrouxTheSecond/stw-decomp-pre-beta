using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200000F")]
	[Serializable]
	public class FontData : ISerializationCallbackReceiver
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public static FontData defaultFontData
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x7FBD60", Offset = "0x7FB160", VA = "0x107FBD60")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001F")]
		public Font font
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000020")]
		public int fontSize
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002310 File Offset: 0x00000510
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000021")]
		public FontStyle fontStyle
		{
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return FontStyle.Normal;
			}
			[Token(Token = "0x6000099")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000022")]
		public bool bestFit
		{
			[Token(Token = "0x600009A")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600009B")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			set
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000023")]
		public int minSize
		{
			[Token(Token = "0x600009C")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600009D")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000024")]
		public int maxSize
		{
			[Token(Token = "0x600009E")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600009F")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000025")]
		public TextAnchor alignment
		{
			[Token(Token = "0x60000A0")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return TextAnchor.UpperLeft;
			}
			[Token(Token = "0x60000A1")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000026")]
		public bool alignByGeometry
		{
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A3")]
			[Address(RVA = "0x1AC440", Offset = "0x1AB840", VA = "0x101AC440")]
			set
			{
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000027")]
		public bool richText
		{
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0x2AA7F0", Offset = "0x2A9BF0", VA = "0x102AA7F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000A5")]
			[Address(RVA = "0x2AAB10", Offset = "0x2A9F10", VA = "0x102AAB10")]
			set
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000028")]
		public HorizontalWrapMode horizontalOverflow
		{
			[Token(Token = "0x60000A6")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return HorizontalWrapMode.Wrap;
			}
			[Token(Token = "0x60000A7")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000029")]
		public VerticalWrapMode verticalOverflow
		{
			[Token(Token = "0x60000A8")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return VerticalWrapMode.Truncate;
			}
			[Token(Token = "0x60000A9")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002A")]
		public float lineSpacing
		{
			[Token(Token = "0x60000AA")]
			[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x7FBDF0", Offset = "0x7FB1F0", VA = "0x107FBDF0")]
			set
			{
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x7FBCD0", Offset = "0x7FB0D0", VA = "0x107FBCD0", Slot = "5")]
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FontData()
		{
		}

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000040")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x239E0", Offset = "0x22DE0")]
		private Font m_Font;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000041")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x23AD0", Offset = "0x22ED0")]
		private int m_FontSize;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000042")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x23BD0", Offset = "0x22FD0")]
		private FontStyle m_FontStyle;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000043")]
		[SerializeField]
		private bool m_BestFit;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000044")]
		[SerializeField]
		private int m_MinSize;

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000045")]
		[SerializeField]
		private int m_MaxSize;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000046")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x23D00", Offset = "0x23100")]
		private TextAnchor m_Alignment;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000047")]
		[SerializeField]
		private bool m_AlignByGeometry;

		// Token: 0x04000062 RID: 98
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000048")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x23DC0", Offset = "0x231C0")]
		private bool m_RichText;

		// Token: 0x04000063 RID: 99
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000049")]
		[SerializeField]
		private HorizontalWrapMode m_HorizontalOverflow;

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400004A")]
		[SerializeField]
		private VerticalWrapMode m_VerticalOverflow;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400004B")]
		[SerializeField]
		private float m_LineSpacing;
	}
}
