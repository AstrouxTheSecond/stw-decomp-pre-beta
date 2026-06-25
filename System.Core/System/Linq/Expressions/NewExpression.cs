using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a constructor call.</summary>
	// Token: 0x020000AF RID: 175
	[Token(Token = "0x20000AF")]
	[DebuggerTypeProxy(typeof(Expression.NewExpressionProxy))]
	public class NewExpression : Expression, IArgumentProvider
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0xFE0210", Offset = "0xFDF610", VA = "0x10FE0210")]
		internal NewExpression(ConstructorInfo constructor, IReadOnlyList<Expression> arguments, ReadOnlyCollection<MemberInfo> members)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.NewExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D2")]
		public override Type Type
		{
			[Token(Token = "0x60004AA")]
			[Address(RVA = "0x83D070", Offset = "0x83C470", VA = "0x1083D070", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x170000D3")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60004AB")]
			[Address(RVA = "0x8233D0", Offset = "0x8227D0", VA = "0x108233D0", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the called constructor.</summary>
		/// <returns>The <see cref="T:System.Reflection.ConstructorInfo" /> that represents the called constructor.</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D4")]
		public ConstructorInfo Constructor
		{
			[Token(Token = "0x60004AC")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the arguments to the constructor.</summary>
		/// <returns>A collection of <see cref="T:System.Linq.Expressions.Expression" /> objects that represent the arguments to the constructor.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		public ReadOnlyCollection<Expression> Arguments
		{
			[Token(Token = "0x60004AD")]
			[Address(RVA = "0xFE02D0", Offset = "0xFDF6D0", VA = "0x10FE02D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0xFE00E0", Offset = "0xFDF4E0", VA = "0x10FE00E0", Slot = "10")]
		public Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x170000D6")]
		public int ArgumentCount
		{
			[Token(Token = "0x60004AF")]
			[Address(RVA = "0xFE0280", Offset = "0xFDF680", VA = "0x10FE0280", Slot = "11")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the members that can retrieve the values of the fields that were initialized with constructor arguments.</summary>
		/// <returns>A collection of <see cref="T:System.Reflection.MemberInfo" /> objects that represent the members that can retrieve the values of the fields that were initialized with constructor arguments.</returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D7")]
		public ReadOnlyCollection<MemberInfo> Members
		{
			[Token(Token = "0x60004B0")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x060004B1 RID: 1201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0xFE00B0", Offset = "0xFDF4B0", VA = "0x10FE00B0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="arguments">The <see cref="P:System.Linq.Expressions.NewExpression.Arguments" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x060004B2 RID: 1202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0xFE0130", Offset = "0xFDF530", VA = "0x10FE0130")]
		public NewExpression Update(IEnumerable<Expression> arguments)
		{
			return null;
		}

		// Token: 0x04000197 RID: 407
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000197")]
		private IReadOnlyList<Expression> _arguments;

		// Token: 0x04000198 RID: 408
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000198")]
		[CompilerGenerated]
		private readonly ConstructorInfo <Constructor>k__BackingField;

		// Token: 0x04000199 RID: 409
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000199")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<MemberInfo> <Members>k__BackingField;
	}
}
