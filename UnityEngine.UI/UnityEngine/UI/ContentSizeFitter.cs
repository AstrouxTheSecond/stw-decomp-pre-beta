using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200001B")]
	[ExecuteAlways]
	[Attribute(Name = "AddComponentMenu", RVA = "0x266E0", Offset = "0x25AE0")]
	[RequireComponent(typeof(RectTransform))]
	public class ContentSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x0600025A RID: 602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000094")]
		public ContentSizeFitter.FitMode horizontalFit
		{
			[Token(Token = "0x600021A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return ContentSizeFitter.FitMode.Unconstrained;
			}
			[Token(Token = "0x600021B")]
			[Address(RVA = "0x490160", Offset = "0x48F560", VA = "0x10490160")]
			set
			{
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00002DD8 File Offset: 0x00000FD8
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000095")]
		public ContentSizeFitter.FitMode verticalFit
		{
			[Token(Token = "0x600021C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return ContentSizeFitter.FitMode.Unconstrained;
			}
			[Token(Token = "0x600021D")]
			[Address(RVA = "0x4901B0", Offset = "0x48F5B0", VA = "0x104901B0")]
			set
			{
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000096")]
		private RectTransform rectTransform
		{
			[Token(Token = "0x600021E")]
			[Address(RVA = "0x4900F0", Offset = "0x48F4F0", VA = "0x104900F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected ContentSizeFitter()
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x48FF20", Offset = "0x48F320", VA = "0x1048FF20", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000221")]
		[Address(RVA = "0x48FEB0", Offset = "0x48F2B0", VA = "0x1048FEB0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x48FF20", Offset = "0x48F320", VA = "0x1048FF20", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x48FE00", Offset = "0x48F200", VA = "0x1048FE00")]
		private void HandleSelfFittingAlongAxis(int axis)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x48FFB0", Offset = "0x48F3B0", VA = "0x1048FFB0", Slot = "19")]
		public virtual void SetLayoutHorizontal()
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x490050", Offset = "0x48F450", VA = "0x10490050", Slot = "20")]
		public virtual void SetLayoutVertical()
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x48FF30", Offset = "0x48F330", VA = "0x1048FF30")]
		protected void SetDirty()
		{
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C9")]
		[SerializeField]
		protected ContentSizeFitter.FitMode m_HorizontalFit;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CA")]
		[SerializeField]
		protected ContentSizeFitter.FitMode m_VerticalFit;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000CB")]
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000CC")]
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x0200003E RID: 62
		[Token(Token = "0x2000096")]
		public enum FitMode
		{
			// Token: 0x04000147 RID: 327
			[Token(Token = "0x400029F")]
			Unconstrained,
			// Token: 0x04000148 RID: 328
			[Token(Token = "0x40002A0")]
			MinSize,
			// Token: 0x04000149 RID: 329
			[Token(Token = "0x40002A1")]
			PreferredSize
		}
	}
}
