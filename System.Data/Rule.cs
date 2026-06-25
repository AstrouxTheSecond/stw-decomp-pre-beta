using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Indicates the action that occurs when a <see cref="T:System.Data.ForeignKeyConstraint" /> is enforced.</summary>
	// Token: 0x02000079 RID: 121
	[Token(Token = "0x2000079")]
	public enum Rule
	{
		/// <summary>No action taken on related rows.</summary>
		// Token: 0x0400027B RID: 635
		[Token(Token = "0x400027B")]
		None,
		/// <summary>Delete or update related rows. This is the default.</summary>
		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		Cascade,
		/// <summary>Set values in related rows to <see langword="DBNull" />.</summary>
		// Token: 0x0400027D RID: 637
		[Token(Token = "0x400027D")]
		SetNull,
		/// <summary>Set values in related rows to the value contained in the <see cref="P:System.Data.DataColumn.DefaultValue" /> property.</summary>
		// Token: 0x0400027E RID: 638
		[Token(Token = "0x400027E")]
		SetDefault
	}
}
