using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.U2D
{
	// Token: 0x02000208 RID: 520
	[Token(Token = "0x2000208")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34790", Offset = "0x33B90")]
	internal struct SpriteIntermediateRendererInfo
	{
		// Token: 0x040005FA RID: 1530
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005FA")]
		public int SpriteID;

		// Token: 0x040005FB RID: 1531
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005FB")]
		public int TextureID;

		// Token: 0x040005FC RID: 1532
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005FC")]
		public int MaterialID;

		// Token: 0x040005FD RID: 1533
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005FD")]
		public Color Color;

		// Token: 0x040005FE RID: 1534
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005FE")]
		public Matrix4x4 Transform;

		// Token: 0x040005FF RID: 1535
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40005FF")]
		public Bounds Bounds;

		// Token: 0x04000600 RID: 1536
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000600")]
		public int Layer;

		// Token: 0x04000601 RID: 1537
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000601")]
		public int SortingLayer;

		// Token: 0x04000602 RID: 1538
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000602")]
		public int SortingOrder;

		// Token: 0x04000603 RID: 1539
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000603")]
		public ulong SceneCullingMask;

		// Token: 0x04000604 RID: 1540
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000604")]
		public IntPtr IndexData;

		// Token: 0x04000605 RID: 1541
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000605")]
		public IntPtr VertexData;

		// Token: 0x04000606 RID: 1542
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000606")]
		public int IndexCount;

		// Token: 0x04000607 RID: 1543
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000607")]
		public int VertexCount;

		// Token: 0x04000608 RID: 1544
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000608")]
		public int ShaderChannelMask;
	}
}
