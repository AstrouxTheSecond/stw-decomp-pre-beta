using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200005C RID: 92
	[Token(Token = "0x2000031")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x28CD0", Offset = "0x280D0")]
	[RequireComponent(typeof(RectTransform))]
	public class RectMask2D : UIBehaviour, IClipper, ICanvasRaycastFilter
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000034E0 File Offset: 0x000016E0
		// (set) Token: 0x0600035A RID: 858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D1")]
		public Vector4 padding
		{
			[Token(Token = "0x6000301")]
			[Address(RVA = "0x31F670", Offset = "0x31EA70", VA = "0x1031F670")]
			get
			{
				return default(Vector4);
			}
			[Token(Token = "0x6000302")]
			[Address(RVA = "0x8E3F70", Offset = "0x8E3370", VA = "0x108E3F70")]
			set
			{
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600035B RID: 859 RVA: 0x000034F8 File Offset: 0x000016F8
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D2")]
		public Vector2Int softness
		{
			[Token(Token = "0x6000303")]
			[Address(RVA = "0x8E3F60", Offset = "0x8E3360", VA = "0x108E3F60")]
			get
			{
				return default(Vector2Int);
			}
			[Token(Token = "0x6000304")]
			[Address(RVA = "0x8E3F90", Offset = "0x8E3390", VA = "0x108E3F90")]
			set
			{
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D3")]
		private Canvas Canvas
		{
			[Token(Token = "0x6000305")]
			[Address(RVA = "0x8E3BD0", Offset = "0x8E2FD0", VA = "0x108E3BD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x170000D4")]
		public Rect canvasRect
		{
			[Token(Token = "0x6000306")]
			[Address(RVA = "0x8E3CE0", Offset = "0x8E30E0", VA = "0x108E3CE0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		public RectTransform rectTransform
		{
			[Token(Token = "0x6000307")]
			[Address(RVA = "0x8E3D60", Offset = "0x8E3160", VA = "0x108E3D60")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000308")]
		[Address(RVA = "0x8E3AD0", Offset = "0x8E2ED0", VA = "0x108E3AD0")]
		protected RectMask2D()
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x8E2F40", Offset = "0x8E2340", VA = "0x108E2F40", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x8E2EB0", Offset = "0x8E22B0", VA = "0x108E2EB0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x8E2DC0", Offset = "0x8E21C0", VA = "0x108E2DC0", Slot = "19")]
		public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return default(bool);
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x170000D6")]
		private Rect rootCanvasRect
		{
			[Token(Token = "0x600030C")]
			[Address(RVA = "0x8E3DB0", Offset = "0x8E31B0", VA = "0x108E3DB0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x8E2F90", Offset = "0x8E2390", VA = "0x108E2F90", Slot = "20")]
		public virtual void PerformClipping()
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x8E3830", Offset = "0x8E2C30", VA = "0x108E3830", Slot = "21")]
		public virtual void UpdateClipSoftness()
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x8E2CE0", Offset = "0x8E20E0", VA = "0x108E2CE0")]
		public void AddClippable(IClippable clippable)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x8E3730", Offset = "0x8E2B30", VA = "0x108E3730")]
		public void RemoveClippable(IClippable clippable)
		{
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x8E2F70", Offset = "0x8E2370", VA = "0x108E2F70", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x8E2E90", Offset = "0x8E2290", VA = "0x108E2E90", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000103")]
		[NonSerialized]
		private readonly RectangularVertexClipper m_VertexClipper;

		// Token: 0x040001A5 RID: 421
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000104")]
		[NonSerialized]
		private RectTransform m_RectTransform;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000105")]
		[NonSerialized]
		private HashSet<MaskableGraphic> m_MaskableTargets;

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000106")]
		[NonSerialized]
		private HashSet<IClippable> m_ClipTargets;

		// Token: 0x040001A8 RID: 424
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000107")]
		[NonSerialized]
		private bool m_ShouldRecalculateClipRects;

		// Token: 0x040001A9 RID: 425
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000108")]
		[NonSerialized]
		private List<RectMask2D> m_Clippers;

		// Token: 0x040001AA RID: 426
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000109")]
		[NonSerialized]
		private Rect m_LastClipRectCanvasSpace;

		// Token: 0x040001AB RID: 427
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400010A")]
		[NonSerialized]
		private bool m_ForceClip;

		// Token: 0x040001AC RID: 428
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400010B")]
		[SerializeField]
		private Vector4 m_Padding;

		// Token: 0x040001AD RID: 429
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400010C")]
		[SerializeField]
		private Vector2Int m_Softness;

		// Token: 0x040001AE RID: 430
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400010D")]
		[NonSerialized]
		private Canvas m_Canvas;

		// Token: 0x040001AF RID: 431
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400010E")]
		private Vector3[] m_Corners;
	}
}
