using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>An expression that provides runtime read/write permission for variables.</summary>
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	[DebuggerTypeProxy(typeof(Expression.RuntimeVariablesExpressionProxy))]
	public sealed class RuntimeVariablesExpression : Expression
	{
		/// <summary>The variables or parameters to which to provide runtime access.</summary>
		/// <returns>The read-only collection containing parameters that will be provided the runtime access.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DF")]
		public ReadOnlyCollection<ParameterExpression> Variables
		{
			[Token(Token = "0x60004C3")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400019D RID: 413
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019D")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<ParameterExpression> <Variables>k__BackingField;
	}
}
