using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Rendering;

namespace UnityEngine.UI
{
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x2000038")]
	public static class StencilMaterial
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x2D290", Offset = "0x2C690")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x2D290", Offset = "0x2C690")]
		public static Material Add(Material baseMat, int stencilID)
		{
			return null;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x1028420", Offset = "0x1027820", VA = "0x11028420")]
		public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask)
		{
			return null;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x1028490", Offset = "0x1027890", VA = "0x11028490")]
		public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask, int readMask, int writeMask)
		{
			return null;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000415")]
		[Address(RVA = "0x1028CE0", Offset = "0x10280E0", VA = "0x11028CE0")]
		public static void Remove(Material customMat)
		{
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x1028BF0", Offset = "0x1027FF0", VA = "0x11028BF0")]
		public static void ClearAll()
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x1028E60", Offset = "0x1028260", VA = "0x11028E60")]
		static StencilMaterial()
		{
		}

		// Token: 0x0400022D RID: 557
		[Token(Token = "0x4000164")]
		private static List<StencilMaterial.MatEntry> m_List;

		// Token: 0x02000070 RID: 112
		[Token(Token = "0x20000AB")]
		private class MatEntry
		{
			// Token: 0x06000479 RID: 1145 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000683")]
			[Address(RVA = "0x10282C0", Offset = "0x10276C0", VA = "0x110282C0")]
			public MatEntry()
			{
			}

			// Token: 0x0400022E RID: 558
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002EE")]
			public Material baseMat;

			// Token: 0x0400022F RID: 559
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002EF")]
			public Material customMat;

			// Token: 0x04000230 RID: 560
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40002F0")]
			public int count;

			// Token: 0x04000231 RID: 561
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40002F1")]
			public int stencilId;

			// Token: 0x04000232 RID: 562
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40002F2")]
			public StencilOp operation;

			// Token: 0x04000233 RID: 563
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40002F3")]
			public CompareFunction compareFunction;

			// Token: 0x04000234 RID: 564
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40002F4")]
			public int readMask;

			// Token: 0x04000235 RID: 565
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40002F5")]
			public int writeMask;

			// Token: 0x04000236 RID: 566
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40002F6")]
			public bool useAlphaClip;

			// Token: 0x04000237 RID: 567
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40002F7")]
			public ColorWriteMask colorMask;
		}
	}
}
