using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000081 RID: 129
	[Token(Token = "0x2000081")]
	internal sealed class InvocationExpressionN : InvocationExpression
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0xA0E440", Offset = "0xA0D840", VA = "0x10A0E440")]
		public InvocationExpressionN(Expression lambda, IReadOnlyList<Expression> arguments, Type returnType)
		{
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0xA0E390", Offset = "0xA0D790", VA = "0x10A0E390", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x17000088")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60003ED")]
			[Address(RVA = "0xA0E4B0", Offset = "0xA0D8B0", VA = "0x10A0E4B0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0xA0E3E0", Offset = "0xA0D7E0", VA = "0x10A0E3E0", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400014B")]
		private IReadOnlyList<Expression> _arguments;
	}
}
