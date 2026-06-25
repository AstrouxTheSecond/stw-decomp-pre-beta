using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents accessing a field or property.</summary>
	// Token: 0x02000098 RID: 152
	[Token(Token = "0x2000098")]
	[DebuggerTypeProxy(typeof(Expression.MemberExpressionProxy))]
	public class MemberExpression : Expression
	{
		/// <summary>Gets the field or property to be accessed.</summary>
		/// <returns>The <see cref="T:System.Reflection.MemberInfo" /> that represents the field or property to be accessed.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B4")]
		public MemberInfo Member
		{
			[Token(Token = "0x6000450")]
			[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the containing object of the field or property.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the containing object of the field or property.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B5")]
		public Expression Expression
		{
			[Token(Token = "0x6000451")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000452")]
		[Address(RVA = "0xA11410", Offset = "0xA10810", VA = "0x10A11410")]
		internal MemberExpression(Expression expression)
		{
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000453")]
		[Address(RVA = "0xA112F0", Offset = "0xA106F0", VA = "0x10A112F0")]
		internal static PropertyExpression Make(Expression expression, PropertyInfo property)
		{
			return null;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000454")]
		[Address(RVA = "0xA11340", Offset = "0xA10740", VA = "0x10A11340")]
		internal static FieldExpression Make(Expression expression, FieldInfo field)
		{
			return null;
		}

		/// <summary>Returns the node type of this <see cref="P:System.Linq.Expressions.MemberExpression.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x170000B6")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000455")]
			[Address(RVA = "0x822F80", Offset = "0x822380", VA = "0x10822F80", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000456")]
		[Address(RVA = "0xA112B0", Offset = "0xA106B0", VA = "0x10A112B0", Slot = "10")]
		[ExcludeFromCodeCoverage]
		internal virtual MemberInfo GetMember()
		{
			return null;
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x06000457 RID: 1111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000457")]
		[Address(RVA = "0xA11280", Offset = "0xA10680", VA = "0x10A11280", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="expression">The <see cref="P:System.Linq.Expressions.MemberExpression.Expression" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x06000458 RID: 1112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000458")]
		[Address(RVA = "0xA11390", Offset = "0xA10790", VA = "0x10A11390")]
		public MemberExpression Update(Expression expression)
		{
			return null;
		}

		// Token: 0x04000175 RID: 373
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000175")]
		[CompilerGenerated]
		private readonly Expression <Expression>k__BackingField;
	}
}
