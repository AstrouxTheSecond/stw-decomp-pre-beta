using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Describes the version of data in a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x02000046 RID: 70
	[Token(Token = "0x2000046")]
	[Flags]
	public enum DataViewRowState
	{
		/// <summary>None.</summary>
		// Token: 0x0400014A RID: 330
		[Token(Token = "0x400014A")]
		None = 0,
		/// <summary>An unchanged row.</summary>
		// Token: 0x0400014B RID: 331
		[Token(Token = "0x400014B")]
		Unchanged = 2,
		/// <summary>A new row.</summary>
		// Token: 0x0400014C RID: 332
		[Token(Token = "0x400014C")]
		Added = 4,
		/// <summary>A deleted row.</summary>
		// Token: 0x0400014D RID: 333
		[Token(Token = "0x400014D")]
		Deleted = 8,
		/// <summary>A current version of original data that has been modified (see <see langword="ModifiedOriginal" />).</summary>
		// Token: 0x0400014E RID: 334
		[Token(Token = "0x400014E")]
		ModifiedCurrent = 16,
		/// <summary>The original version of the data that was modified. (Although the data has since been modified, it is available as <see langword="ModifiedCurrent" />).</summary>
		// Token: 0x0400014F RID: 335
		[Token(Token = "0x400014F")]
		ModifiedOriginal = 32,
		/// <summary>Original rows including unchanged and deleted rows.</summary>
		// Token: 0x04000150 RID: 336
		[Token(Token = "0x4000150")]
		OriginalRows = 42,
		/// <summary>Current rows including unchanged, new, and modified rows. By default, <see cref="T:System.Data.DataViewRowState" /> is set to CurrentRows.</summary>
		// Token: 0x04000151 RID: 337
		[Token(Token = "0x4000151")]
		CurrentRows = 22
	}
}
