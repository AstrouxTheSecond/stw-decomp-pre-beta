using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x200001B")]
	[Serializable]
	public class FaceInfo_Legacy
	{
		// Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FaceInfo_Legacy()
		{
		}

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C6")]
		public string Name;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C7")]
		public float PointSize;

		// Token: 0x040000F3 RID: 243
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C8")]
		public float Scale;

		// Token: 0x040000F4 RID: 244
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000C9")]
		public int CharacterCount;

		// Token: 0x040000F5 RID: 245
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000CA")]
		public float LineHeight;

		// Token: 0x040000F6 RID: 246
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000CB")]
		public float Baseline;

		// Token: 0x040000F7 RID: 247
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000CC")]
		public float Ascender;

		// Token: 0x040000F8 RID: 248
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000CD")]
		public float CapHeight;

		// Token: 0x040000F9 RID: 249
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000CE")]
		public float Descender;

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000CF")]
		public float CenterLine;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D0")]
		public float SuperscriptOffset;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000D1")]
		public float SubscriptOffset;

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D2")]
		public float SubSize;

		// Token: 0x040000FE RID: 254
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000D3")]
		public float Underline;

		// Token: 0x040000FF RID: 255
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000D4")]
		public float UnderlineThickness;

		// Token: 0x04000100 RID: 256
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000D5")]
		public float strikethrough;

		// Token: 0x04000101 RID: 257
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000D6")]
		public float strikethroughThickness;

		// Token: 0x04000102 RID: 258
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000D7")]
		public float TabWidth;

		// Token: 0x04000103 RID: 259
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000D8")]
		public float Padding;

		// Token: 0x04000104 RID: 260
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000D9")]
		public float AtlasWidth;

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000DA")]
		public float AtlasHeight;
	}
}
