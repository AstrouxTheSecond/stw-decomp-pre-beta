using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x0200005B RID: 91
	[Token(Token = "0x2000030")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x28B30", Offset = "0x27F30")]
	public class RawImage : MaskableGraphic
	{
		// Token: 0x06000350 RID: 848 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x8E2030", Offset = "0x8E1430", VA = "0x108E2030")]
		protected RawImage()
		{
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CE")]
		public override Texture mainTexture
		{
			[Token(Token = "0x60002F9")]
			[Address(RVA = "0x8E2130", Offset = "0x8E1530", VA = "0x108E2130", Slot = "35")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000CF")]
		public Texture texture
		{
			[Token(Token = "0x60002FA")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FB")]
			[Address(RVA = "0x8E22B0", Offset = "0x8E16B0", VA = "0x108E22B0")]
			set
			{
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000354 RID: 852 RVA: 0x000034C8 File Offset: 0x000016C8
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D0")]
		public Rect uvRect
		{
			[Token(Token = "0x60002FC")]
			[Address(RVA = "0x8E2290", Offset = "0x8E1690", VA = "0x108E2290")]
			get
			{
				return default(Rect);
			}
			[Token(Token = "0x60002FD")]
			[Address(RVA = "0x8E2340", Offset = "0x8E1740", VA = "0x108E2340")]
			set
			{
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x8E1E70", Offset = "0x8E1270", VA = "0x108E1E70", Slot = "45")]
		public override void SetNativeSize()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x8E1940", Offset = "0x8E0D40", VA = "0x108E1940", Slot = "44")]
		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x808A50", Offset = "0x807E50", VA = "0x10808A50", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000101")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x28B90", Offset = "0x27F90")]
		private Texture m_Texture;

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000102")]
		[SerializeField]
		private Rect m_UVRect;
	}
}
