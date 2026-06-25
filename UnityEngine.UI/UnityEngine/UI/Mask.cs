using System;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000029")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x27480", Offset = "0x26880")]
	[RequireComponent(typeof(RectTransform))]
	public class Mask : UIBehaviour, ICanvasRaycastFilter, IMaterialModifier
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		public RectTransform rectTransform
		{
			[Token(Token = "0x60002BE")]
			[Address(RVA = "0x8E0000", Offset = "0x8DF400", VA = "0x108E0000")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C2")]
		public bool showMaskGraphic
		{
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0x8E0050", Offset = "0x8DF450", VA = "0x108E0050")]
			set
			{
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C3")]
		public Graphic graphic
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x8DFFB0", Offset = "0x8DF3B0", VA = "0x108DFFB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x8DFF90", Offset = "0x8DF390", VA = "0x108DFF90")]
		protected Mask()
		{
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x8DF980", Offset = "0x8DED80", VA = "0x108DF980", Slot = "19")]
		public virtual bool MaskEnabled()
		{
			return default(bool);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		[Obsolete]
		public virtual void OnSiblingGraphicEnabledDisabled()
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x8DFD30", Offset = "0x8DF130", VA = "0x108DFD30", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x8DFA30", Offset = "0x8DEE30", VA = "0x108DFA30", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x8DF8D0", Offset = "0x8DECD0", VA = "0x108DF8D0", Slot = "21")]
		public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return default(bool);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x8DF660", Offset = "0x8DEA60", VA = "0x108DF660", Slot = "22")]
		public virtual Material GetModifiedMaterial(Material baseMaterial)
		{
			return null;
		}

		// Token: 0x04000188 RID: 392
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000ED")]
		[NonSerialized]
		private RectTransform m_RectTransform;

		// Token: 0x04000189 RID: 393
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000EE")]
		[SerializeField]
		private bool m_ShowMaskGraphic;

		// Token: 0x0400018A RID: 394
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000EF")]
		[NonSerialized]
		private Graphic m_Graphic;

		// Token: 0x0400018B RID: 395
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000F0")]
		[NonSerialized]
		private Material m_MaskMaterial;

		// Token: 0x0400018C RID: 396
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000F1")]
		[NonSerialized]
		private Material m_UnmaskMaterial;
	}
}
