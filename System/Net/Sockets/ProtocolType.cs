using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Specifies the protocols that the <see cref="T:System.Net.Sockets.Socket" /> class supports.</summary>
	// Token: 0x020001EF RID: 495
	[Token(Token = "0x20001EF")]
	public enum ProtocolType
	{
		/// <summary>Internet Protocol.</summary>
		// Token: 0x0400083E RID: 2110
		[Token(Token = "0x400083E")]
		IP,
		/// <summary>IPv6 Hop by Hop Options header.</summary>
		// Token: 0x0400083F RID: 2111
		[Token(Token = "0x400083F")]
		IPv6HopByHopOptions = 0,
		/// <summary>Internet Control Message Protocol.</summary>
		// Token: 0x04000840 RID: 2112
		[Token(Token = "0x4000840")]
		Icmp,
		/// <summary>Internet Group Management Protocol.</summary>
		// Token: 0x04000841 RID: 2113
		[Token(Token = "0x4000841")]
		Igmp,
		/// <summary>Gateway To Gateway Protocol.</summary>
		// Token: 0x04000842 RID: 2114
		[Token(Token = "0x4000842")]
		Ggp,
		/// <summary>Internet Protocol version 4.</summary>
		// Token: 0x04000843 RID: 2115
		[Token(Token = "0x4000843")]
		IPv4,
		/// <summary>Transmission Control Protocol.</summary>
		// Token: 0x04000844 RID: 2116
		[Token(Token = "0x4000844")]
		Tcp = 6,
		/// <summary>PARC Universal Packet Protocol.</summary>
		// Token: 0x04000845 RID: 2117
		[Token(Token = "0x4000845")]
		Pup = 12,
		/// <summary>User Datagram Protocol.</summary>
		// Token: 0x04000846 RID: 2118
		[Token(Token = "0x4000846")]
		Udp = 17,
		/// <summary>Internet Datagram Protocol.</summary>
		// Token: 0x04000847 RID: 2119
		[Token(Token = "0x4000847")]
		Idp = 22,
		/// <summary>Internet Protocol version 6 (IPv6).</summary>
		// Token: 0x04000848 RID: 2120
		[Token(Token = "0x4000848")]
		IPv6 = 41,
		/// <summary>IPv6 Routing header.</summary>
		// Token: 0x04000849 RID: 2121
		[Token(Token = "0x4000849")]
		IPv6RoutingHeader = 43,
		/// <summary>IPv6 Fragment header.</summary>
		// Token: 0x0400084A RID: 2122
		[Token(Token = "0x400084A")]
		IPv6FragmentHeader,
		/// <summary>IPv6 Encapsulating Security Payload header.</summary>
		// Token: 0x0400084B RID: 2123
		[Token(Token = "0x400084B")]
		IPSecEncapsulatingSecurityPayload = 50,
		/// <summary>IPv6 Authentication header. For details, see RFC 2292 section 2.2.1, available at https://www.ietf.org.</summary>
		// Token: 0x0400084C RID: 2124
		[Token(Token = "0x400084C")]
		IPSecAuthenticationHeader,
		/// <summary>Internet Control Message Protocol for IPv6.</summary>
		// Token: 0x0400084D RID: 2125
		[Token(Token = "0x400084D")]
		IcmpV6 = 58,
		/// <summary>IPv6 No next header.</summary>
		// Token: 0x0400084E RID: 2126
		[Token(Token = "0x400084E")]
		IPv6NoNextHeader,
		/// <summary>IPv6 Destination Options header.</summary>
		// Token: 0x0400084F RID: 2127
		[Token(Token = "0x400084F")]
		IPv6DestinationOptions,
		/// <summary>Net Disk Protocol (unofficial).</summary>
		// Token: 0x04000850 RID: 2128
		[Token(Token = "0x4000850")]
		ND = 77,
		/// <summary>Raw IP packet protocol.</summary>
		// Token: 0x04000851 RID: 2129
		[Token(Token = "0x4000851")]
		Raw = 255,
		/// <summary>Unspecified protocol.</summary>
		// Token: 0x04000852 RID: 2130
		[Token(Token = "0x4000852")]
		Unspecified = 0,
		/// <summary>Internet Packet Exchange Protocol.</summary>
		// Token: 0x04000853 RID: 2131
		[Token(Token = "0x4000853")]
		Ipx = 1000,
		/// <summary>Sequenced Packet Exchange protocol.</summary>
		// Token: 0x04000854 RID: 2132
		[Token(Token = "0x4000854")]
		Spx = 1256,
		/// <summary>Sequenced Packet Exchange version 2 protocol.</summary>
		// Token: 0x04000855 RID: 2133
		[Token(Token = "0x4000855")]
		SpxII,
		/// <summary>Unknown protocol.</summary>
		// Token: 0x04000856 RID: 2134
		[Token(Token = "0x4000856")]
		Unknown = -1
	}
}
