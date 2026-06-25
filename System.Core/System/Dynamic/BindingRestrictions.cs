using System;
using System.Diagnostics;
using System.Linq.Expressions;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents a set of binding restrictions on the <see cref="T:System.Dynamic.DynamicMetaObject" /> under which the dynamic binding is valid.</summary>
	// Token: 0x02000251 RID: 593
	[Token(Token = "0x2000251")]
	[DebuggerTypeProxy(typeof(BindingRestrictions.BindingRestrictionsProxy))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x273E0", Offset = "0x267E0")]
	public abstract class BindingRestrictions
	{
		// Token: 0x06000B3F RID: 2879 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B3F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private BindingRestrictions()
		{
		}

		// Token: 0x06000B40 RID: 2880
		[Token(Token = "0x6000B40")]
		[Address(Slot = "4")]
		internal abstract Expression GetExpression();

		/// <summary>Creates the <see cref="T:System.Linq.Expressions.Expression" /> representing the binding restrictions.</summary>
		/// <returns>The expression tree representing the restrictions.</returns>
		// Token: 0x06000B41 RID: 2881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B41")]
		[Address(RVA = "0x4508F0", Offset = "0x44FCF0", VA = "0x104508F0")]
		public Expression ToExpression()
		{
			return null;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B42")]
		[Address(RVA = "0x450910", Offset = "0x44FD10", VA = "0x10450910")]
		static BindingRestrictions()
		{
		}

		/// <summary>Represents an empty set of binding restrictions. This field is read only.</summary>
		// Token: 0x04000407 RID: 1031
		[Token(Token = "0x4000407")]
		public static readonly BindingRestrictions Empty;

		// Token: 0x02000252 RID: 594
		[Token(Token = "0x2000252")]
		private sealed class CustomRestriction : BindingRestrictions
		{
			// Token: 0x06000B43 RID: 2883 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B43")]
			[Address(RVA = "0x452FC0", Offset = "0x4523C0", VA = "0x10452FC0")]
			internal CustomRestriction(Expression expression)
			{
			}

			// Token: 0x06000B44 RID: 2884 RVA: 0x00006090 File Offset: 0x00004290
			[Token(Token = "0x6000B44")]
			[Address(RVA = "0x452F30", Offset = "0x452330", VA = "0x10452F30", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default(bool);
			}

			// Token: 0x06000B45 RID: 2885 RVA: 0x000060A8 File Offset: 0x000042A8
			[Token(Token = "0x6000B45")]
			[Address(RVA = "0x452F90", Offset = "0x452390", VA = "0x10452F90", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x06000B46 RID: 2886 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B46")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			internal override Expression GetExpression()
			{
				return null;
			}

			// Token: 0x04000408 RID: 1032
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000408")]
			private readonly Expression _expression;
		}

		// Token: 0x02000253 RID: 595
		[Token(Token = "0x2000253")]
		private sealed class BindingRestrictionsProxy
		{
		}
	}
}
