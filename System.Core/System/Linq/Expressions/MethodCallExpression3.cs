using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A5 RID: 165
	[Token(Token = "0x20000A5")]
	internal sealed class MethodCallExpression3 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000483")]
		[Address(RVA = "0xA11A50", Offset = "0xA10E50", VA = "0x10A11A50")]
		public MethodCallExpression3(MethodInfo method, Expression arg0, Expression arg1, Expression arg2)
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000484")]
		[Address(RVA = "0xA118D0", Offset = "0xA10CD0", VA = "0x10A118D0", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x170000C7")]
		public override int ArgumentCount
		{
			[Token(Token = "0x6000485")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000486")]
		[Address(RVA = "0xA11960", Offset = "0xA10D60", VA = "0x10A11960", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000183 RID: 387
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000183")]
		private object _arg0;

		// Token: 0x04000184 RID: 388
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000184")]
		private readonly Expression _arg1;

		// Token: 0x04000185 RID: 389
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000185")]
		private readonly Expression _arg2;
	}
}
