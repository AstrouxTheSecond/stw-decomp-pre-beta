using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	internal class FullConditionalExpression : ConditionalExpression
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x9BE830", Offset = "0x9BDC30", VA = "0x109BE830")]
		internal FullConditionalExpression(Expression test, Expression ifTrue, Expression ifFalse)
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "10")]
		internal override Expression GetFalse()
		{
			return null;
		}

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DD")]
		private readonly Expression _false;
	}
}
