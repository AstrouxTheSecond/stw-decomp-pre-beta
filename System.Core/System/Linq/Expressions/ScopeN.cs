using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000067 RID: 103
	[Token(Token = "0x2000067")]
	internal class ScopeN : ScopeExpression
	{
		// Token: 0x060002AD RID: 685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0xFE26D0", Offset = "0xFE1AD0", VA = "0x10FE26D0")]
		internal ScopeN(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> body)
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		protected IReadOnlyList<Expression> Body
		{
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0xFE27D0", Offset = "0xFE1BD0", VA = "0x10FE27D0", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x1700005A")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x60002B0")]
			[Address(RVA = "0xFE2970", Offset = "0xFE1D70", VA = "0x10FE2970", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0xFE2820", Offset = "0xFE1C20", VA = "0x10FE2820", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0xFE2860", Offset = "0xFE1C60", VA = "0x10FE2860", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000CA")]
		private IReadOnlyList<Expression> _body;
	}
}
