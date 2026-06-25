using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Specifies socket send and receive behaviors.</summary>
	// Token: 0x020001F8 RID: 504
	[Token(Token = "0x20001F8")]
	[Flags]
	public enum SocketFlags
	{
		/// <summary>Use no flags for this call.</summary>
		// Token: 0x040008BF RID: 2239
		[Token(Token = "0x40008BF")]
		None = 0,
		/// <summary>Process out-of-band data.</summary>
		// Token: 0x040008C0 RID: 2240
		[Token(Token = "0x40008C0")]
		OutOfBand = 1,
		/// <summary>Peek at the incoming message.</summary>
		// Token: 0x040008C1 RID: 2241
		[Token(Token = "0x40008C1")]
		Peek = 2,
		/// <summary>Send without using routing tables.</summary>
		// Token: 0x040008C2 RID: 2242
		[Token(Token = "0x40008C2")]
		DontRoute = 4,
		/// <summary>Provides a standard value for the number of WSABUF structures that are used to send and receive data. This value is not used or supported on .NET Framework 4.5.</summary>
		// Token: 0x040008C3 RID: 2243
		[Token(Token = "0x40008C3")]
		MaxIOVectorLength = 16,
		/// <summary>The message was too large to fit into the specified buffer and was truncated.</summary>
		// Token: 0x040008C4 RID: 2244
		[Token(Token = "0x40008C4")]
		Truncated = 256,
		/// <summary>Indicates that the control data did not fit into an internal 64-KB buffer and was truncated.</summary>
		// Token: 0x040008C5 RID: 2245
		[Token(Token = "0x40008C5")]
		ControlDataTruncated = 512,
		/// <summary>Indicates a broadcast packet.</summary>
		// Token: 0x040008C6 RID: 2246
		[Token(Token = "0x40008C6")]
		Broadcast = 1024,
		/// <summary>Indicates a multicast packet.</summary>
		// Token: 0x040008C7 RID: 2247
		[Token(Token = "0x40008C7")]
		Multicast = 2048,
		/// <summary>Partial send or receive for message.</summary>
		// Token: 0x040008C8 RID: 2248
		[Token(Token = "0x40008C8")]
		Partial = 32768
	}
}
