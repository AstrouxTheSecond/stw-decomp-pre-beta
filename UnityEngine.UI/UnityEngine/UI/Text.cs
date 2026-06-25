using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000071 RID: 113
	[Token(Token = "0x2000039")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2D460", Offset = "0x2C860")]
	public class Text : MaskableGraphic, ILayoutElement
	{
		// Token: 0x0600047A RID: 1146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x1029B60", Offset = "0x1028F60", VA = "0x11029B60")]
		protected Text()
		{
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011F")]
		public TextGenerator cachedTextGenerator
		{
			[Token(Token = "0x6000419")]
			[Address(RVA = "0x1029C60", Offset = "0x1029060", VA = "0x11029C60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000120")]
		public TextGenerator cachedTextGeneratorForLayout
		{
			[Token(Token = "0x600041A")]
			[Address(RVA = "0x1029C10", Offset = "0x1029010", VA = "0x11029C10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000121")]
		public override Texture mainTexture
		{
			[Token(Token = "0x600041B")]
			[Address(RVA = "0x1029D20", Offset = "0x1029120", VA = "0x11029D20", Slot = "35")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x1028FA0", Offset = "0x10283A0", VA = "0x11028FA0")]
		public void FontTextureChanged()
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000122")]
		public Font font
		{
			[Token(Token = "0x600041D")]
			[Address(RVA = "0x210CE0", Offset = "0x2100E0", VA = "0x10210CE0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600041E")]
			[Address(RVA = "0x102A4E0", Offset = "0x10298E0", VA = "0x1102A4E0")]
			set
			{
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000123")]
		public virtual string text
		{
			[Token(Token = "0x600041F")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60", Slot = "74")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000420")]
			[Address(RVA = "0x102A790", Offset = "0x1029B90", VA = "0x1102A790", Slot = "75")]
			set
			{
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00003BD0 File Offset: 0x00001DD0
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000124")]
		public bool supportRichText
		{
			[Token(Token = "0x6000421")]
			[Address(RVA = "0x102A370", Offset = "0x1029770", VA = "0x1102A370")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000422")]
			[Address(RVA = "0x102A740", Offset = "0x1029B40", VA = "0x1102A740")]
			set
			{
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00003BE8 File Offset: 0x00001DE8
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000125")]
		public bool resizeTextForBestFit
		{
			[Token(Token = "0x6000423")]
			[Address(RVA = "0x102A310", Offset = "0x1029710", VA = "0x1102A310")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000424")]
			[Address(RVA = "0x102A650", Offset = "0x1029A50", VA = "0x1102A650")]
			set
			{
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00003C00 File Offset: 0x00001E00
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000126")]
		public int resizeTextMinSize
		{
			[Token(Token = "0x6000425")]
			[Address(RVA = "0x102A350", Offset = "0x1029750", VA = "0x1102A350")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000426")]
			[Address(RVA = "0x102A6F0", Offset = "0x1029AF0", VA = "0x1102A6F0")]
			set
			{
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00003C18 File Offset: 0x00001E18
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000127")]
		public int resizeTextMaxSize
		{
			[Token(Token = "0x6000427")]
			[Address(RVA = "0x102A330", Offset = "0x1029730", VA = "0x1102A330")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000428")]
			[Address(RVA = "0x102A6A0", Offset = "0x1029AA0", VA = "0x1102A6A0")]
			set
			{
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00003C30 File Offset: 0x00001E30
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000128")]
		public TextAnchor alignment
		{
			[Token(Token = "0x6000429")]
			[Address(RVA = "0x1029BF0", Offset = "0x1028FF0", VA = "0x11029BF0")]
			get
			{
				return TextAnchor.UpperLeft;
			}
			[Token(Token = "0x600042A")]
			[Address(RVA = "0x102A3F0", Offset = "0x10297F0", VA = "0x1102A3F0")]
			set
			{
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00003C48 File Offset: 0x00001E48
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000129")]
		public bool alignByGeometry
		{
			[Token(Token = "0x600042B")]
			[Address(RVA = "0x1029BD0", Offset = "0x1028FD0", VA = "0x11029BD0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600042C")]
			[Address(RVA = "0x102A3B0", Offset = "0x10297B0", VA = "0x1102A3B0")]
			set
			{
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00003C60 File Offset: 0x00001E60
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012A")]
		public int fontSize
		{
			[Token(Token = "0x600042D")]
			[Address(RVA = "0x210C70", Offset = "0x210070", VA = "0x10210C70")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600042E")]
			[Address(RVA = "0x102A440", Offset = "0x1029840", VA = "0x1102A440")]
			set
			{
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012B")]
		public HorizontalWrapMode horizontalOverflow
		{
			[Token(Token = "0x600042F")]
			[Address(RVA = "0x1029CE0", Offset = "0x10290E0", VA = "0x11029CE0")]
			get
			{
				return HorizontalWrapMode.Wrap;
			}
			[Token(Token = "0x6000430")]
			[Address(RVA = "0x102A5A0", Offset = "0x10299A0", VA = "0x1102A5A0")]
			set
			{
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00003C90 File Offset: 0x00001E90
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012C")]
		public VerticalWrapMode verticalOverflow
		{
			[Token(Token = "0x6000431")]
			[Address(RVA = "0x102A390", Offset = "0x1029790", VA = "0x1102A390")]
			get
			{
				return VerticalWrapMode.Truncate;
			}
			[Token(Token = "0x6000432")]
			[Address(RVA = "0x102A840", Offset = "0x1029C40", VA = "0x1102A840")]
			set
			{
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00003CA8 File Offset: 0x00001EA8
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012D")]
		public float lineSpacing
		{
			[Token(Token = "0x6000433")]
			[Address(RVA = "0x1029D00", Offset = "0x1029100", VA = "0x11029D00")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000434")]
			[Address(RVA = "0x102A5F0", Offset = "0x10299F0", VA = "0x1102A5F0")]
			set
			{
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00003CC0 File Offset: 0x00001EC0
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012E")]
		public FontStyle fontStyle
		{
			[Token(Token = "0x6000435")]
			[Address(RVA = "0x210D00", Offset = "0x210100", VA = "0x10210D00")]
			get
			{
				return FontStyle.Normal;
			}
			[Token(Token = "0x6000436")]
			[Address(RVA = "0x102A490", Offset = "0x1029890", VA = "0x1102A490")]
			set
			{
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00003CD8 File Offset: 0x00001ED8
		[Token(Token = "0x1700012F")]
		public float pixelsPerUnit
		{
			[Token(Token = "0x6000437")]
			[Address(RVA = "0x1029F20", Offset = "0x1029320", VA = "0x11029F20")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x1029410", Offset = "0x1028810", VA = "0x11029410", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x10293B0", Offset = "0x10287B0", VA = "0x110293B0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x1029AE0", Offset = "0x1028EE0", VA = "0x11029AE0", Slot = "41")]
		protected override void UpdateGeometry()
		{
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x1028EB0", Offset = "0x10282B0", VA = "0x11028EB0")]
		internal void AssignDefaultFont()
		{
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x10290C0", Offset = "0x10284C0", VA = "0x110290C0")]
		public TextGenerationSettings GetGenerationSettings(Vector2 extents)
		{
			return default(TextGenerationSettings);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00003D08 File Offset: 0x00001F08
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x1029250", Offset = "0x1028650", VA = "0x11029250")]
		public static Vector2 GetTextAnchorPivot(TextAnchor anchor)
		{
			return default(Vector2);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x1029490", Offset = "0x1028890", VA = "0x11029490", Slot = "44")]
		protected override void OnPopulateMesh(VertexHelper toFill)
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "76")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "77")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00003D20 File Offset: 0x00001F20
		[Token(Token = "0x17000130")]
		public virtual float minWidth
		{
			[Token(Token = "0x6000441")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "78")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00003D38 File Offset: 0x00001F38
		[Token(Token = "0x17000131")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x6000442")]
			[Address(RVA = "0x102A1D0", Offset = "0x10295D0", VA = "0x1102A1D0", Slot = "79")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00003D50 File Offset: 0x00001F50
		[Token(Token = "0x17000132")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x6000443")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00003D68 File Offset: 0x00001F68
		[Token(Token = "0x17000133")]
		public virtual float minHeight
		{
			[Token(Token = "0x6000444")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "81")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00003D80 File Offset: 0x00001F80
		[Token(Token = "0x17000134")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x6000445")]
			[Address(RVA = "0x102A080", Offset = "0x1029480", VA = "0x1102A080", Slot = "82")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00003D98 File Offset: 0x00001F98
		[Token(Token = "0x17000135")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x6000446")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "83")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[Token(Token = "0x17000136")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x6000447")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "84")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		static Text()
		{
		}

		// Token: 0x04000238 RID: 568
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000165")]
		[SerializeField]
		private FontData m_FontData;

		// Token: 0x04000239 RID: 569
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000166")]
		[SerializeField]
		[Attribute(Name = "TextAreaAttribute", RVA = "0x2D5D0", Offset = "0x2C9D0")]
		protected string m_Text;

		// Token: 0x0400023A RID: 570
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000167")]
		private TextGenerator m_TextCache;

		// Token: 0x0400023B RID: 571
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000168")]
		private TextGenerator m_TextCacheForLayout;

		// Token: 0x0400023C RID: 572
		[Token(Token = "0x4000169")]
		protected static Material s_DefaultText;

		// Token: 0x0400023D RID: 573
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400016A")]
		[NonSerialized]
		protected bool m_DisableFontTextureRebuiltCallback;

		// Token: 0x0400023E RID: 574
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400016B")]
		private readonly UIVertex[] m_TempVerts;
	}
}
