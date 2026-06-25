using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies the tracking of activity start and stop events.</summary>
	// Token: 0x02000625 RID: 1573
	[Token(Token = "0x2000625")]
	[Flags]
	public enum EventActivityOptions
	{
		/// <summary>Use the default behavior for start and stop tracking.</summary>
		// Token: 0x0400192A RID: 6442
		[Token(Token = "0x400192A")]
		None = 0,
		/// <summary>Turn off start and stop tracking.</summary>
		// Token: 0x0400192B RID: 6443
		[Token(Token = "0x400192B")]
		Disable = 2,
		/// <summary>Allow recursive activity starts. By default, an activity cannot be recursive. That is, a sequence of Start A, Start A, Stop A, Stop A is not allowed. Unintentional recursive activities can occur if the app executes and for some the stop is not reached before another start is called.</summary>
		// Token: 0x0400192C RID: 6444
		[Token(Token = "0x400192C")]
		Recursive = 4,
		/// <summary>Allow overlapping activities. By default, activity starts and stops must be property nested. That is, a sequence of Start A, Start B, Stop A, Stop B is not allowed will result in B stopping at the same time as A.</summary>
		// Token: 0x0400192D RID: 6445
		[Token(Token = "0x400192D")]
		Detachable = 8
	}
}
