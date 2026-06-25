using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a block that contains a sequence of expressions where variables can be defined.</summary>
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	[DebuggerTypeProxy(typeof(Expression.BlockExpressionProxy))]
	public class BlockExpression : Expression
	{
		/// <summary>Gets the expressions in this block.</summary>
		/// <returns>The read-only collection containing all the expressions in this block.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004D")]
		public ReadOnlyCollection<Expression> Expressions
		{
			[Token(Token = "0x600027E")]
			[Address(RVA = "0x451A00", Offset = "0x450E00", VA = "0x10451A00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the variables defined in this block.</summary>
		/// <returns>The read-only collection containing all the variables defined in this block.</returns>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public ReadOnlyCollection<ParameterExpression> Variables
		{
			[Token(Token = "0x600027F")]
			[Address(RVA = "0x451A90", Offset = "0x450E90", VA = "0x10451A90")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x451970", Offset = "0x450D70", VA = "0x10451970")]
		internal BlockExpression()
		{
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000281")]
		[Address(RVA = "0x451750", Offset = "0x450B50", VA = "0x10451750", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Returns the node type of this expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000282 RID: 642 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x1700004F")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000282")]
			[Address(RVA = "0x451A20", Offset = "0x450E20", VA = "0x10451A20", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.BlockExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000050")]
		public override Type Type
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0x451A30", Offset = "0x450E30", VA = "0x10451A30", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000284")]
		[Address(RVA = "0x451780", Offset = "0x450B80", VA = "0x10451780", Slot = "10")]
		[ExcludeFromCodeCoverage]
		internal virtual Expression GetExpression(int index)
		{
			return null;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000285 RID: 645 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x17000051")]
		[ExcludeFromCodeCoverage]
		internal virtual int ExpressionCount
		{
			[Token(Token = "0x6000285")]
			[Address(RVA = "0x4519C0", Offset = "0x450DC0", VA = "0x104519C0", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x4517C0", Offset = "0x450BC0", VA = "0x104517C0", Slot = "12")]
		[ExcludeFromCodeCoverage]
		internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions()
		{
			return null;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x451800", Offset = "0x450C00", VA = "0x10451800", Slot = "13")]
		internal virtual ReadOnlyCollection<ParameterExpression> GetOrMakeVariables()
		{
			return null;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x451930", Offset = "0x450D30", VA = "0x10451930", Slot = "14")]
		[ExcludeFromCodeCoverage]
		internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x451850", Offset = "0x450C50", VA = "0x10451850")]
		internal static ReadOnlyCollection<Expression> ReturnReadOnlyExpressions(BlockExpression provider, ref object collection)
		{
			return null;
		}
	}
}
