using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200006E RID: 110
	[Token(Token = "0x200006E")]
	internal static class ConstantCheck
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x452A10", Offset = "0x451E10", VA = "0x10452A10")]
		internal static AnalyzeTypeIsResult AnalyzeTypeIs(TypeBinaryExpression typeIs)
		{
			return AnalyzeTypeIsResult.KnownFalse;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x452A40", Offset = "0x451E40", VA = "0x10452A40")]
		private static AnalyzeTypeIsResult AnalyzeTypeIs(Expression operand, Type testType)
		{
			return AnalyzeTypeIsResult.KnownFalse;
		}
	}
}
