using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200007E RID: 126
	[Token(Token = "0x200007E")]
	internal interface IParameterProvider
	{
		// Token: 0x060003D8 RID: 984
		[Token(Token = "0x60003D8")]
		[Address(Slot = "0")]
		ParameterExpression GetParameter(int index);

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003D9 RID: 985
		[Token(Token = "0x1700007E")]
		int ParameterCount { [Token(Token = "0x60003D9")] [Address(Slot = "1")] get; }
	}
}
