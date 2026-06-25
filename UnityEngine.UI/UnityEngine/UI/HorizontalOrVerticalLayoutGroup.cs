using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x200001E")]
	[ExecuteAlways]
	public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00002E80 File Offset: 0x00001080
		// (set) Token: 0x0600027E RID: 638 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009D")]
		public float spacing
		{
			[Token(Token = "0x600023E")]
			[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600023F")]
			[Address(RVA = "0x802BF0", Offset = "0x801FF0", VA = "0x10802BF0")]
			set
			{
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00002E98 File Offset: 0x00001098
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009E")]
		public bool childForceExpandWidth
		{
			[Token(Token = "0x6000240")]
			[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000241")]
			[Address(RVA = "0x802B30", Offset = "0x801F30", VA = "0x10802B30")]
			set
			{
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009F")]
		public bool childForceExpandHeight
		{
			[Token(Token = "0x6000242")]
			[Address(RVA = "0x689170", Offset = "0x688570", VA = "0x10689170")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000243")]
			[Address(RVA = "0x802AF0", Offset = "0x801EF0", VA = "0x10802AF0")]
			set
			{
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000A0")]
		public bool childControlWidth
		{
			[Token(Token = "0x6000244")]
			[Address(RVA = "0x802A50", Offset = "0x801E50", VA = "0x10802A50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000245")]
			[Address(RVA = "0x802AB0", Offset = "0x801EB0", VA = "0x10802AB0")]
			set
			{
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00002EE0 File Offset: 0x000010E0
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000A1")]
		public bool childControlHeight
		{
			[Token(Token = "0x6000246")]
			[Address(RVA = "0x802A40", Offset = "0x801E40", VA = "0x10802A40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000247")]
			[Address(RVA = "0x802A70", Offset = "0x801E70", VA = "0x10802A70")]
			set
			{
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00002EF8 File Offset: 0x000010F8
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000A2")]
		public bool childScaleWidth
		{
			[Token(Token = "0x6000248")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000249")]
			[Address(RVA = "0x802BB0", Offset = "0x801FB0", VA = "0x10802BB0")]
			set
			{
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000A3")]
		public bool childScaleHeight
		{
			[Token(Token = "0x600024A")]
			[Address(RVA = "0x802A60", Offset = "0x801E60", VA = "0x10802A60")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600024B")]
			[Address(RVA = "0x802B70", Offset = "0x801F70", VA = "0x10802B70")]
			set
			{
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x801ED0", Offset = "0x8012D0", VA = "0x10801ED0")]
		protected void CalcAlongAxis(int axis, bool isVertical)
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x802360", Offset = "0x801760", VA = "0x10802360")]
		protected void SetChildrenAlongAxis(int axis, bool isVertical)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x802250", Offset = "0x801650", VA = "0x10802250")]
		private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x801EB0", Offset = "0x8012B0", VA = "0x10801EB0")]
		protected HorizontalOrVerticalLayoutGroup()
		{
		}

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D3")]
		[SerializeField]
		protected float m_Spacing;

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000D4")]
		[SerializeField]
		protected bool m_ChildForceExpandWidth;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40000D5")]
		[SerializeField]
		protected bool m_ChildForceExpandHeight;

		// Token: 0x0400015F RID: 351
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x40000D6")]
		[SerializeField]
		protected bool m_ChildControlWidth;

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x3F")]
		[Token(Token = "0x40000D7")]
		[SerializeField]
		protected bool m_ChildControlHeight;

		// Token: 0x04000161 RID: 353
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000D8")]
		[SerializeField]
		protected bool m_ChildScaleWidth;

		// Token: 0x04000162 RID: 354
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x40000D9")]
		[SerializeField]
		protected bool m_ChildScaleHeight;
	}
}
