using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	internal sealed class MethodCallExpression0 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000477")]
		[Address(RVA = "0xA11550", Offset = "0xA10950", VA = "0x10A11550")]
		public MethodCallExpression0(MethodInfo method)
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000478")]
		[Address(RVA = "0xA114A0", Offset = "0xA108A0", VA = "0x10A114A0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x170000C4")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000479")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047A")]
		[Address(RVA = "0xA114F0", Offset = "0xA108F0", VA = "0x10A114F0", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}
	}
}
