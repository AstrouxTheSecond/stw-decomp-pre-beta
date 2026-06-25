using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents one case of a <see cref="T:System.Linq.Expressions.SwitchExpression" />.</summary>
	// Token: 0x020000B9 RID: 185
	[Token(Token = "0x20000B9")]
	[DebuggerTypeProxy(typeof(Expression.SwitchCaseProxy))]
	public sealed class SwitchCase
	{
		/// <summary>Gets the values of this case. This case is selected for execution when the <see cref="P:System.Linq.Expressions.SwitchExpression.SwitchValue" /> matches any of these values.</summary>
		/// <returns>The read-only collection of the values for this case block.</returns>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011E")]
		public ReadOnlyCollection<Expression> TestValues
		{
			[Token(Token = "0x600054B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the body of this case.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object that represents the body of the case block.</returns>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011F")]
		public Expression Body
		{
			[Token(Token = "0x600054C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x040001A1 RID: 417
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A1")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<Expression> <TestValues>k__BackingField;

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A2")]
		[CompilerGenerated]
		private readonly Expression <Body>k__BackingField;
	}
}
