using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x2000024")]
	[ExecuteAlways]
	[Attribute(Name = "AddComponentMenu", RVA = "0x26D30", Offset = "0x26130")]
	[RequireComponent(typeof(RectTransform))]
	public class LayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00002F28 File Offset: 0x00001128
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000AC")]
		public virtual bool ignoreLayout
		{
			[Token(Token = "0x600025C")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630", Slot = "27")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600025D")]
			[Address(RVA = "0x8DB640", Offset = "0x8DAA40", VA = "0x108DB640", Slot = "28")]
			set
			{
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "29")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "30")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00002F40 File Offset: 0x00001140
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000AD")]
		public virtual float minWidth
		{
			[Token(Token = "0x6000260")]
			[Address(RVA = "0x48B3C0", Offset = "0x48A7C0", VA = "0x1048B3C0", Slot = "31")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000261")]
			[Address(RVA = "0x8DB740", Offset = "0x8DAB40", VA = "0x108DB740", Slot = "32")]
			set
			{
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00002F58 File Offset: 0x00001158
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000AE")]
		public virtual float minHeight
		{
			[Token(Token = "0x6000262")]
			[Address(RVA = "0x48D9B0", Offset = "0x48CDB0", VA = "0x1048D9B0", Slot = "33")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000263")]
			[Address(RVA = "0x8DB6E0", Offset = "0x8DAAE0", VA = "0x108DB6E0", Slot = "34")]
			set
			{
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000AF")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x6000264")]
			[Address(RVA = "0x8DB570", Offset = "0x8DA970", VA = "0x108DB570", Slot = "35")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000265")]
			[Address(RVA = "0x8DB800", Offset = "0x8DAC00", VA = "0x108DB800", Slot = "36")]
			set
			{
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B0")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x6000266")]
			[Address(RVA = "0x1A20E0", Offset = "0x1A14E0", VA = "0x101A20E0", Slot = "37")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000267")]
			[Address(RVA = "0x8DB7A0", Offset = "0x8DABA0", VA = "0x108DB7A0", Slot = "38")]
			set
			{
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00002FA0 File Offset: 0x000011A0
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B1")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x6000268")]
			[Address(RVA = "0x1A20F0", Offset = "0x1A14F0", VA = "0x101A20F0", Slot = "39")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000269")]
			[Address(RVA = "0x8DB5E0", Offset = "0x8DA9E0", VA = "0x108DB5E0", Slot = "40")]
			set
			{
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00002FB8 File Offset: 0x000011B8
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B2")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x600026A")]
			[Address(RVA = "0x19BA80", Offset = "0x19AE80", VA = "0x1019BA80", Slot = "41")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600026B")]
			[Address(RVA = "0x8DB580", Offset = "0x8DA980", VA = "0x108DB580", Slot = "42")]
			set
			{
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B3")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x600026C")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "43")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600026D")]
			[Address(RVA = "0x8DB690", Offset = "0x8DAA90", VA = "0x108DB690", Slot = "44")]
			set
			{
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x8DB520", Offset = "0x8DA920", VA = "0x108DB520")]
		protected LayoutElement()
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x8DB470", Offset = "0x8DA870", VA = "0x108DB470", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000270")]
		[Address(RVA = "0x8DB440", Offset = "0x8DA840", VA = "0x108DB440", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x8DB450", Offset = "0x8DA850", VA = "0x108DB450", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000272")]
		[Address(RVA = "0x8DB440", Offset = "0x8DA840", VA = "0x108DB440", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x8DB440", Offset = "0x8DA840", VA = "0x108DB440", Slot = "11")]
		protected override void OnBeforeTransformParentChanged()
		{
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x8DB490", Offset = "0x8DA890", VA = "0x108DB490")]
		protected void SetDirty()
		{
		}

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000DA")]
		[SerializeField]
		private bool m_IgnoreLayout;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DB")]
		[SerializeField]
		private float m_MinWidth;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000DC")]
		[SerializeField]
		private float m_MinHeight;

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000DD")]
		[SerializeField]
		private float m_PreferredWidth;

		// Token: 0x04000167 RID: 359
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000DE")]
		[SerializeField]
		private float m_PreferredHeight;

		// Token: 0x04000168 RID: 360
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000DF")]
		[SerializeField]
		private float m_FlexibleWidth;

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000E0")]
		[SerializeField]
		private float m_FlexibleHeight;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000E1")]
		[SerializeField]
		private int m_LayoutPriority;
	}
}
