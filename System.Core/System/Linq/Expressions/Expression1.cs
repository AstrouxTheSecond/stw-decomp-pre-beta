using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	internal sealed class Expression1<TDelegate> : Expression<TDelegate>
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000430")]
		[Address(RVA = "0xAF1100", Offset = "0xAF0500", VA = "0x10AF1100")]
		public Expression1(Expression body, ParameterExpression par0)
		{
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x170000A4")]
		internal override int ParameterCount
		{
			[Token(Token = "0x6000431")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000432")]
		[Address(RVA = "0xAF0FD0", Offset = "0xAF03D0", VA = "0x10AF0FD0", Slot = "16")]
		internal override ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000433")]
		[Address(RVA = "0xAF1030", Offset = "0xAF0430", VA = "0x10AF1030", Slot = "18")]
		internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000160")]
		private object _par0;
	}
}
