using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000084")]
	internal sealed class InvocationExpression2 : InvocationExpression
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0xA0DC80", Offset = "0xA0D080", VA = "0x10A0DC80")]
		public InvocationExpression2(Expression lambda, Type returnType, Expression arg0, Expression arg1)
		{
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0xA0DB20", Offset = "0xA0CF20", VA = "0x10A0DB20", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x1700008B")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60003F9")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0xA0DBA0", Offset = "0xA0CFA0", VA = "0x10A0DBA0", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400014D")]
		private object _arg0;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400014E")]
		private readonly Expression _arg1;
	}
}
