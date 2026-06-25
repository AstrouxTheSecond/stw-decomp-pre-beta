using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an infinite loop. It can be exited with "break".</summary>
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x2000094")]
	[DebuggerTypeProxy(typeof(Expression.LoopExpressionProxy))]
	public sealed class LoopExpression : Expression
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000445")]
		[Address(RVA = "0xA11190", Offset = "0xA10590", VA = "0x10A11190")]
		internal LoopExpression(Expression body, LabelTarget @break, LabelTarget @continue)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.LoopExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AC")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000446")]
			[Address(RVA = "0xA11210", Offset = "0xA10610", VA = "0x10A11210", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x170000AD")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000447")]
			[Address(RVA = "0xA11200", Offset = "0xA10600", VA = "0x10A11200", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.Expression" /> that is the body of the loop.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> that is the body of the loop.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AE")]
		public Expression Body
		{
			[Token(Token = "0x6000448")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.LabelTarget" /> that is used by the loop body as a break statement target.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.LabelTarget" /> that is used by the loop body as a break statement target.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AF")]
		public LabelTarget BreakLabel
		{
			[Token(Token = "0x6000449")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.LabelTarget" /> that is used by the loop body as a continue statement target.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.LabelTarget" /> that is used by the loop body as a continue statement target.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B0")]
		public LabelTarget ContinueLabel
		{
			[Token(Token = "0x600044A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044B")]
		[Address(RVA = "0xA110F0", Offset = "0xA104F0", VA = "0x10A110F0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="breakLabel">The <see cref="P:System.Linq.Expressions.LoopExpression.BreakLabel" /> property of the result.</param>
		/// <param name="continueLabel">The <see cref="P:System.Linq.Expressions.LoopExpression.ContinueLabel" /> property of the result.</param>
		/// <param name="body">The <see cref="P:System.Linq.Expressions.LoopExpression.Body" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x0600044C RID: 1100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044C")]
		[Address(RVA = "0xA11120", Offset = "0xA10520", VA = "0x10A11120")]
		public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body)
		{
			return null;
		}

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016B")]
		[CompilerGenerated]
		private readonly Expression <Body>k__BackingField;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400016C")]
		[CompilerGenerated]
		private readonly LabelTarget <BreakLabel>k__BackingField;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400016D")]
		[CompilerGenerated]
		private readonly LabelTarget <ContinueLabel>k__BackingField;
	}
}
