using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	internal sealed class InvocationExpression3 : InvocationExpression
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0xA0DE70", Offset = "0xA0D270", VA = "0x10A0DE70")]
		public InvocationExpression3(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2)
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0xA0DCF0", Offset = "0xA0D0F0", VA = "0x10A0DCF0", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x1700008C")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60003FD")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0xA0DD80", Offset = "0xA0D180", VA = "0x10A0DD80", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400014F")]
		private object _arg0;

		// Token: 0x04000150 RID: 336
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000150")]
		private readonly Expression _arg1;

		// Token: 0x04000151 RID: 337
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000151")]
		private readonly Expression _arg2;
	}
}
