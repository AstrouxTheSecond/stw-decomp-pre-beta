using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000082 RID: 130
	[Token(Token = "0x2000082")]
	internal sealed class InvocationExpression0 : InvocationExpression
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0xA0D940", Offset = "0xA0CD40", VA = "0x10A0D940")]
		public InvocationExpression0(Expression lambda, Type returnType)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0xA0D8A0", Offset = "0xA0CCA0", VA = "0x10A0D8A0", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x17000089")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60003F1")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0xA0D8F0", Offset = "0xA0CCF0", VA = "0x10A0D8F0", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}
	}
}
