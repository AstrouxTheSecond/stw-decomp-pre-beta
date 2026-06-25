using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a constructor call that has a collection initializer.</summary>
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x2000093")]
	[DebuggerTypeProxy(typeof(Expression.ListInitExpressionProxy))]
	public sealed class ListInitExpression : Expression
	{
		/// <summary>Gets the expression that contains a call to the constructor of a collection type.</summary>
		/// <returns>A <see cref="T:System.Linq.Expressions.NewExpression" /> that represents the call to the constructor of a collection type.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AA")]
		public NewExpression NewExpression
		{
			[Token(Token = "0x6000443")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the element initializers that are used to initialize a collection.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Linq.Expressions.ElementInit" /> objects which represent the elements that are used to initialize the collection.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AB")]
		public ReadOnlyCollection<ElementInit> Initializers
		{
			[Token(Token = "0x6000444")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000169")]
		[CompilerGenerated]
		private readonly NewExpression <NewExpression>k__BackingField;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400016A")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<ElementInit> <Initializers>k__BackingField;
	}
}
