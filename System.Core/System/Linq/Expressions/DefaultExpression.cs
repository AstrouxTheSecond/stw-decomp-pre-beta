using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents the default value of a type or an empty expression.</summary>
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	[DebuggerTypeProxy(typeof(Expression.DefaultExpressionProxy))]
	public sealed class DefaultExpression : Expression
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x453110", Offset = "0x452510", VA = "0x10453110")]
		internal DefaultExpression(Type type)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.DefaultExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000073")]
		public sealed override Type Type
		{
			[Token(Token = "0x60002EF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x17000074")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60002F0")]
			[Address(RVA = "0x453170", Offset = "0x452570", VA = "0x10453170", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x4530E0", Offset = "0x4524E0", VA = "0x104530E0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E2")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
