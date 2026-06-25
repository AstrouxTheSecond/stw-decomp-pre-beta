using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an expression that has a constant value.</summary>
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x2000072")]
	[DebuggerTypeProxy(typeof(Expression.ConstantExpressionProxy))]
	public class ConstantExpression : Expression
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0x452C90", Offset = "0x452090", VA = "0x10452C90")]
		internal ConstantExpression(object value)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.ConstantExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006B")]
		public override Type Type
		{
			[Token(Token = "0x60002E4")]
			[Address(RVA = "0x452CF0", Offset = "0x4520F0", VA = "0x10452CF0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this Expression. Extension nodes should return <see cref="F:System.Linq.Expressions.ExpressionType.Extension" /> when overriding this method.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the expression.</returns>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x1700006C")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60002E5")]
			[Address(RVA = "0x390240", Offset = "0x38F640", VA = "0x10390240", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the value of the constant expression.</summary>
		/// <returns>An <see cref="T:System.Object" /> equal to the value of the represented expression.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006D")]
		public object Value
		{
			[Token(Token = "0x60002E6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x452C60", Offset = "0x452060", VA = "0x10452C60", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x040000DF RID: 223
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000DF")]
		[CompilerGenerated]
		private readonly object <Value>k__BackingField;
	}
}
