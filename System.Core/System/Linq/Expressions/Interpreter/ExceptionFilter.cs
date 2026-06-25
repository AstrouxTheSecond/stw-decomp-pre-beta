using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000184 RID: 388
	[Token(Token = "0x2000184")]
	internal sealed class ExceptionFilter
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000847")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		internal ExceptionFilter(int labelIndex, int start, int end)
		{
		}

		// Token: 0x0400030A RID: 778
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400030A")]
		public readonly int LabelIndex;

		// Token: 0x0400030B RID: 779
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400030B")]
		public readonly int StartIndex;

		// Token: 0x0400030C RID: 780
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400030C")]
		public readonly int EndIndex;
	}
}
