using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000198 RID: 408
	[Token(Token = "0x2000198")]
	internal interface IBoxableInstruction
	{
		// Token: 0x060008E6 RID: 2278
		[Token(Token = "0x60008E6")]
		[Address(Slot = "0")]
		Instruction BoxIfIndexMatches(int index);
	}
}
