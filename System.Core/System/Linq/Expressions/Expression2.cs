using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	internal sealed class Expression2<TDelegate> : Expression<TDelegate>
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000434")]
		[Address(RVA = "0xAF12C0", Offset = "0xAF06C0", VA = "0x10AF12C0")]
		public Expression2(Expression body, ParameterExpression par0, ParameterExpression par1)
		{
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x170000A5")]
		internal override int ParameterCount
		{
			[Token(Token = "0x6000435")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000436")]
		[Address(RVA = "0xAF1140", Offset = "0xAF0540", VA = "0x10AF1140", Slot = "16")]
		internal override ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000437")]
		[Address(RVA = "0xAF11B0", Offset = "0xAF05B0", VA = "0x10AF11B0", Slot = "18")]
		internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}

		// Token: 0x04000161 RID: 353
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000161")]
		private object _par0;

		// Token: 0x04000162 RID: 354
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000162")]
		private readonly ParameterExpression _par1;
	}
}
