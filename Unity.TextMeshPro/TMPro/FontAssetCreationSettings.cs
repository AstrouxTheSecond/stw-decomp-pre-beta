using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200001D")]
	[Serializable]
	public struct FontAssetCreationSettings
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x2B08B0", Offset = "0x2AFCB0", VA = "0x102B08B0")]
		internal FontAssetCreationSettings(string sourceFontFileGUID, int pointSize, int pointSizeSamplingMode, int padding, int packingMode, int atlasWidth, int atlasHeight, int characterSelectionMode, string characterSet, int renderMode)
		{
		}

		// Token: 0x04000106 RID: 262
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DB")]
		public string sourceFontFileName;

		// Token: 0x04000107 RID: 263
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000DC")]
		public string sourceFontFileGUID;

		// Token: 0x04000108 RID: 264
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000DD")]
		public int pointSizeSamplingMode;

		// Token: 0x04000109 RID: 265
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000DE")]
		public int pointSize;

		// Token: 0x0400010A RID: 266
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DF")]
		public int padding;

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000E0")]
		public int packingMode;

		// Token: 0x0400010C RID: 268
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E1")]
		public int atlasWidth;

		// Token: 0x0400010D RID: 269
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000E2")]
		public int atlasHeight;

		// Token: 0x0400010E RID: 270
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000E3")]
		public int characterSetSelectionMode;

		// Token: 0x0400010F RID: 271
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000E4")]
		public string characterSequence;

		// Token: 0x04000110 RID: 272
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000E5")]
		public string referencedFontAssetGUID;

		// Token: 0x04000111 RID: 273
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000E6")]
		public string referencedTextAssetGUID;

		// Token: 0x04000112 RID: 274
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000E7")]
		public int fontStyle;

		// Token: 0x04000113 RID: 275
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000E8")]
		public float fontStyleModifier;

		// Token: 0x04000114 RID: 276
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000E9")]
		public int renderMode;

		// Token: 0x04000115 RID: 277
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000EA")]
		public bool includeFontFeatures;
	}
}
