using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	internal sealed class InstanceMethodCallExpression2 : InstanceMethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x9C2250", Offset = "0x9C1650", VA = "0x109C2250")]
		public InstanceMethodCallExpression2(MethodInfo method, Expression instance, Expression arg0, Expression arg1)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x9C20F0", Offset = "0x9C14F0", VA = "0x109C20F0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x170000CC")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000499")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x9C2170", Offset = "0x9C1570", VA = "0x109C2170", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000190 RID: 400
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000190")]
		private object _arg0;

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000191")]
		private readonly Expression _arg1;
	}
}
