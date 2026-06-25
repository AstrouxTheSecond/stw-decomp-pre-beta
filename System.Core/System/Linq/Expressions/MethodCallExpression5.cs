using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000A7 RID: 167
	[Token(Token = "0x20000A7")]
	internal sealed class MethodCallExpression5 : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048B")]
		[Address(RVA = "0xFDFD10", Offset = "0xFDF110", VA = "0x10FDFD10")]
		public MethodCallExpression5(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048C")]
		[Address(RVA = "0xFDFB20", Offset = "0xFDEF20", VA = "0x10FDFB20", Slot = "14")]
		public override Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x170000C9")]
		public override int ArgumentCount
		{
			[Token(Token = "0x600048D")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048E")]
		[Address(RVA = "0xFDFBD0", Offset = "0xFDEFD0", VA = "0x10FDFBD0", Slot = "13")]
		internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x0400018A RID: 394
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400018A")]
		private object _arg0;

		// Token: 0x0400018B RID: 395
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018B")]
		private readonly Expression _arg1;

		// Token: 0x0400018C RID: 396
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400018C")]
		private readonly Expression _arg2;

		// Token: 0x0400018D RID: 397
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400018D")]
		private readonly Expression _arg3;

		// Token: 0x0400018E RID: 398
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400018E")]
		private readonly Expression _arg4;
	}
}
