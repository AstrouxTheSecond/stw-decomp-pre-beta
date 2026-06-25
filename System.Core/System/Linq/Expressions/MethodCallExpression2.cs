using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	internal sealed class MethodCallExpression2 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600047F")]
		[Address(RVA = "0xA11860", Offset = "0xA10C60", VA = "0x10A11860")]
		public MethodCallExpression2(MethodInfo method, Expression arg0, Expression arg1)
		{
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000480")]
		[Address(RVA = "0xA11710", Offset = "0xA10B10", VA = "0x10A11710", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x170000C6")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000481")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000482")]
		[Address(RVA = "0xA11790", Offset = "0xA10B90", VA = "0x10A11790", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000181 RID: 385
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000181")]
		private object _arg0;

		// Token: 0x04000182 RID: 386
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000182")]
		private readonly Expression _arg1;
	}
}
