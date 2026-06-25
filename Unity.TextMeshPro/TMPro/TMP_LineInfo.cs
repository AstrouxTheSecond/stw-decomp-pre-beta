using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200002E")]
	public struct TMP_LineInfo
	{
		// Token: 0x040001CF RID: 463
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000171")]
		internal int controlCharacterCount;

		// Token: 0x040001D0 RID: 464
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000172")]
		public int characterCount;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000173")]
		public int visibleCharacterCount;

		// Token: 0x040001D2 RID: 466
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000174")]
		public int spaceCount;

		// Token: 0x040001D3 RID: 467
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000175")]
		public int wordCount;

		// Token: 0x040001D4 RID: 468
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000176")]
		public int firstCharacterIndex;

		// Token: 0x040001D5 RID: 469
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000177")]
		public int firstVisibleCharacterIndex;

		// Token: 0x040001D6 RID: 470
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000178")]
		public int lastCharacterIndex;

		// Token: 0x040001D7 RID: 471
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000179")]
		public int lastVisibleCharacterIndex;

		// Token: 0x040001D8 RID: 472
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400017A")]
		public float length;

		// Token: 0x040001D9 RID: 473
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400017B")]
		public float lineHeight;

		// Token: 0x040001DA RID: 474
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400017C")]
		public float ascender;

		// Token: 0x040001DB RID: 475
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400017D")]
		public float baseline;

		// Token: 0x040001DC RID: 476
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400017E")]
		public float descender;

		// Token: 0x040001DD RID: 477
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400017F")]
		public float maxAdvance;

		// Token: 0x040001DE RID: 478
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000180")]
		public float width;

		// Token: 0x040001DF RID: 479
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000181")]
		public float marginLeft;

		// Token: 0x040001E0 RID: 480
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000182")]
		public float marginRight;

		// Token: 0x040001E1 RID: 481
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000183")]
		public HorizontalAlignmentOptions alignment;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000184")]
		public Extents lineExtents;
	}
}
