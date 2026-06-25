using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an expression that has a conditional operator.</summary>
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x200006F")]
	[DebuggerTypeProxy(typeof(Expression.ConditionalExpressionProxy))]
	public class ConditionalExpression : Expression
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x4529B0", Offset = "0x451DB0", VA = "0x104529B0")]
		internal ConditionalExpression(Expression test, Expression ifTrue)
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x452720", Offset = "0x451B20", VA = "0x10452720")]
		internal static ConditionalExpression Make(Expression test, Expression ifTrue, Expression ifFalse, Type type)
		{
			return null;
		}

		/// <summary>Returns the node type of this expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x17000065")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60002D7")]
			[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.ConditionalExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000066")]
		public override Type Type
		{
			[Token(Token = "0x60002D8")]
			[Address(RVA = "0x44EF10", Offset = "0x44E310", VA = "0x1044EF10", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the test of the conditional operation.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the test of the conditional operation.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000067")]
		public Expression Test
		{
			[Token(Token = "0x60002D9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the expression to execute if the test evaluates to <see langword="true" />.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the expression to execute if the test is <see langword="true" />.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000068")]
		public Expression IfTrue
		{
			[Token(Token = "0x60002DA")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the expression to execute if the test evaluates to <see langword="false" />.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the expression to execute if the test is <see langword="false" />.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000069")]
		public Expression IfFalse
		{
			[Token(Token = "0x60002DB")]
			[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x4526D0", Offset = "0x451AD0", VA = "0x104526D0", Slot = "10")]
		internal virtual Expression GetFalse()
		{
			return null;
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x4526A0", Offset = "0x451AA0", VA = "0x104526A0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression</summary>
		/// <param name="test">The <see cref="P:System.Linq.Expressions.ConditionalExpression.Test" /> property of the result.</param>
		/// <param name="ifTrue">The <see cref="P:System.Linq.Expressions.ConditionalExpression.IfTrue" /> property of the result.</param>
		/// <param name="ifFalse">The <see cref="P:System.Linq.Expressions.ConditionalExpression.IfFalse" /> property of the result.</param>
		/// <returns>This expression if no children changed, or an expression with the updated children.</returns>
		// Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x452910", Offset = "0x451D10", VA = "0x10452910")]
		public ConditionalExpression Update(Expression test, Expression ifTrue, Expression ifFalse)
		{
			return null;
		}

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000DB")]
		[CompilerGenerated]
		private readonly Expression <Test>k__BackingField;

		// Token: 0x040000DC RID: 220
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000DC")]
		[CompilerGenerated]
		private readonly Expression <IfTrue>k__BackingField;
	}
}
