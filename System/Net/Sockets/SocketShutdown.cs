using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Defines constants that are used by the <see cref="M:System.Net.Sockets.Socket.Shutdown(System.Net.Sockets.SocketShutdown)" /> method.</summary>
	// Token: 0x020001FB RID: 507
	[Token(Token = "0x20001FB")]
	public enum SocketShutdown
	{
		/// <summary>Disables a <see cref="T:System.Net.Sockets.Socket" /> for receiving. This field is constant.</summary>
		// Token: 0x040008FF RID: 2303
		[Token(Token = "0x40008FF")]
		Receive,
		/// <summary>Disables a <see cref="T:System.Net.Sockets.Socket" /> for sending. This field is constant.</summary>
		// Token: 0x04000900 RID: 2304
		[Token(Token = "0x4000900")]
		Send,
		/// <summary>Disables a <see cref="T:System.Net.Sockets.Socket" /> for both sending and receiving. This field is constant.</summary>
		// Token: 0x04000901 RID: 2305
		[Token(Token = "0x4000901")]
		Both
	}
}
