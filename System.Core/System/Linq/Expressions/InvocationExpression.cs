using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an expression that applies a delegate or lambda expression to a list of argument expressions.</summary>
	// Token: 0x02000080 RID: 128
	[Token(Token = "0x2000080")]
	[DebuggerTypeProxy(typeof(Expression.InvocationExpressionProxy))]
	public class InvocationExpression : Expression, IArgumentProvider
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0xA0D940", Offset = "0xA0CD40", VA = "0x10A0D940")]
		internal InvocationExpression(Expression expression, Type returnType)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="P:System.Linq.Expressions.InvocationExpression.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.InvocationExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000084")]
		public sealed override Type Type
		{
			[Token(Token = "0x60003E4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x17000085")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60003E5")]
			[Address(RVA = "0x2AC120", Offset = "0x2AB520", VA = "0x102AC120", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the delegate or lambda expression to be applied.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the delegate to be applied.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000086")]
		public Expression Expression
		{
			[Token(Token = "0x60003E6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0xA0E580", Offset = "0xA0D980", VA = "0x10A0E580", Slot = "12")]
		[ExcludeFromCodeCoverage]
		public virtual Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x17000087")]
		[ExcludeFromCodeCoverage]
		public virtual int ArgumentCount
		{
			[Token(Token = "0x60003E8")]
			[Address(RVA = "0xA0E600", Offset = "0xA0DA00", VA = "0x10A0E600", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0xA0E550", Offset = "0xA0D950", VA = "0x10A0E550", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0xA0E5C0", Offset = "0xA0D9C0", VA = "0x10A0E5C0", Slot = "14")]
		[ExcludeFromCodeCoverage]
		internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000149")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x0400014A RID: 330
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400014A")]
		[CompilerGenerated]
		private readonly Expression <Expression>k__BackingField;
	}
}
