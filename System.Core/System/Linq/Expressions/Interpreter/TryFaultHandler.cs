using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000187 RID: 391
	[Token(Token = "0x2000187")]
	internal sealed class TryFaultHandler
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
		internal TryFaultHandler(int tryStart, int tryEnd, int finallyStart, int finallyEnd)
		{
		}

		// Token: 0x04000318 RID: 792
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000318")]
		internal readonly int TryStartIndex;

		// Token: 0x04000319 RID: 793
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000319")]
		internal readonly int TryEndIndex;

		// Token: 0x0400031A RID: 794
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031A")]
		internal readonly int FinallyStartIndex;

		// Token: 0x0400031B RID: 795
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400031B")]
		internal readonly int FinallyEndIndex;
	}
}
