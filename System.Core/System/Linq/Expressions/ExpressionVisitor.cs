using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a visitor or rewriter for expression trees.</summary>
	// Token: 0x0200007A RID: 122
	[Token(Token = "0x200007A")]
	public abstract class ExpressionVisitor
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Linq.Expressions.ExpressionVisitor" />.</summary>
		// Token: 0x060003AD RID: 941 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected ExpressionVisitor()
		{
		}

		/// <summary>Dispatches the expression to one of the more specialized visit methods in this class.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x9BE4B0", Offset = "0x9BD8B0", VA = "0x109BE4B0", Slot = "4")]
		public virtual Expression Visit(Expression node)
		{
			return null;
		}

		/// <summary>Dispatches the list of expressions to one of the more specialized visit methods in this class.</summary>
		/// <param name="nodes">The expressions to visit.</param>
		/// <returns>The modified expression list, if any one of the elements were modified; otherwise, returns the original expression list.</returns>
		// Token: 0x060003AF RID: 943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x9BE310", Offset = "0x9BD710", VA = "0x109BE310")]
		public ReadOnlyCollection<Expression> Visit(ReadOnlyCollection<Expression> nodes)
		{
			return null;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x9BD960", Offset = "0x9BCD60", VA = "0x109BD960")]
		private Expression[] VisitArguments(IArgumentProvider nodes)
		{
			return null;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x9BE0E0", Offset = "0x9BD4E0", VA = "0x109BE0E0")]
		private ParameterExpression[] VisitParameters(IParameterProvider nodes, string callerName)
		{
			return null;
		}

		/// <summary>Visits all nodes in the collection using a specified element visitor.</summary>
		/// <param name="nodes">The nodes to visit.</param>
		/// <param name="elementVisitor">A delegate that visits a single element, optionally replacing it with a new element.</param>
		/// <typeparam name="T">The type of the nodes.</typeparam>
		/// <returns>The modified node list, if any of the elements were modified; otherwise, returns the original node list.</returns>
		// Token: 0x060003B2 RID: 946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x308900", Offset = "0x307D00", VA = "0x10308900")]
		public static ReadOnlyCollection<T> Visit<T>(ReadOnlyCollection<T> nodes, Func<T, T> elementVisitor)
		{
			return null;
		}

		/// <summary>Visits an expression, casting the result back to the original expression type.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <param name="callerName">The name of the calling method; used to report to report a better error message.</param>
		/// <typeparam name="T">The type of the expression.</typeparam>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		/// <exception cref="T:System.InvalidOperationException">The visit method for this node returned a different type.</exception>
		// Token: 0x060003B3 RID: 947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0xBE0910", Offset = "0xBDFD10", VA = "0x10BE0910")]
		public T VisitAndConvert<T>(T node, string callerName) where T : Expression
		{
			return null;
		}

		/// <summary>Visits an expression, casting the result back to the original expression type.</summary>
		/// <param name="nodes">The expression to visit.</param>
		/// <param name="callerName">The name of the calling method; used to report to report a better error message.</param>
		/// <typeparam name="T">The type of the expression.</typeparam>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		/// <exception cref="T:System.InvalidOperationException">The visit method for this node returned a different type.</exception>
		// Token: 0x060003B4 RID: 948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x3086C0", Offset = "0x307AC0", VA = "0x103086C0")]
		public ReadOnlyCollection<T> VisitAndConvert<T>(ReadOnlyCollection<T> nodes, string callerName) where T : Expression
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.BinaryExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x9BD970", Offset = "0x9BCD70", VA = "0x109BD970", Slot = "5")]
		protected internal virtual Expression VisitBinary(BinaryExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.BlockExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x9BDB40", Offset = "0x9BCF40", VA = "0x109BDB40", Slot = "6")]
		protected internal virtual Expression VisitBlock(BlockExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.ConditionalExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003B7 RID: 951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x9BDC70", Offset = "0x9BD070", VA = "0x109BDC70", Slot = "7")]
		protected internal virtual Expression VisitConditional(ConditionalExpression node)
		{
			return null;
		}

		/// <summary>Visits the <see cref="T:System.Linq.Expressions.ConstantExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003B8 RID: 952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "8")]
		protected internal virtual Expression VisitConstant(ConstantExpression node)
		{
			return null;
		}

		/// <summary>Visits the <see cref="T:System.Linq.Expressions.DefaultExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003B9 RID: 953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "9")]
		protected internal virtual Expression VisitDefault(DefaultExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the extension expression.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BA RID: 954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x452C60", Offset = "0x452060", VA = "0x10452C60", Slot = "10")]
		protected internal virtual Expression VisitExtension(Expression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.GotoExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BB RID: 955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x9BDCF0", Offset = "0x9BD0F0", VA = "0x109BDCF0", Slot = "11")]
		protected internal virtual Expression VisitGoto(GotoExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.InvocationExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BC RID: 956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x9BDE70", Offset = "0x9BD270", VA = "0x109BDE70", Slot = "12")]
		protected internal virtual Expression VisitInvocation(InvocationExpression node)
		{
			return null;
		}

		/// <summary>Visits the <see cref="T:System.Linq.Expressions.LabelTarget" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "13")]
		protected virtual LabelTarget VisitLabelTarget(LabelTarget node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.LabelExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BE RID: 958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x9BDEE0", Offset = "0x9BD2E0", VA = "0x109BDEE0", Slot = "14")]
		protected internal virtual Expression VisitLabel(LabelExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.Expression`1" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <typeparam name="T">The type of the delegate.</typeparam>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x5A1AF0", Offset = "0x5A0EF0", VA = "0x105A1AF0", Slot = "15")]
		protected internal virtual Expression VisitLambda<T>(Expression<T> node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.LoopExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x9BDF40", Offset = "0x9BD340", VA = "0x109BDF40", Slot = "16")]
		protected internal virtual Expression VisitLoop(LoopExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.MemberExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x9BDFB0", Offset = "0x9BD3B0", VA = "0x109BDFB0", Slot = "17")]
		protected internal virtual Expression VisitMember(MemberExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.IndexExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C2 RID: 962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x9BDDC0", Offset = "0x9BD1C0", VA = "0x109BDDC0", Slot = "18")]
		protected internal virtual Expression VisitIndex(IndexExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.MethodCallExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C3 RID: 963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x9BDFF0", Offset = "0x9BD3F0", VA = "0x109BDFF0", Slot = "19")]
		protected internal virtual Expression VisitMethodCall(MethodCallExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.NewArrayExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C4 RID: 964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x9BE070", Offset = "0x9BD470", VA = "0x109BE070", Slot = "20")]
		protected internal virtual Expression VisitNewArray(NewArrayExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.NewExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C5 RID: 965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x9BE0A0", Offset = "0x9BD4A0", VA = "0x109BE0A0", Slot = "21")]
		protected internal virtual Expression VisitNew(NewExpression node)
		{
			return null;
		}

		/// <summary>Visits the <see cref="T:System.Linq.Expressions.ParameterExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C6 RID: 966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "22")]
		protected internal virtual Expression VisitParameter(ParameterExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.CatchBlock" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x9BDBE0", Offset = "0x9BCFE0", VA = "0x109BDBE0", Slot = "23")]
		protected virtual CatchBlock VisitCatchBlock(CatchBlock node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.TryExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C8 RID: 968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x9BE0F0", Offset = "0x9BD4F0", VA = "0x109BE0F0", Slot = "24")]
		protected internal virtual Expression VisitTry(TryExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.TypeBinaryExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003C9 RID: 969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x9BE1D0", Offset = "0x9BD5D0", VA = "0x109BE1D0", Slot = "25")]
		protected internal virtual Expression VisitTypeBinary(TypeBinaryExpression node)
		{
			return null;
		}

		/// <summary>Visits the children of the <see cref="T:System.Linq.Expressions.UnaryExpression" />.</summary>
		/// <param name="node">The expression to visit.</param>
		/// <returns>The modified expression, if it or any subexpression was modified; otherwise, returns the original expression.</returns>
		// Token: 0x060003CA RID: 970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x9BE210", Offset = "0x9BD610", VA = "0x109BE210", Slot = "26")]
		protected internal virtual Expression VisitUnary(UnaryExpression node)
		{
			return null;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x9BD890", Offset = "0x9BCC90", VA = "0x109BD890")]
		private static UnaryExpression ValidateUnary(UnaryExpression before, UnaryExpression after)
		{
			return null;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x9BD6B0", Offset = "0x9BCAB0", VA = "0x109BD6B0")]
		private static BinaryExpression ValidateBinary(BinaryExpression before, BinaryExpression after)
		{
			return null;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x9BD800", Offset = "0x9BCC00", VA = "0x109BD800")]
		private static void ValidateChildType(Type before, Type after, string methodName)
		{
		}
	}
}
