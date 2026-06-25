using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro.SpriteAssetUtilities
{
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x2000074")]
	public class TexturePacker_JsonArray
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TexturePacker_JsonArray()
		{
		}

		// Token: 0x020000A7 RID: 167
		[Token(Token = "0x20000A8")]
		[Serializable]
		public struct SpriteFrame
		{
			// Token: 0x06000651 RID: 1617 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000651")]
			[Address(RVA = "0x2B5110", Offset = "0x2B4510", VA = "0x102B5110", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x04000609 RID: 1545
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060A")]
			public float x;

			// Token: 0x0400060A RID: 1546
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400060B")]
			public float y;

			// Token: 0x0400060B RID: 1547
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400060C")]
			public float w;

			// Token: 0x0400060C RID: 1548
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400060D")]
			public float h;
		}

		// Token: 0x020000A8 RID: 168
		[Token(Token = "0x20000A9")]
		[Serializable]
		public struct SpriteSize
		{
			// Token: 0x06000652 RID: 1618 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000652")]
			[Address(RVA = "0x2B53F0", Offset = "0x2B47F0", VA = "0x102B53F0", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x0400060D RID: 1549
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060E")]
			public float w;

			// Token: 0x0400060E RID: 1550
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400060F")]
			public float h;
		}

		// Token: 0x020000A9 RID: 169
		[Token(Token = "0x20000AA")]
		[Serializable]
		public struct Frame
		{
			// Token: 0x0400060F RID: 1551
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000610")]
			public string filename;

			// Token: 0x04000610 RID: 1552
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000611")]
			public TexturePacker_JsonArray.SpriteFrame frame;

			// Token: 0x04000611 RID: 1553
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000612")]
			public bool rotated;

			// Token: 0x04000612 RID: 1554
			[FieldOffset(Offset = "0x15")]
			[Token(Token = "0x4000613")]
			public bool trimmed;

			// Token: 0x04000613 RID: 1555
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000614")]
			public TexturePacker_JsonArray.SpriteFrame spriteSourceSize;

			// Token: 0x04000614 RID: 1556
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000615")]
			public TexturePacker_JsonArray.SpriteSize sourceSize;

			// Token: 0x04000615 RID: 1557
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000616")]
			public Vector2 pivot;
		}

		// Token: 0x020000AA RID: 170
		[Token(Token = "0x20000AB")]
		[Serializable]
		public struct Meta
		{
			// Token: 0x04000616 RID: 1558
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000617")]
			public string app;

			// Token: 0x04000617 RID: 1559
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000618")]
			public string version;

			// Token: 0x04000618 RID: 1560
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000619")]
			public string image;

			// Token: 0x04000619 RID: 1561
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400061A")]
			public string format;

			// Token: 0x0400061A RID: 1562
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400061B")]
			public TexturePacker_JsonArray.SpriteSize size;

			// Token: 0x0400061B RID: 1563
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400061C")]
			public float scale;

			// Token: 0x0400061C RID: 1564
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400061D")]
			public string smartupdate;
		}

		// Token: 0x020000AB RID: 171
		[Token(Token = "0x20000AC")]
		[Serializable]
		public class SpriteDataObject
		{
			// Token: 0x06000653 RID: 1619 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000653")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public SpriteDataObject()
			{
			}

			// Token: 0x0400061D RID: 1565
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400061E")]
			public List<TexturePacker_JsonArray.Frame> frames;

			// Token: 0x0400061E RID: 1566
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400061F")]
			public TexturePacker_JsonArray.Meta meta;
		}
	}
}
