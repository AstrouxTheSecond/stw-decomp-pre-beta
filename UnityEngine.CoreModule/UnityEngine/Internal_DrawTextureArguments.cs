using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000051 RID: 81
	[Token(Token = "0x2000051")]
	[VisibleToOtherModules]
	internal struct Internal_DrawTextureArguments
	{
		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AF")]
		public Rect screenRect;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B0")]
		public Rect sourceRect;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B1")]
		public int leftBorder;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000B2")]
		public int rightBorder;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B3")]
		public int topBorder;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000B4")]
		public int bottomBorder;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000B5")]
		public Color leftBorderColor;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000B6")]
		public Color rightBorderColor;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000B7")]
		public Color topBorderColor;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000B8")]
		public Color bottomBorderColor;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40000B9")]
		public Color color;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40000BA")]
		public Vector4 borderWidths;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40000BB")]
		public Vector4 cornerRadiuses;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40000BC")]
		public bool smoothCorners;

		// Token: 0x040000BD RID: 189
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40000BD")]
		public int pass;

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40000BE")]
		public Texture texture;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40000BF")]
		public Material mat;
	}
}
