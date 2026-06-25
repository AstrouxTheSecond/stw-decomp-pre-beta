using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000063 RID: 99
	[Token(Token = "0x2000063")]
	internal sealed class Block5 : BlockExpression
	{
		// Token: 0x06000299 RID: 665 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x4511B0", Offset = "0x4505B0", VA = "0x104511B0")]
		internal Block5(Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x451030", Offset = "0x450430", VA = "0x10451030", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x17000055")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x600029B")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x450BA0", Offset = "0x44FFA0", VA = "0x10450BA0", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x4510D0", Offset = "0x4504D0", VA = "0x104510D0", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C2")]
		private object _arg0;

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C3")]
		private readonly Expression _arg1;

		// Token: 0x040000C4 RID: 196
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C4")]
		private readonly Expression _arg2;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000C5")]
		private readonly Expression _arg3;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C6")]
		private readonly Expression _arg4;
	}
}
