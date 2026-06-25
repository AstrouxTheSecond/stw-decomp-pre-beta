using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	internal sealed class MethodCallExpressionN : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x9C1F80", Offset = "0x9C1380", VA = "0x109C1F80")]
		public MethodCallExpressionN(MethodInfo method, IReadOnlyList<Expression> args)
		{
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000470")]
		[Address(RVA = "0xFDFD50", Offset = "0xFDF150", VA = "0x10FDFD50", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00002E20 File Offset: 0x00001020
		[Token(Token = "0x170000C2")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000471")]
			[Address(RVA = "0xFDFE00", Offset = "0xFDF200", VA = "0x10FDFE00", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000472")]
		[Address(RVA = "0xFDFDA0", Offset = "0xFDF1A0", VA = "0x10FDFDA0", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x0400017E RID: 382
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400017E")]
		private IReadOnlyList<Expression> _arguments;
	}
}
