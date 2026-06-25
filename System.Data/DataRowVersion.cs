using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Describes the version of a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	public enum DataRowVersion
	{
		/// <summary>The row contains its original values.</summary>
		// Token: 0x040000A4 RID: 164
		[Token(Token = "0x40000A4")]
		Original = 256,
		/// <summary>The row contains current values.</summary>
		// Token: 0x040000A5 RID: 165
		[Token(Token = "0x40000A5")]
		Current = 512,
		/// <summary>The row contains a proposed value.</summary>
		// Token: 0x040000A6 RID: 166
		[Token(Token = "0x40000A6")]
		Proposed = 1024,
		/// <summary>The default version of <see cref="T:System.Data.DataRowState" />. For a <see langword="DataRowState" /> value of <see langword="Added" />, <see langword="Modified" /> or <see langword="Deleted" />, the default version is <see langword="Current" />. For a <see cref="T:System.Data.DataRowState" /> value of <see langword="Detached" />, the version is <see langword="Proposed" />.</summary>
		// Token: 0x040000A7 RID: 167
		[Token(Token = "0x40000A7")]
		Default = 1536
	}
}
