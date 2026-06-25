using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	public struct TextGenerationSettings
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1068050", Offset = "0x1067450", VA = "0x11068050")]
		private bool CompareColors(Color left, Color right)
		{
			return default(bool);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1068190", Offset = "0x1067590", VA = "0x11068190")]
		private bool CompareVector2(Vector2 left, Vector2 right)
		{
			return default(bool);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1068240", Offset = "0x1067640", VA = "0x11068240")]
		public bool Equals(TextGenerationSettings other)
		{
			return default(bool);
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000B")]
		public Font font;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400000C")]
		public Color color;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000D")]
		public int fontSize;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000E")]
		public float lineSpacing;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400000F")]
		public bool richText;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000010")]
		public float scaleFactor;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000011")]
		public FontStyle fontStyle;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000012")]
		public TextAnchor textAnchor;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000013")]
		public bool alignByGeometry;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4000014")]
		public bool resizeTextForBestFit;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000015")]
		public int resizeTextMinSize;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000016")]
		public int resizeTextMaxSize;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000017")]
		public bool updateBounds;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000018")]
		public VerticalWrapMode verticalOverflow;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000019")]
		public HorizontalWrapMode horizontalOverflow;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400001A")]
		public Vector2 generationExtents;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400001B")]
		public Vector2 pivot;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400001C")]
		public bool generateOutOfBounds;
	}
}
