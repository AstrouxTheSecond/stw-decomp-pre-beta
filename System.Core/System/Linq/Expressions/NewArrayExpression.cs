using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents creating a new array and possibly initializing the elements of the new array.</summary>
	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	[DebuggerTypeProxy(typeof(Expression.NewArrayExpressionProxy))]
	public class NewArrayExpression : Expression
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600049F")]
		[Address(RVA = "0xFDFE50", Offset = "0xFDF250", VA = "0x10FDFE50")]
		internal NewArrayExpression(Type type, ReadOnlyCollection<Expression> expressions)
		{
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0xFDFEE0", Offset = "0xFDF2E0", VA = "0x10FDFEE0")]
		internal static NewArrayExpression Make(ExpressionType nodeType, Type type, ReadOnlyCollection<Expression> expressions)
		{
			return null;
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.NewArrayExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CE")]
		public sealed override Type Type
		{
			[Token(Token = "0x60004A1")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the bounds of the array if the value of the <see cref="P:System.Linq.Expressions.Expression.NodeType" /> property is <see cref="F:System.Linq.Expressions.ExpressionType.NewArrayBounds" />, or the values to initialize the elements of the new array if the value of the <see cref="P:System.Linq.Expressions.Expression.NodeType" /> property is <see cref="F:System.Linq.Expressions.ExpressionType.NewArrayInit" />.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Linq.Expressions.Expression" /> objects which represent either the bounds of the array or the initialization values.</returns>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CF")]
		public ReadOnlyCollection<Expression> Expressions
		{
			[Token(Token = "0x60004A2")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x060004A3 RID: 1187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0xFDFEB0", Offset = "0xFDF2B0", VA = "0x10FDFEB0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="expressions">The <see cref="P:System.Linq.Expressions.NewArrayExpression.Expressions" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x060004A4 RID: 1188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0xFDFF80", Offset = "0xFDF380", VA = "0x10FDFF80")]
		public NewArrayExpression Update(IEnumerable<Expression> expressions)
		{
			return null;
		}

		// Token: 0x04000195 RID: 405
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000195")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x04000196 RID: 406
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000196")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<Expression> <Expressions>k__BackingField;
	}
}
