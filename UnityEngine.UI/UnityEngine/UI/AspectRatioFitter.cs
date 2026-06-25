using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000019")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x25D90", Offset = "0x25190")]
	[RequireComponent(typeof(RectTransform))]
	public class AspectRatioFitter : UIBehaviour, ILayoutSelfController, ILayoutController
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000087")]
		public AspectRatioFitter.AspectMode aspectMode
		{
			[Token(Token = "0x60001EB")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return AspectRatioFitter.AspectMode.None;
			}
			[Token(Token = "0x60001EC")]
			[Address(RVA = "0x48B440", Offset = "0x48A840", VA = "0x1048B440")]
			set
			{
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000088")]
		public float aspectRatio
		{
			[Token(Token = "0x60001ED")]
			[Address(RVA = "0x48B3C0", Offset = "0x48A7C0", VA = "0x1048B3C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60001EE")]
			[Address(RVA = "0x48B490", Offset = "0x48A890", VA = "0x1048B490")]
			set
			{
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000089")]
		private RectTransform rectTransform
		{
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0x48B3D0", Offset = "0x48A7D0", VA = "0x1048B3D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x48B3A0", Offset = "0x48A7A0", VA = "0x1048B3A0")]
		protected AspectRatioFitter()
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x48B050", Offset = "0x48A450", VA = "0x1048B050", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x48AFE0", Offset = "0x48A3E0", VA = "0x1048AFE0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x48B370", Offset = "0x48A770", VA = "0x1048B370", Slot = "19")]
		protected virtual void Update()
		{
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x48B050", Offset = "0x48A450", VA = "0x1048B050", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x48B060", Offset = "0x48A460", VA = "0x1048B060")]
		private void UpdateRect()
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x48AF20", Offset = "0x48A320", VA = "0x1048AF20")]
		private float GetSizeDeltaToProduceSize(float size, int axis)
		{
			return 0f;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x48AE40", Offset = "0x48A240", VA = "0x1048AE40")]
		private Vector2 GetParentSize()
		{
			return default(Vector2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		public virtual void SetLayoutHorizontal()
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		public virtual void SetLayoutVertical()
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x48B050", Offset = "0x48A450", VA = "0x1048B050")]
		protected void SetDirty()
		{
		}

		// Token: 0x0400011B RID: 283
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000B6")]
		[SerializeField]
		private AspectRatioFitter.AspectMode m_AspectMode;

		// Token: 0x0400011C RID: 284
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B7")]
		[SerializeField]
		private float m_AspectRatio;

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000B8")]
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B9")]
		private bool m_DelayedSetDirty;

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x40000BA")]
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x02000038 RID: 56
		[Token(Token = "0x2000092")]
		public enum AspectMode
		{
			// Token: 0x04000121 RID: 289
			[Token(Token = "0x400028B")]
			None,
			// Token: 0x04000122 RID: 290
			[Token(Token = "0x400028C")]
			WidthControlsHeight,
			// Token: 0x04000123 RID: 291
			[Token(Token = "0x400028D")]
			HeightControlsWidth,
			// Token: 0x04000124 RID: 292
			[Token(Token = "0x400028E")]
			FitInParent,
			// Token: 0x04000125 RID: 293
			[Token(Token = "0x400028F")]
			EnvelopeParent
		}
	}
}
