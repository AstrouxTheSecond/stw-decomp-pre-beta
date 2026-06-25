using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an expression that has a binary operator.</summary>
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x200003B")]
	[DebuggerTypeProxy(typeof(Expression.BinaryExpressionProxy))]
	public class BinaryExpression : Expression
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x44EEA0", Offset = "0x44E2A0", VA = "0x1044EEA0")]
		internal BinaryExpression(Expression left, Expression right)
		{
		}

		/// <summary>Gets a value that indicates whether the expression tree node can be reduced.</summary>
		/// <returns>True if the expression tree node can be reduced, otherwise false.</returns>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x17000039")]
		public override bool CanReduce
		{
			[Token(Token = "0x6000178")]
			[Address(RVA = "0x4504B0", Offset = "0x44F8B0", VA = "0x104504B0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x44F050", Offset = "0x44E450", VA = "0x1044F050")]
		private static bool IsOpAssignment(ExpressionType op)
		{
			return default(bool);
		}

		/// <summary>Gets the right operand of the binary operation.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the right operand of the binary operation.</returns>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003A")]
		public Expression Right
		{
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the left operand of the binary operation.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the left operand of the binary operation.</returns>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		public Expression Left
		{
			[Token(Token = "0x600017B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the implementing method for the binary operation.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodInfo" /> that represents the implementing method.</returns>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003C")]
		public MethodInfo Method
		{
			[Token(Token = "0x600017C")]
			[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "10")]
		internal virtual MethodInfo GetMethod()
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="left">The <see cref="P:System.Linq.Expressions.BinaryExpression.Left" /> property of the result. </param>
		/// <param name="conversion">The <see cref="P:System.Linq.Expressions.BinaryExpression.Conversion" /> property of the result.</param>
		/// <param name="right">The <see cref="P:System.Linq.Expressions.BinaryExpression.Right" /> property of the result. </param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x450270", Offset = "0x44F670", VA = "0x10450270")]
		public BinaryExpression Update(Expression left, LambdaExpression conversion, Expression right)
		{
			return null;
		}

		/// <summary>Reduces the binary expression node to a simpler expression.</summary>
		/// <returns>The reduced expression.</returns>
		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x4501F0", Offset = "0x44F5F0", VA = "0x104501F0", Slot = "7")]
		public override Expression Reduce()
		{
			return null;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x44EF70", Offset = "0x44E370", VA = "0x1044EF70")]
		private static ExpressionType GetBinaryOpFromAssignmentOp(ExpressionType op)
		{
			return ExpressionType.Add;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x450090", Offset = "0x44F490", VA = "0x10450090")]
		private Expression ReduceVariable()
		{
			return null;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x44F5A0", Offset = "0x44E9A0", VA = "0x1044F5A0")]
		private Expression ReduceMember()
		{
			return null;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x44F070", Offset = "0x44E470", VA = "0x1044F070")]
		private Expression ReduceIndex()
		{
			return null;
		}

		/// <summary>Gets the type conversion function that is used by a coalescing or compound assignment operation.</summary>
		/// <returns>A <see cref="T:System.Linq.Expressions.LambdaExpression" /> that represents a type conversion function.</returns>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003D")]
		public LambdaExpression Conversion
		{
			[Token(Token = "0x6000184")]
			[Address(RVA = "0x4504E0", Offset = "0x44F8E0", VA = "0x104504E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
		internal virtual LambdaExpression GetConversion()
		{
			return null;
		}

		/// <summary>Gets a value that indicates whether the expression tree node represents a lifted call to an operator.</summary>
		/// <returns>
		///     <see langword="true" /> if the node represents a lifted call; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x1700003E")]
		public bool IsLifted
		{
			[Token(Token = "0x6000186")]
			[Address(RVA = "0x450690", Offset = "0x44FA90", VA = "0x10450690")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the expression tree node represents a lifted call to an operator whose return type is lifted to a nullable type.</summary>
		/// <returns>
		///     <see langword="true" /> if the operator's return type is lifted to a nullable type; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x1700003F")]
		public bool IsLiftedToNull
		{
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x450650", Offset = "0x44FA50", VA = "0x10450650")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x44EF40", Offset = "0x44E340", VA = "0x1044EF40", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x17000040")]
		internal bool IsLiftedLogical
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0x450500", Offset = "0x44F900", VA = "0x10450500")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x17000041")]
		internal bool IsReferenceComparison
		{
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x450800", Offset = "0x44FC00", VA = "0x10450800")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x44F9F0", Offset = "0x44EDF0", VA = "0x1044F9F0")]
		internal Expression ReduceUserdefinedLifted()
		{
			return null;
		}

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AA")]
		[CompilerGenerated]
		private readonly Expression <Right>k__BackingField;

		// Token: 0x040000AB RID: 171
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AB")]
		[CompilerGenerated]
		private readonly Expression <Left>k__BackingField;
	}
}
