using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Describes an action performed on a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	[Flags]
	public enum DataRowAction
	{
		/// <summary>The row has not changed.</summary>
		// Token: 0x04000090 RID: 144
		[Token(Token = "0x4000090")]
		Nothing = 0,
		/// <summary>The row was deleted from the table.</summary>
		// Token: 0x04000091 RID: 145
		[Token(Token = "0x4000091")]
		Delete = 1,
		/// <summary>The row has changed.</summary>
		// Token: 0x04000092 RID: 146
		[Token(Token = "0x4000092")]
		Change = 2,
		/// <summary>The most recent change to the row has been rolled back.</summary>
		// Token: 0x04000093 RID: 147
		[Token(Token = "0x4000093")]
		Rollback = 4,
		/// <summary>The changes to the row have been committed.</summary>
		// Token: 0x04000094 RID: 148
		[Token(Token = "0x4000094")]
		Commit = 8,
		/// <summary>The row has been added to the table.</summary>
		// Token: 0x04000095 RID: 149
		[Token(Token = "0x4000095")]
		Add = 16,
		/// <summary>The original version of the row has been changed.</summary>
		// Token: 0x04000096 RID: 150
		[Token(Token = "0x4000096")]
		ChangeOriginal = 32,
		/// <summary>The original and the current versions of the row have been changed.</summary>
		// Token: 0x04000097 RID: 151
		[Token(Token = "0x4000097")]
		ChangeCurrentAndOriginal = 64
	}
}
