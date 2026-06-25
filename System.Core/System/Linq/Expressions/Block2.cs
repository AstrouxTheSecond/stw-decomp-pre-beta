using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000060 RID: 96
	[Token(Token = "0x2000060")]
	internal sealed class Block2 : BlockExpression
	{
		// Token: 0x0600028A RID: 650 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x450C80", Offset = "0x450080", VA = "0x10450C80")]
		internal Block2(Expression arg0, Expression arg1)
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x450B30", Offset = "0x44FF30", VA = "0x10450B30", Slot = "10")]
		internal override Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x17000052")]
		internal override int ExpressionCount
		{
			[Token(Token = "0x600028C")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x450BA0", Offset = "0x44FFA0", VA = "0x10450BA0", Slot = "12")]
		internal override ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x450BC0", Offset = "0x44FFC0", VA = "0x10450BC0", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B9")]
		private object _arg0;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BA")]
		private readonly Expression _arg1;
	}
}
