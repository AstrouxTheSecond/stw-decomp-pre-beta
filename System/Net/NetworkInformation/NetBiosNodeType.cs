using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	/// <summary>Specifies the Network Basic Input/Output System (NetBIOS) node type.</summary>
	// Token: 0x02000210 RID: 528
	[Token(Token = "0x2000210")]
	public enum NetBiosNodeType
	{
		/// <summary>An unknown node type.</summary>
		// Token: 0x0400095C RID: 2396
		[Token(Token = "0x400095C")]
		Unknown,
		/// <summary>A broadcast node.</summary>
		// Token: 0x0400095D RID: 2397
		[Token(Token = "0x400095D")]
		Broadcast,
		/// <summary>A peer-to-peer node.</summary>
		// Token: 0x0400095E RID: 2398
		[Token(Token = "0x400095E")]
		Peer2Peer,
		/// <summary>A mixed node.</summary>
		// Token: 0x0400095F RID: 2399
		[Token(Token = "0x400095F")]
		Mixed = 4,
		/// <summary>A hybrid node.</summary>
		// Token: 0x04000960 RID: 2400
		[Token(Token = "0x4000960")]
		Hybrid = 8
	}
}
