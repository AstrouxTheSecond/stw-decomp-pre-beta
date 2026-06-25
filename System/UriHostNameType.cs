using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Defines host name types for the <see cref="M:System.Uri.CheckHostName(System.String)" /> method.</summary>
	// Token: 0x02000082 RID: 130
	[Token(Token = "0x2000082")]
	public enum UriHostNameType
	{
		/// <summary>The type of the host name is not supplied.</summary>
		// Token: 0x040001E4 RID: 484
		[Token(Token = "0x40001E4")]
		Unknown,
		/// <summary>The host is set, but the type cannot be determined.</summary>
		// Token: 0x040001E5 RID: 485
		[Token(Token = "0x40001E5")]
		Basic,
		/// <summary>The host name is a domain name system (DNS) style host name.</summary>
		// Token: 0x040001E6 RID: 486
		[Token(Token = "0x40001E6")]
		Dns,
		/// <summary>The host name is an Internet Protocol (IP) version 4 host address.</summary>
		// Token: 0x040001E7 RID: 487
		[Token(Token = "0x40001E7")]
		IPv4,
		/// <summary>The host name is an Internet Protocol (IP) version 6 host address.</summary>
		// Token: 0x040001E8 RID: 488
		[Token(Token = "0x40001E8")]
		IPv6
	}
}
