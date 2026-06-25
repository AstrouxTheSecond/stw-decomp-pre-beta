using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000EB RID: 235
	[Token(Token = "0x20000EB")]
	internal abstract class IndexedBranchInstruction : Instruction
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public IndexedBranchInstruction(int labelIndex)
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x6D1130", Offset = "0x6D0530", VA = "0x106D1130")]
		public RuntimeLabel GetLabel(InterpretedFrame frame)
		{
			return default(RuntimeLabel);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x6D1190", Offset = "0x6D0590", VA = "0x106D1190", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000202")]
		internal readonly int _labelIndex;
	}
}
