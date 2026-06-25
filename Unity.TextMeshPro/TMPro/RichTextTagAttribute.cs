using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200006E")]
	public struct RichTextTagAttribute
	{
		// Token: 0x04000595 RID: 1429
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000500")]
		public int nameHashCode;

		// Token: 0x04000596 RID: 1430
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000501")]
		public int valueHashCode;

		// Token: 0x04000597 RID: 1431
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000502")]
		public TagValueType valueType;

		// Token: 0x04000598 RID: 1432
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000503")]
		public int valueStartIndex;

		// Token: 0x04000599 RID: 1433
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000504")]
		public int valueLength;

		// Token: 0x0400059A RID: 1434
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000505")]
		public TagUnitType unitType;
	}
}
