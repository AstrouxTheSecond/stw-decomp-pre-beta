using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200018B RID: 395
	[Token(Token = "0x200018B")]
	internal struct InterpretedFrameInfo
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000859")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public InterpretedFrameInfo(string methodName, DebugInfo info)
		{
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085A")]
		[Address(RVA = "0x6D5270", Offset = "0x6D4670", VA = "0x106D5270", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000322 RID: 802
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000322")]
		private readonly string _methodName;

		// Token: 0x04000323 RID: 803
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000323")]
		private readonly DebugInfo _debugInfo;
	}
}
