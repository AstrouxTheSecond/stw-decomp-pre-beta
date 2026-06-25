using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000AB RID: 171
	[Token(Token = "0x20000AB")]
	internal sealed class InstanceMethodCallExpression3 : InstanceMethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x9C2410", Offset = "0x9C1810", VA = "0x109C2410")]
		public InstanceMethodCallExpression3(MethodInfo method, Expression instance, Expression arg0, Expression arg1, Expression arg2)
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x9C2280", Offset = "0x9C1680", VA = "0x109C2280", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x170000CD")]
		public override int ArgumentCount
		{
			[Token(Token = "0x600049D")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x9C2310", Offset = "0x9C1710", VA = "0x109C2310", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000192")]
		private object _arg0;

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000193")]
		private readonly Expression _arg1;

		// Token: 0x04000194 RID: 404
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000194")]
		private readonly Expression _arg2;
	}
}
