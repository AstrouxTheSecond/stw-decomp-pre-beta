using System;
using System.Linq.Expressions;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x02000262 RID: 610
	[Token(Token = "0x2000262")]
	internal static class ExpressionVisitorUtils
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9F")]
		[Address(RVA = "0x459F10", Offset = "0x459310", VA = "0x10459F10")]
		public static Expression[] VisitBlockExpressions(ExpressionVisitor visitor, BlockExpression block)
		{
			return null;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA0")]
		[Address(RVA = "0x45A060", Offset = "0x459460", VA = "0x1045A060")]
		public static ParameterExpression[] VisitParameters(ExpressionVisitor visitor, IParameterProvider nodes, string callerName)
		{
			return null;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA1")]
		[Address(RVA = "0x459DB0", Offset = "0x4591B0", VA = "0x10459DB0")]
		public static Expression[] VisitArguments(ExpressionVisitor visitor, IArgumentProvider nodes)
		{
			return null;
		}
	}
}
