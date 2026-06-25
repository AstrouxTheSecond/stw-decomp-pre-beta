using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000064 RID: 100
	[Token(Token = "0x2000064")]
	internal class BlockN : BlockExpression
	{
		// Token: 0x0600029E RID: 670 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x451BD0", Offset = "0x450FD0", VA = "0x10451BD0")]
		internal BlockN(IReadOnlyList<Expression> expressions)
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x451AB0", Offset = "0x450EB0", VA = "0x10451AB0", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x17000056")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x60002A0")]
			[Address(RVA = "0x451C30", Offset = "0x451030", VA = "0x10451C30", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x451B00", Offset = "0x450F00", VA = "0x10451B00", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x451B40", Offset = "0x450F40", VA = "0x10451B40", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C7")]
		private IReadOnlyList<Expression> _expressions;
	}
}
