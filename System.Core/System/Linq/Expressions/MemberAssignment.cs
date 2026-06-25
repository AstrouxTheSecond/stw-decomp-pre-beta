using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents assignment operation for a field or property of an object.</summary>
	// Token: 0x02000095 RID: 149
	[Token(Token = "0x2000095")]
	public sealed class MemberAssignment : MemberBinding
	{
		/// <summary>Gets the expression to assign to the field or property.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> that represents the value to assign to the field or property.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B1")]
		public Expression Expression
		{
			[Token(Token = "0x600044D")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400016E RID: 366
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400016E")]
		private readonly Expression _expression;
	}
}
