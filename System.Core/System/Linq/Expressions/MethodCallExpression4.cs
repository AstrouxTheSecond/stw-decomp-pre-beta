using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	internal sealed class MethodCallExpression4 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000487")]
		[Address(RVA = "0xA11C80", Offset = "0xA11080", VA = "0x10A11C80")]
		public MethodCallExpression4(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000488")]
		[Address(RVA = "0xA11AC0", Offset = "0xA10EC0", VA = "0x10A11AC0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x170000C8")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000489")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048A")]
		[Address(RVA = "0xA11B60", Offset = "0xA10F60", VA = "0x10A11B60", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000186 RID: 390
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000186")]
		private object _arg0;

		// Token: 0x04000187 RID: 391
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000187")]
		private readonly Expression _arg1;

		// Token: 0x04000188 RID: 392
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000188")]
		private readonly Expression _arg2;

		// Token: 0x04000189 RID: 393
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000189")]
		private readonly Expression _arg3;
	}
}
