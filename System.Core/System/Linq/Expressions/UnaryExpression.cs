using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an expression that has a unary operator.</summary>
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x20000BE")]
	[DebuggerTypeProxy(typeof(Expression.UnaryExpressionProxy))]
	public sealed class UnaryExpression : Expression
	{
		// Token: 0x06000563 RID: 1379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000563")]
		[Address(RVA = "0xFE5E70", Offset = "0xFE5270", VA = "0x10FE5E70")]
		internal UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.UnaryExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012F")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000564")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x17000130")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000565")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the operand of the unary operation.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the operand of the unary operation.</returns>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000131")]
		public Expression Operand
		{
			[Token(Token = "0x6000566")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the implementing method for the unary operation.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodInfo" /> that represents the implementing method.</returns>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000132")]
		public MethodInfo Method
		{
			[Token(Token = "0x6000567")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value that indicates whether the expression tree node represents a lifted call to an operator.</summary>
		/// <returns>
		///     <see langword="true" /> if the node represents a lifted call; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x17000133")]
		public bool IsLifted
		{
			[Token(Token = "0x6000568")]
			[Address(RVA = "0xFE5F50", Offset = "0xFE5350", VA = "0x10FE5F50")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the expression tree node represents a lifted call to an operator whose return type is lifted to a nullable type.</summary>
		/// <returns>
		///     <see langword="true" /> if the operator's return type is lifted to a nullable type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x17000134")]
		public bool IsLiftedToNull
		{
			[Token(Token = "0x6000569")]
			[Address(RVA = "0xFE5F10", Offset = "0xFE5310", VA = "0x10FE5F10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056A")]
		[Address(RVA = "0xFE4E30", Offset = "0xFE4230", VA = "0x10FE4E30", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Gets a value that indicates whether the expression tree node can be reduced.</summary>
		/// <returns>True if a node can be reduced, otherwise false.</returns>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x17000135")]
		public override bool CanReduce
		{
			[Token(Token = "0x600056B")]
			[Address(RVA = "0xFE5EE0", Offset = "0xFE52E0", VA = "0x10FE5EE0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Reduces the expression node to a simpler expression. </summary>
		/// <returns>The reduced expression.</returns>
		// Token: 0x0600056C RID: 1388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056C")]
		[Address(RVA = "0xFE5D50", Offset = "0xFE5150", VA = "0x10FE5D50", Slot = "7")]
		public override Expression Reduce()
		{
			return null;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x17000136")]
		private bool IsPrefix
		{
			[Token(Token = "0x600056D")]
			[Address(RVA = "0xFE6100", Offset = "0xFE5500", VA = "0x10FE6100")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056E")]
		[Address(RVA = "0xFE4E60", Offset = "0xFE4260", VA = "0x10FE4E60")]
		private UnaryExpression FunctionalOp(Expression operand)
		{
			return null;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056F")]
		[Address(RVA = "0xFE5AA0", Offset = "0xFE4EA0", VA = "0x10FE5AA0")]
		private Expression ReduceVariable()
		{
			return null;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000570")]
		[Address(RVA = "0xFE5570", Offset = "0xFE4970", VA = "0x10FE5570")]
		private Expression ReduceMember()
		{
			return null;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000571")]
		[Address(RVA = "0xFE4F60", Offset = "0xFE4360", VA = "0x10FE4F60")]
		private Expression ReduceIndex()
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="operand">The <see cref="P:System.Linq.Expressions.UnaryExpression.Operand" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x06000572 RID: 1394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000572")]
		[Address(RVA = "0xFE5DD0", Offset = "0xFE51D0", VA = "0x10FE5DD0")]
		public UnaryExpression Update(Expression operand)
		{
			return null;
		}

		// Token: 0x040001B1 RID: 433
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001B1")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x040001B2 RID: 434
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001B2")]
		[CompilerGenerated]
		private readonly ExpressionType <NodeType>k__BackingField;

		// Token: 0x040001B3 RID: 435
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001B3")]
		[CompilerGenerated]
		private readonly Expression <Operand>k__BackingField;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001B4")]
		[CompilerGenerated]
		private readonly MethodInfo <Method>k__BackingField;
	}
}
