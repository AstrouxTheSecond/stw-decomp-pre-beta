using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000086")]
	internal sealed class InvocationExpression4 : InvocationExpression
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0xA0E0A0", Offset = "0xA0D4A0", VA = "0x10A0E0A0")]
		public InvocationExpression4(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000400")]
		[Address(RVA = "0xA0DEE0", Offset = "0xA0D2E0", VA = "0x10A0DEE0", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x1700008D")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000401")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000402")]
		[Address(RVA = "0xA0DF80", Offset = "0xA0D380", VA = "0x10A0DF80", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000152")]
		private object _arg0;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000153")]
		private readonly Expression _arg1;

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000154")]
		private readonly Expression _arg2;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000155")]
		private readonly Expression _arg3;
	}
}
