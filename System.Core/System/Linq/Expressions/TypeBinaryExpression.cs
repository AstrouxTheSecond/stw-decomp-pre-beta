using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an operation between an expression and a type.</summary>
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	[DebuggerTypeProxy(typeof(Expression.TypeBinaryExpressionProxy))]
	public sealed class TypeBinaryExpression : Expression
	{
		// Token: 0x0600055C RID: 1372 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055C")]
		[Address(RVA = "0xFE4CF0", Offset = "0xFE40F0", VA = "0x10FE4CF0")]
		internal TypeBinaryExpression(Expression expression, Type typeOperand, ExpressionType nodeType)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="P:System.Linq.Expressions.TypeBinaryExpression.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.TypeBinaryExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012B")]
		public sealed override Type Type
		{
			[Token(Token = "0x600055D")]
			[Address(RVA = "0xFE4D60", Offset = "0xFE4160", VA = "0x10FE4D60", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this Expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x1700012C")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x600055E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the expression operand of a type test operation.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the expression operand of a type test operation.</returns>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012D")]
		public Expression Expression
		{
			[Token(Token = "0x600055F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type operand of a type test operation.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type operand of a type test operation.</returns>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012E")]
		public Type TypeOperand
		{
			[Token(Token = "0x6000560")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000561")]
		[Address(RVA = "0xFE4C10", Offset = "0xFE4010", VA = "0x10FE4C10", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="expression">The <see cref="P:System.Linq.Expressions.TypeBinaryExpression.Expression" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x06000562 RID: 1378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000562")]
		[Address(RVA = "0xFE4C40", Offset = "0xFE4040", VA = "0x10FE4C40")]
		public TypeBinaryExpression Update(Expression expression)
		{
			return null;
		}

		// Token: 0x040001AE RID: 430
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001AE")]
		[CompilerGenerated]
		private readonly ExpressionType <NodeType>k__BackingField;

		// Token: 0x040001AF RID: 431
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001AF")]
		[CompilerGenerated]
		private readonly Expression <Expression>k__BackingField;

		// Token: 0x040001B0 RID: 432
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001B0")]
		[CompilerGenerated]
		private readonly Type <TypeOperand>k__BackingField;
	}
}
