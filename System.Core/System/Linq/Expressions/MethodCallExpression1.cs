using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	internal sealed class MethodCallExpression1 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047B")]
		[Address(RVA = "0xA116B0", Offset = "0xA10AB0", VA = "0x10A116B0")]
		public MethodCallExpression1(MethodInfo method, Expression arg0)
		{
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047C")]
		[Address(RVA = "0xA115B0", Offset = "0xA109B0", VA = "0x10A115B0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x170000C5")]
		public override int ArgumentCount
		{
			[Token(Token = "0x600047D")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047E")]
		[Address(RVA = "0xA11620", Offset = "0xA10A20", VA = "0x10A11620", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000180 RID: 384
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000180")]
		private object _arg0;
	}
}
