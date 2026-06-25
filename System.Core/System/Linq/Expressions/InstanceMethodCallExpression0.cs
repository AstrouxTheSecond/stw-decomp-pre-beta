using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A8 RID: 168
	[Token(Token = "0x20000A8")]
	internal sealed class InstanceMethodCallExpression0 : InstanceMethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x9C1F80", Offset = "0x9C1380", VA = "0x109C1F80")]
		public InstanceMethodCallExpression0(MethodInfo method, Expression instance)
		{
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x9C1ED0", Offset = "0x9C12D0", VA = "0x109C1ED0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x170000CA")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000491")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x9C1F20", Offset = "0x9C1320", VA = "0x109C1F20", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}
	}
}
