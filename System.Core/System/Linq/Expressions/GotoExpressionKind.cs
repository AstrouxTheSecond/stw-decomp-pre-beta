using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Specifies what kind of jump this <see cref="T:System.Linq.Expressions.GotoExpression" /> represents.</summary>
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	public enum GotoExpressionKind
	{
		/// <summary>A <see cref="T:System.Linq.Expressions.GotoExpression" /> that represents a jump to some location.</summary>
		// Token: 0x0400013E RID: 318
		[Token(Token = "0x400013E")]
		Goto,
		/// <summary>A <see cref="T:System.Linq.Expressions.GotoExpression" /> that represents a return statement.</summary>
		// Token: 0x0400013F RID: 319
		[Token(Token = "0x400013F")]
		Return,
		/// <summary>A <see cref="T:System.Linq.Expressions.GotoExpression" /> that represents a break statement.</summary>
		// Token: 0x04000140 RID: 320
		[Token(Token = "0x4000140")]
		Break,
		/// <summary>A <see cref="T:System.Linq.Expressions.GotoExpression" /> that represents a continue statement.</summary>
		// Token: 0x04000141 RID: 321
		[Token(Token = "0x4000141")]
		Continue
	}
}
