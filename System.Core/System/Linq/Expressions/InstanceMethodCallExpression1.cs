using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A9 RID: 169
	[Token(Token = "0x20000A9")]
	internal sealed class InstanceMethodCallExpression1 : InstanceMethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x9C20C0", Offset = "0x9C14C0", VA = "0x109C20C0")]
		public InstanceMethodCallExpression1(MethodInfo method, Expression instance, Expression arg0)
		{
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x9C1FC0", Offset = "0x9C13C0", VA = "0x109C1FC0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x170000CB")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000495")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000496")]
		[Address(RVA = "0x9C2030", Offset = "0x9C1430", VA = "0x109C2030", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x0400018F RID: 399
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018F")]
		private object _arg0;
	}
}
