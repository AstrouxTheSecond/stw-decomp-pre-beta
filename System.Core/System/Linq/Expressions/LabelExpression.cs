using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a label, which can be put in any <see cref="T:System.Linq.Expressions.Expression" /> context. If it is jumped to, it will get the value provided by the corresponding <see cref="T:System.Linq.Expressions.GotoExpression" />. Otherwise, it receives the value in <see cref="P:System.Linq.Expressions.LabelExpression.DefaultValue" />. If the <see cref="T:System.Type" /> equals System.Void, no value should be provided.</summary>
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	[DebuggerTypeProxy(typeof(Expression.LabelExpressionProxy))]
	public sealed class LabelExpression : Expression
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000407")]
		[Address(RVA = "0xA0E6E0", Offset = "0xA0DAE0", VA = "0x10A0E6E0")]
		internal LabelExpression(LabelTarget label, Expression defaultValue)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.LabelExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008F")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000408")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x17000090")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000409")]
			[Address(RVA = "0xA0E740", Offset = "0xA0DB40", VA = "0x10A0E740", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>The <see cref="T:System.Linq.Expressions.LabelTarget" /> which this label is associated with.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.LabelTarget" /> which this label is associated with.</returns>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000091")]
		public LabelTarget Target
		{
			[Token(Token = "0x600040A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The value of the <see cref="T:System.Linq.Expressions.LabelExpression" /> when the label is reached through regular control flow (for example, is not jumped to).</summary>
		/// <returns>The Expression object representing the value of the <see cref="T:System.Linq.Expressions.LabelExpression" />.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000092")]
		public Expression DefaultValue
		{
			[Token(Token = "0x600040B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040C")]
		[Address(RVA = "0xA0E640", Offset = "0xA0DA40", VA = "0x10A0E640", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="target">The <see cref="P:System.Linq.Expressions.LabelExpression.Target" /> property of the result.</param>
		/// <param name="defaultValue">The <see cref="P:System.Linq.Expressions.LabelExpression.DefaultValue" /> property of the result</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x0600040D RID: 1037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040D")]
		[Address(RVA = "0xA0E670", Offset = "0xA0DA70", VA = "0x10A0E670")]
		public LabelExpression Update(LabelTarget target, Expression defaultValue)
		{
			return null;
		}

		// Token: 0x0400015B RID: 347
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400015B")]
		[CompilerGenerated]
		private readonly LabelTarget <Target>k__BackingField;

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400015C")]
		[CompilerGenerated]
		private readonly Expression <DefaultValue>k__BackingField;
	}
}
