using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x02000054 RID: 84
	[Token(Token = "0x200002B")]
	public abstract class MaskableGraphic : Graphic, IClippable, IMaskable, IMaterialModifier
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C4")]
		public MaskableGraphic.CullStateChangedEvent onCullStateChanged
		{
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002D2")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00003408 File Offset: 0x00001608
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C5")]
		public bool maskable
		{
			[Token(Token = "0x60002D3")]
			[Address(RVA = "0x210A70", Offset = "0x20FE70", VA = "0x10210A70")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002D4")]
			[Address(RVA = "0x8E0DD0", Offset = "0x8E01D0", VA = "0x108E0DD0")]
			set
			{
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00003420 File Offset: 0x00001620
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C6")]
		public bool isMaskingGraphic
		{
			[Token(Token = "0x60002D5")]
			[Address(RVA = "0x8E0990", Offset = "0x8DFD90", VA = "0x108E0990")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002D6")]
			[Address(RVA = "0x8E0DB0", Offset = "0x8E01B0", VA = "0x108E0DB0")]
			set
			{
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x8E01C0", Offset = "0x8DF5C0", VA = "0x108E01C0", Slot = "58")]
		public virtual Material GetModifiedMaterial(Material baseMaterial)
		{
			return null;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x8E0150", Offset = "0x8DF550", VA = "0x108E0150", Slot = "59")]
		public virtual void Cull(Rect clipRect, bool validRect)
		{
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x8E0830", Offset = "0x8DFC30", VA = "0x108E0830")]
		private void UpdateCull(bool cull)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x8E04C0", Offset = "0x8DF8C0", VA = "0x108E04C0", Slot = "60")]
		public virtual void SetClipRect(Rect clipRect, bool validRect)
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x8E0510", Offset = "0x8DF910", VA = "0x108E0510", Slot = "61")]
		public virtual void SetClipSoftness(Vector2 clipSoftness)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x8E0390", Offset = "0x8DF790", VA = "0x108E0390", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x8E02F0", Offset = "0x8DF6F0", VA = "0x108E02F0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x8E03E0", Offset = "0x8DF7E0", VA = "0x108E03E0", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "62")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x28880", Offset = "0x27C80")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x28880", Offset = "0x27C80")]
		public virtual void ParentMaskStateChanged()
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x8E02A0", Offset = "0x8DF6A0", VA = "0x108E02A0", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x170000C7")]
		private Rect rootCanvasRect
		{
			[Token(Token = "0x60002E1")]
			[Address(RVA = "0x8E09A0", Offset = "0x8DFDA0", VA = "0x108E09A0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0x8E0550", Offset = "0x8DF950", VA = "0x108E0550")]
		private void UpdateClipParent()
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0x8E0430", Offset = "0x8DF830", VA = "0x108E0430", Slot = "63")]
		public virtual void RecalculateClipping()
		{
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x8E0440", Offset = "0x8DF840", VA = "0x108E0440", Slot = "64")]
		public virtual void RecalculateMasking()
		{
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x8E08E0", Offset = "0x8DFCE0", VA = "0x108E08E0")]
		protected MaskableGraphic()
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x8E0540", Offset = "0x8DF940", VA = "0x108E0540", Slot = "50")]
		GameObject IClippable.get_gameObject()
		{
			return null;
		}

		// Token: 0x0400018D RID: 397
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000F2")]
		[NonSerialized]
		protected bool m_ShouldRecalculateStencil;

		// Token: 0x0400018E RID: 398
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000F3")]
		[NonSerialized]
		protected Material m_MaskMaterial;

		// Token: 0x0400018F RID: 399
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000F4")]
		[NonSerialized]
		private RectMask2D m_ParentMask;

		// Token: 0x04000190 RID: 400
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000F5")]
		[SerializeField]
		private bool m_Maskable;

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x5D")]
		[Token(Token = "0x40000F6")]
		private bool m_IsMaskingGraphic;

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x5E")]
		[Token(Token = "0x40000F7")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x28880", Offset = "0x27C80")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x28880", Offset = "0x27C80")]
		[NonSerialized]
		protected bool m_IncludeForMasking;

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000F8")]
		[SerializeField]
		private MaskableGraphic.CullStateChangedEvent m_OnCullStateChanged;

		// Token: 0x04000194 RID: 404
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000F9")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x288F0", Offset = "0x27CF0")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x288F0", Offset = "0x27CF0")]
		[NonSerialized]
		protected bool m_ShouldRecalculate;

		// Token: 0x04000195 RID: 405
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000FA")]
		[NonSerialized]
		protected int m_StencilValue;

		// Token: 0x04000196 RID: 406
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000FB")]
		private readonly Vector3[] m_Corners;

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x200009D")]
		[Serializable]
		public class CullStateChangedEvent : UnityEvent<bool>
		{
			// Token: 0x0600033E RID: 830 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000679")]
			[Address(RVA = "0x8DABB0", Offset = "0x8D9FB0", VA = "0x108DABB0")]
			public CullStateChangedEvent()
			{
			}
		}
	}
}
