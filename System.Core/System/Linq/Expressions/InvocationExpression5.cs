using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	internal sealed class InvocationExpression5 : InvocationExpression
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000403")]
		[Address(RVA = "0xA0E310", Offset = "0xA0D710", VA = "0x10A0E310")]
		public InvocationExpression5(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000404")]
		[Address(RVA = "0xA0E120", Offset = "0xA0D520", VA = "0x10A0E120", Slot = "12")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x1700008E")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000405")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0xA0E1D0", Offset = "0xA0D5D0", VA = "0x10A0E1D0", Slot = "14")]
		internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000156")]
		private object _arg0;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000157")]
		private readonly Expression _arg1;

		// Token: 0x04000158 RID: 344
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000158")]
		private readonly Expression _arg2;

		// Token: 0x04000159 RID: 345
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000159")]
		private readonly Expression _arg3;

		// Token: 0x0400015A RID: 346
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400015A")]
		private readonly Expression _arg4;
	}
}
