using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Determines the action that occurs when the <see cref="M:System.Data.DataSet.AcceptChanges" /> or <see cref="M:System.Data.DataTable.RejectChanges" /> method is invoked on a <see cref="T:System.Data.DataTable" /> with a <see cref="T:System.Data.ForeignKeyConstraint" />.</summary>
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public enum AcceptRejectRule
	{
		/// <summary>No action occurs (default).</summary>
		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		None,
		/// <summary>Changes are cascaded across the relationship.</summary>
		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		Cascade
	}
}
