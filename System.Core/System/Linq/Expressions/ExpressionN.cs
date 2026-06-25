using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	internal class ExpressionN<TDelegate> : Expression<TDelegate>
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043C")]
		[Address(RVA = "0xAF1100", Offset = "0xAF0500", VA = "0x10AF1100")]
		public ExpressionN(Expression body, IReadOnlyList<ParameterExpression> parameters)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x170000A7")]
		internal override int ParameterCount
		{
			[Token(Token = "0x600043D")]
			[Address(RVA = "0xAF19D0", Offset = "0xAF0DD0", VA = "0x10AF19D0", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043E")]
		[Address(RVA = "0xAF1880", Offset = "0xAF0C80", VA = "0x10AF1880", Slot = "16")]
		internal override ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043F")]
		[Address(RVA = "0xAF1930", Offset = "0xAF0D30", VA = "0x10AF1930", Slot = "18")]
		internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000166")]
		private IReadOnlyList<ParameterExpression> _parameters;
	}
}
