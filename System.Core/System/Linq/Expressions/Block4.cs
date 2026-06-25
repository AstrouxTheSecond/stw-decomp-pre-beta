using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000062 RID: 98
	[Token(Token = "0x2000062")]
	internal sealed class Block4 : BlockExpression
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x450FC0", Offset = "0x4503C0", VA = "0x10450FC0")]
		internal Block4(Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x450E70", Offset = "0x450270", VA = "0x10450E70", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x17000054")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x6000296")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x450BA0", Offset = "0x44FFA0", VA = "0x10450BA0", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x450F00", Offset = "0x450300", VA = "0x10450F00", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000BE")]
		private object _arg0;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BF")]
		private readonly Expression _arg1;

		// Token: 0x040000C0 RID: 192
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C0")]
		private readonly Expression _arg2;

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000C1")]
		private readonly Expression _arg3;
	}
}
