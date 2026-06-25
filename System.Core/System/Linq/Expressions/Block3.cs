using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x2000061")]
	internal sealed class Block3 : BlockExpression
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x450E00", Offset = "0x450200", VA = "0x10450E00")]
		internal Block3(Expression arg0, Expression arg1, Expression arg2)
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x450CE0", Offset = "0x4500E0", VA = "0x10450CE0", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x17000053")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x6000291")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x450BA0", Offset = "0x44FFA0", VA = "0x10450BA0", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x450D60", Offset = "0x450160", VA = "0x10450D60", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000BB")]
		private object _arg0;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BC")]
		private readonly Expression _arg1;

		// Token: 0x040000BD RID: 189
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BD")]
		private readonly Expression _arg2;
	}
}
