using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents an unconditional jump. This includes return statements, break and continue statements, and other jumps.</summary>
	// Token: 0x0200007C RID: 124
	[Token(Token = "0x200007C")]
	[DebuggerTypeProxy(typeof(Expression.GotoExpressionProxy))]
	public sealed class GotoExpression : Expression
	{
		// Token: 0x060003CE RID: 974 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x9BEA40", Offset = "0x9BDE40", VA = "0x109BEA40")]
		internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.GotoExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000078")]
		public sealed override Type Type
		{
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x17000079")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60003D0")]
			[Address(RVA = "0x825D80", Offset = "0x825180", VA = "0x10825D80", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>The value passed to the target, or null if the target is of type System.Void.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object representing the value passed to the target or null.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007A")]
		public Expression Value
		{
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The target label where this node jumps to.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.LabelTarget" /> object representing the target label for this node.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007B")]
		public LabelTarget Target
		{
			[Token(Token = "0x60003D2")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The kind of the "go to" expression. Serves information purposes only.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.GotoExpressionKind" /> object representing the kind of the "go to" expression.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x1700007C")]
		public GotoExpressionKind Kind
		{
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return GotoExpressionKind.Goto;
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x9BE980", Offset = "0x9BDD80", VA = "0x109BE980", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="target">The <see cref="P:System.Linq.Expressions.GotoExpression.Target" /> property of the result. </param>
		/// <param name="value">The <see cref="P:System.Linq.Expressions.GotoExpression.Value" /> property of the result. </param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x060003D5 RID: 981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0x9BE9B0", Offset = "0x9BDDB0", VA = "0x109BE9B0")]
		public GotoExpression Update(LabelTarget target, Expression value)
		{
			return null;
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000142")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000143")]
		[CompilerGenerated]
		private readonly Expression <Value>k__BackingField;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000144")]
		[CompilerGenerated]
		private readonly LabelTarget <Target>k__BackingField;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000145")]
		[CompilerGenerated]
		private readonly GotoExpressionKind <Kind>k__BackingField;
	}
}
