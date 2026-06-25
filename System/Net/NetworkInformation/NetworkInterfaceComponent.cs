using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	/// <summary>Specifies the Internet Protocol versions that are supported by a network interface.</summary>
	// Token: 0x0200020F RID: 527
	[Token(Token = "0x200020F")]
	public enum NetworkInterfaceComponent
	{
		/// <summary>Internet Protocol version 4.</summary>
		// Token: 0x04000959 RID: 2393
		[Token(Token = "0x4000959")]
		IPv4,
		/// <summary>Internet Protocol version 6.</summary>
		// Token: 0x0400095A RID: 2394
		[Token(Token = "0x400095A")]
		IPv6
	}
}
