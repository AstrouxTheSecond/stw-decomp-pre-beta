using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a call to either static or an instance method.</summary>
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	[DebuggerTypeProxy(typeof(Expression.MethodCallExpressionProxy))]
	public class MethodCallExpression : Expression, IArgumentProvider
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000463")]
		[Address(RVA = "0xA11550", Offset = "0xA10950", VA = "0x10A11550")]
		internal MethodCallExpression(MethodInfo method)
		{
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "12")]
		internal virtual Expression GetInstance()
		{
			return null;
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x170000BD")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000465")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.MethodCallExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000466")]
			[Address(RVA = "0x1EF9C0", Offset = "0x1EEDC0", VA = "0x101EF9C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.MethodInfo" /> for the method to be called.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodInfo" /> that represents the called method.</returns>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		public MethodInfo Method
		{
			[Token(Token = "0x6000467")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.Expression" /> that represents the instance for instance method calls or null for static method calls.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the receiving object of the method.</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		public Expression Object
		{
			[Token(Token = "0x6000468")]
			[Address(RVA = "0x451A00", Offset = "0x450E00", VA = "0x10451A00")]
			get
			{
				return null;
			}
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000469")]
		[Address(RVA = "0xA11CF0", Offset = "0xA110F0", VA = "0x10A11CF0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046A")]
		[Address(RVA = "0xA11D60", Offset = "0xA11160", VA = "0x10A11D60", Slot = "13")]
		[ExcludeFromCodeCoverage]
		internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args)
		{
			return null;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046B")]
		[Address(RVA = "0xA11D20", Offset = "0xA11120", VA = "0x10A11D20", Slot = "14")]
		[ExcludeFromCodeCoverage]
		public virtual Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x170000C1")]
		[ExcludeFromCodeCoverage]
		public virtual int ArgumentCount
		{
			[Token(Token = "0x600046C")]
			[Address(RVA = "0xA11DA0", Offset = "0xA111A0", VA = "0x10A11DA0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0400017C RID: 380
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400017C")]
		[CompilerGenerated]
		private readonly MethodInfo <Method>k__BackingField;
	}
}
