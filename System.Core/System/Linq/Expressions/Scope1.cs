using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000066 RID: 102
	[Token(Token = "0x2000066")]
	internal sealed class Scope1 : ScopeExpression
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0xFE26D0", Offset = "0xFE1AD0", VA = "0x10FE26D0")]
		internal Scope1(IReadOnlyList<ParameterExpression> variables, Expression body)
		{
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0xFE26D0", Offset = "0xFE1AD0", VA = "0x10FE26D0")]
		private Scope1(IReadOnlyList<ParameterExpression> variables, object body)
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0xFE2520", Offset = "0xFE1920", VA = "0x10FE2520", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x17000058")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x60002AA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0xFE2580", Offset = "0xFE1980", VA = "0x10FE2580", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0xFE25A0", Offset = "0xFE19A0", VA = "0x10FE25A0", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C9")]
		private object _body;
	}
}
