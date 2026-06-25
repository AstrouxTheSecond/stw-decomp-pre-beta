using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x200001A")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Canvas))]
	[Attribute(Name = "AddComponentMenu", RVA = "0x25FD0", Offset = "0x253D0")]
	public class CanvasScaler : UIBehaviour
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00002CD0 File Offset: 0x00000ED0
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008A")]
		public CanvasScaler.ScaleMode uiScaleMode
		{
			[Token(Token = "0x60001FB")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return CanvasScaler.ScaleMode.ConstantPixelSize;
			}
			[Token(Token = "0x60001FC")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008B")]
		public float referencePixelsPerUnit
		{
			[Token(Token = "0x60001FD")]
			[Address(RVA = "0x48B3C0", Offset = "0x48A7C0", VA = "0x1048B3C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60001FE")]
			[Address(RVA = "0x48DA90", Offset = "0x48CE90", VA = "0x1048DA90")]
			set
			{
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00002D00 File Offset: 0x00000F00
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008C")]
		public float scaleFactor
		{
			[Token(Token = "0x60001FF")]
			[Address(RVA = "0x48D9B0", Offset = "0x48CDB0", VA = "0x1048D9B0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000200")]
			[Address(RVA = "0x48DBA0", Offset = "0x48CFA0", VA = "0x1048DBA0")]
			set
			{
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00002D18 File Offset: 0x00000F18
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008D")]
		public Vector2 referenceResolution
		{
			[Token(Token = "0x6000201")]
			[Address(RVA = "0x48D980", Offset = "0x48CD80", VA = "0x1048D980")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000202")]
			[Address(RVA = "0x48DAB0", Offset = "0x48CEB0", VA = "0x1048DAB0")]
			set
			{
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00002D30 File Offset: 0x00000F30
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008E")]
		public CanvasScaler.ScreenMatchMode screenMatchMode
		{
			[Token(Token = "0x6000203")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			}
			[Token(Token = "0x6000204")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700008F")]
		public float matchWidthOrHeight
		{
			[Token(Token = "0x6000205")]
			[Address(RVA = "0x19BA80", Offset = "0x19AE80", VA = "0x1019BA80")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000206")]
			[Address(RVA = "0x48DA70", Offset = "0x48CE70", VA = "0x1048DA70")]
			set
			{
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000090")]
		public CanvasScaler.Unit physicalUnit
		{
			[Token(Token = "0x6000207")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return CanvasScaler.Unit.Centimeters;
			}
			[Token(Token = "0x6000208")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00002D78 File Offset: 0x00000F78
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000091")]
		public float fallbackScreenDPI
		{
			[Token(Token = "0x6000209")]
			[Address(RVA = "0x1A2600", Offset = "0x1A1A00", VA = "0x101A2600")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600020A")]
			[Address(RVA = "0x48DA50", Offset = "0x48CE50", VA = "0x1048DA50")]
			set
			{
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00002D90 File Offset: 0x00000F90
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000092")]
		public float defaultSpriteDPI
		{
			[Token(Token = "0x600020B")]
			[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600020C")]
			[Address(RVA = "0x48D9C0", Offset = "0x48CDC0", VA = "0x1048D9C0")]
			set
			{
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00002DA8 File Offset: 0x00000FA8
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000093")]
		public float dynamicPixelsPerUnit
		{
			[Token(Token = "0x600020D")]
			[Address(RVA = "0x1A2630", Offset = "0x1A1A30", VA = "0x101A2630")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600020E")]
			[Address(RVA = "0x48DA30", Offset = "0x48CE30", VA = "0x1048DA30")]
			set
			{
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x48D8F0", Offset = "0x48CCF0", VA = "0x1048D8F0")]
		protected CanvasScaler()
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x48D7D0", Offset = "0x48CBD0", VA = "0x1048D7D0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x48D040", Offset = "0x48C440", VA = "0x1048D040")]
		private void Canvas_preWillRenderCanvases()
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x48D710", Offset = "0x48CB10", VA = "0x1048D710", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x48D620", Offset = "0x48CA20", VA = "0x1048D620", Slot = "17")]
		protected virtual void Handle()
		{
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x48D5A0", Offset = "0x48C9A0", VA = "0x1048D5A0", Slot = "18")]
		protected virtual void HandleWorldCanvas()
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x48D170", Offset = "0x48C570", VA = "0x1048D170", Slot = "19")]
		protected virtual void HandleConstantPixelSize()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x48D1F0", Offset = "0x48C5F0", VA = "0x1048D1F0", Slot = "20")]
		protected virtual void HandleScaleWithScreenSize()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x48D060", Offset = "0x48C460", VA = "0x1048D060", Slot = "21")]
		protected virtual void HandleConstantPhysicalSize()
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x48D8A0", Offset = "0x48CCA0", VA = "0x1048D8A0")]
		protected void SetScaleFactor(float scaleFactor)
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x48D850", Offset = "0x48CC50", VA = "0x1048D850")]
		protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit)
		{
		}

		// Token: 0x04000126 RID: 294
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BB")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x260A0", Offset = "0x254A0")]
		private CanvasScaler.ScaleMode m_UiScaleMode;

		// Token: 0x04000127 RID: 295
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BC")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26110", Offset = "0x25510")]
		protected float m_ReferencePixelsPerUnit;

		// Token: 0x04000128 RID: 296
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000BD")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26250", Offset = "0x25650")]
		protected float m_ScaleFactor;

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000BE")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26290", Offset = "0x25690")]
		protected Vector2 m_ReferenceResolution;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000BF")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26330", Offset = "0x25730")]
		protected CanvasScaler.ScreenMatchMode m_ScreenMatchMode;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000C0")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x263B0", Offset = "0x257B0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x263B0", Offset = "0x257B0")]
		protected float m_MatchWidthOrHeight;

		// Token: 0x0400012C RID: 300
		[Token(Token = "0x40000C1")]
		private const float kLogBase = 2f;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C2")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26410", Offset = "0x25810")]
		protected CanvasScaler.Unit m_PhysicalUnit;

		// Token: 0x0400012E RID: 302
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000C3")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26490", Offset = "0x25890")]
		protected float m_FallbackScreenDPI;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C4")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x26560", Offset = "0x25960")]
		protected float m_DefaultSpriteDPI;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000C5")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x265E0", Offset = "0x259E0")]
		protected float m_DynamicPixelsPerUnit;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C6")]
		private Canvas m_Canvas;

		// Token: 0x04000132 RID: 306
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C7")]
		[NonSerialized]
		private float m_PrevScaleFactor;

		// Token: 0x04000133 RID: 307
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C8")]
		[NonSerialized]
		private float m_PrevReferencePixelsPerUnit;

		// Token: 0x0200003A RID: 58
		[Token(Token = "0x2000093")]
		public enum ScaleMode
		{
			// Token: 0x04000135 RID: 309
			[Token(Token = "0x4000291")]
			ConstantPixelSize,
			// Token: 0x04000136 RID: 310
			[Token(Token = "0x4000292")]
			ScaleWithScreenSize,
			// Token: 0x04000137 RID: 311
			[Token(Token = "0x4000293")]
			ConstantPhysicalSize
		}

		// Token: 0x0200003B RID: 59
		[Token(Token = "0x2000094")]
		public enum ScreenMatchMode
		{
			// Token: 0x04000139 RID: 313
			[Token(Token = "0x4000295")]
			MatchWidthOrHeight,
			// Token: 0x0400013A RID: 314
			[Token(Token = "0x4000296")]
			Expand,
			// Token: 0x0400013B RID: 315
			[Token(Token = "0x4000297")]
			Shrink
		}

		// Token: 0x0200003C RID: 60
		[Token(Token = "0x2000095")]
		public enum Unit
		{
			// Token: 0x0400013D RID: 317
			[Token(Token = "0x4000299")]
			Centimeters,
			// Token: 0x0400013E RID: 318
			[Token(Token = "0x400029A")]
			Millimeters,
			// Token: 0x0400013F RID: 319
			[Token(Token = "0x400029B")]
			Inches,
			// Token: 0x04000140 RID: 320
			[Token(Token = "0x400029C")]
			Points,
			// Token: 0x04000141 RID: 321
			[Token(Token = "0x400029D")]
			Picas
		}
	}
}
