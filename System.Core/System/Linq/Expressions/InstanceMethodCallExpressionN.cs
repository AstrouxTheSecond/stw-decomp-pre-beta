using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	internal sealed class InstanceMethodCallExpressionN : InstanceMethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x9C20C0", Offset = "0x9C14C0", VA = "0x109C20C0")]
		public InstanceMethodCallExpressionN(MethodInfo method, Expression instance, IReadOnlyList<Expression> args)
		{
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x9C2440", Offset = "0x9C1840", VA = "0x109C2440", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x170000C3")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000475")]
			[Address(RVA = "0x9C2500", Offset = "0x9C1900", VA = "0x109C2500", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000476")]
		[Address(RVA = "0x9C2490", Offset = "0x9C1890", VA = "0x109C2490", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x0400017F RID: 383
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017F")]
		private IReadOnlyList<Expression> _arguments;
	}
}
