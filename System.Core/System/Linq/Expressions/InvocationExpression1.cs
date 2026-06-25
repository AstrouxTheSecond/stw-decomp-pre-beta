using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000083")]
	internal sealed class InvocationExpression1 : InvocationExpression
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0xA0DAB0", Offset = "0xA0CEB0", VA = "0x10A0DAB0")]
		public InvocationExpression1(Expression lambda, Type returnType, Expression arg0)
		{
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0xA0D9A0", Offset = "0xA0CDA0", VA = "0x10A0D9A0", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x1700008A")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60003F5")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0xA0DA10", Offset = "0xA0CE10", VA = "0x10A0DA10", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400014C")]
		private object _arg0;
	}
}
