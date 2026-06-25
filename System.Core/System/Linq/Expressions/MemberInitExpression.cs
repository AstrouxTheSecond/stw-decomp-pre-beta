using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents calling a constructor and initializing one or more members of the new object.</summary>
	// Token: 0x0200009B RID: 155
	[Token(Token = "0x200009B")]
	[DebuggerTypeProxy(typeof(Expression.MemberInitExpressionProxy))]
	public sealed class MemberInitExpression : Expression
	{
		/// <summary>Gets the expression that represents the constructor call.</summary>
		/// <returns>A <see cref="T:System.Linq.Expressions.NewExpression" /> that represents the constructor call.</returns>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B9")]
		public NewExpression NewExpression
		{
			[Token(Token = "0x600045F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the bindings that describe how to initialize the members of the newly created object.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Linq.Expressions.MemberBinding" /> objects which describe how to initialize the members.</returns>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BA")]
		public ReadOnlyCollection<MemberBinding> Bindings
		{
			[Token(Token = "0x6000460")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x04000178 RID: 376
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000178")]
		[CompilerGenerated]
		private readonly NewExpression <NewExpression>k__BackingField;

		// Token: 0x04000179 RID: 377
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000179")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<MemberBinding> <Bindings>k__BackingField;
	}
}
