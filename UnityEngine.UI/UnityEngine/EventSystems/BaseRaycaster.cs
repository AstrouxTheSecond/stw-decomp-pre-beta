using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x200006F")]
	public abstract class BaseRaycaster : UIBehaviour
	{
		// Token: 0x06000699 RID: 1689
		[Token(Token = "0x60005FC")]
		[Address(Slot = "17")]
		public abstract void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList);

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600069A RID: 1690
		[Token(Token = "0x170001A2")]
		public abstract Camera eventCamera { [Token(Token = "0x60005FD")] [Address(Slot = "18")] get; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x170001A3")]
		[Obsolete]
		public virtual int priority
		{
			[Token(Token = "0x60005FE")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x170001A4")]
		public virtual int sortOrderPriority
		{
			[Token(Token = "0x60005FF")]
			[Address(RVA = "0x48CD50", Offset = "0x48C150", VA = "0x1048CD50", Slot = "20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00004890 File Offset: 0x00002A90
		[Token(Token = "0x170001A5")]
		public virtual int renderOrderPriority
		{
			[Token(Token = "0x6000600")]
			[Address(RVA = "0x48CD50", Offset = "0x48C150", VA = "0x1048CD50", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A6")]
		public BaseRaycaster rootRaycaster
		{
			[Token(Token = "0x6000601")]
			[Address(RVA = "0x48CD60", Offset = "0x48C160", VA = "0x1048CD60")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000602")]
		[Address(RVA = "0x48CA40", Offset = "0x48BE40", VA = "0x1048CA40", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x48C950", Offset = "0x48BD50", VA = "0x1048C950", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000604")]
		[Address(RVA = "0x48C860", Offset = "0x48BC60", VA = "0x1048C860", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000605")]
		[Address(RVA = "0x48C850", Offset = "0x48BC50", VA = "0x1048C850", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x48C850", Offset = "0x48BC50", VA = "0x1048C850", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected BaseRaycaster()
		{
		}

		// Token: 0x04000311 RID: 785
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400021C")]
		private BaseRaycaster m_RootRaycaster;
	}
}
