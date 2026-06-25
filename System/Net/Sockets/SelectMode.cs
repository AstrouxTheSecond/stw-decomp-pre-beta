using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Defines the polling modes for the <see cref="M:System.Net.Sockets.Socket.Poll(System.Int32,System.Net.Sockets.SelectMode)" /> method.</summary>
	// Token: 0x020001F0 RID: 496
	[Token(Token = "0x20001F0")]
	public enum SelectMode
	{
		/// <summary>Read status mode.</summary>
		// Token: 0x04000858 RID: 2136
		[Token(Token = "0x4000858")]
		SelectRead,
		/// <summary>Write status mode.</summary>
		// Token: 0x04000859 RID: 2137
		[Token(Token = "0x4000859")]
		SelectWrite,
		/// <summary>Error status mode.</summary>
		// Token: 0x0400085A RID: 2138
		[Token(Token = "0x400085A")]
		SelectError
	}
}
