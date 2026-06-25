using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers that indicate the type of a refresh of the Properties window.</summary>
	// Token: 0x02000120 RID: 288
	[Token(Token = "0x2000120")]
	public enum RefreshProperties
	{
		/// <summary>No refresh is necessary.</summary>
		// Token: 0x04000410 RID: 1040
		[Token(Token = "0x4000410")]
		None,
		/// <summary>The properties should be requeried and the view should be refreshed.</summary>
		// Token: 0x04000411 RID: 1041
		[Token(Token = "0x4000411")]
		All,
		/// <summary>The view should be refreshed.</summary>
		// Token: 0x04000412 RID: 1042
		[Token(Token = "0x4000412")]
		Repaint
	}
}
