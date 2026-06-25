using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies the event log channel for the event.</summary>
	// Token: 0x0200064A RID: 1610
	[Token(Token = "0x200064A")]
	[FriendAccessAllowed]
	public enum EventChannel : byte
	{
		/// <summary>No channel specified.</summary>
		// Token: 0x040019DD RID: 6621
		[Token(Token = "0x40019DD")]
		None,
		/// <summary>The administrator log channel.</summary>
		// Token: 0x040019DE RID: 6622
		[Token(Token = "0x40019DE")]
		Admin = 16,
		/// <summary>The operational channel.</summary>
		// Token: 0x040019DF RID: 6623
		[Token(Token = "0x40019DF")]
		Operational,
		/// <summary>The analytic channel.</summary>
		// Token: 0x040019E0 RID: 6624
		[Token(Token = "0x40019E0")]
		Analytic,
		/// <summary>The debug channel.</summary>
		// Token: 0x040019E1 RID: 6625
		[Token(Token = "0x40019E1")]
		Debug
	}
}
