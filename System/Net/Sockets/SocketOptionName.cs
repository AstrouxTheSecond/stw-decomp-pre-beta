using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Defines configuration option names.</summary>
	// Token: 0x020001FA RID: 506
	[Token(Token = "0x20001FA")]
	public enum SocketOptionName
	{
		/// <summary>Record debugging information.</summary>
		// Token: 0x040008D0 RID: 2256
		[Token(Token = "0x40008D0")]
		Debug = 1,
		/// <summary>The socket is listening.</summary>
		// Token: 0x040008D1 RID: 2257
		[Token(Token = "0x40008D1")]
		AcceptConnection,
		/// <summary>Allows the socket to be bound to an address that is already in use.</summary>
		// Token: 0x040008D2 RID: 2258
		[Token(Token = "0x40008D2")]
		ReuseAddress = 4,
		/// <summary>Use keep-alives.</summary>
		// Token: 0x040008D3 RID: 2259
		[Token(Token = "0x40008D3")]
		KeepAlive = 8,
		/// <summary>Do not route; send the packet directly to the interface addresses.</summary>
		// Token: 0x040008D4 RID: 2260
		[Token(Token = "0x40008D4")]
		DontRoute = 16,
		/// <summary>Permit sending broadcast messages on the socket.</summary>
		// Token: 0x040008D5 RID: 2261
		[Token(Token = "0x40008D5")]
		Broadcast = 32,
		/// <summary>Bypass hardware when possible.</summary>
		// Token: 0x040008D6 RID: 2262
		[Token(Token = "0x40008D6")]
		UseLoopback = 64,
		/// <summary>Linger on close if unsent data is present.</summary>
		// Token: 0x040008D7 RID: 2263
		[Token(Token = "0x40008D7")]
		Linger = 128,
		/// <summary>Receives out-of-band data in the normal data stream.</summary>
		// Token: 0x040008D8 RID: 2264
		[Token(Token = "0x40008D8")]
		OutOfBandInline = 256,
		/// <summary>Close the socket gracefully without lingering.</summary>
		// Token: 0x040008D9 RID: 2265
		[Token(Token = "0x40008D9")]
		DontLinger = -129,
		/// <summary>Enables a socket to be bound for exclusive access.</summary>
		// Token: 0x040008DA RID: 2266
		[Token(Token = "0x40008DA")]
		ExclusiveAddressUse = -5,
		/// <summary>Specifies the total per-socket buffer space reserved for sends. This is unrelated to the maximum message size or the size of a TCP window.</summary>
		// Token: 0x040008DB RID: 2267
		[Token(Token = "0x40008DB")]
		SendBuffer = 4097,
		/// <summary>Specifies the total per-socket buffer space reserved for receives. This is unrelated to the maximum message size or the size of a TCP window.</summary>
		// Token: 0x040008DC RID: 2268
		[Token(Token = "0x40008DC")]
		ReceiveBuffer,
		/// <summary>Specifies the low water mark for <see cref="Overload:System.Net.Sockets.Socket.Send" /> operations.</summary>
		// Token: 0x040008DD RID: 2269
		[Token(Token = "0x40008DD")]
		SendLowWater,
		/// <summary>Specifies the low water mark for <see cref="Overload:System.Net.Sockets.Socket.Receive" /> operations.</summary>
		// Token: 0x040008DE RID: 2270
		[Token(Token = "0x40008DE")]
		ReceiveLowWater,
		/// <summary>Send a time-out. This option applies only to synchronous methods; it has no effect on asynchronous methods such as the <see cref="M:System.Net.Sockets.Socket.BeginSend(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</summary>
		// Token: 0x040008DF RID: 2271
		[Token(Token = "0x40008DF")]
		SendTimeout,
		/// <summary>Receive a time-out. This option applies only to synchronous methods; it has no effect on asynchronous methods such as the <see cref="M:System.Net.Sockets.Socket.BeginSend(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</summary>
		// Token: 0x040008E0 RID: 2272
		[Token(Token = "0x40008E0")]
		ReceiveTimeout,
		/// <summary>Gets the error status and clear.</summary>
		// Token: 0x040008E1 RID: 2273
		[Token(Token = "0x40008E1")]
		Error,
		/// <summary>Gets the socket type.</summary>
		// Token: 0x040008E2 RID: 2274
		[Token(Token = "0x40008E2")]
		Type,
		/// <summary>Indicates that the system should defer ephemeral port allocation for outbound connections. This is equivalent to using the Winsock2 SO_REUSE_UNICASTPORT socket option.</summary>
		// Token: 0x040008E3 RID: 2275
		[Token(Token = "0x40008E3")]
		ReuseUnicastPort = 12295,
		/// <summary>Not supported; will throw a <see cref="T:System.Net.Sockets.SocketException" /> if used.</summary>
		// Token: 0x040008E4 RID: 2276
		[Token(Token = "0x40008E4")]
		MaxConnections = 2147483647,
		/// <summary>Specifies the IP options to be inserted into outgoing datagrams.</summary>
		// Token: 0x040008E5 RID: 2277
		[Token(Token = "0x40008E5")]
		IPOptions = 1,
		/// <summary>Indicates that the application provides the IP header for outgoing datagrams.</summary>
		// Token: 0x040008E6 RID: 2278
		[Token(Token = "0x40008E6")]
		HeaderIncluded,
		/// <summary>Change the IP header type of the service field.</summary>
		// Token: 0x040008E7 RID: 2279
		[Token(Token = "0x40008E7")]
		TypeOfService,
		/// <summary>Set the IP header Time-to-Live field.</summary>
		// Token: 0x040008E8 RID: 2280
		[Token(Token = "0x40008E8")]
		IpTimeToLive,
		/// <summary>Set the interface for outgoing multicast packets.</summary>
		// Token: 0x040008E9 RID: 2281
		[Token(Token = "0x40008E9")]
		MulticastInterface = 9,
		/// <summary>An IP multicast Time to Live.</summary>
		// Token: 0x040008EA RID: 2282
		[Token(Token = "0x40008EA")]
		MulticastTimeToLive,
		/// <summary>An IP multicast loopback.</summary>
		// Token: 0x040008EB RID: 2283
		[Token(Token = "0x40008EB")]
		MulticastLoopback,
		/// <summary>Add an IP group membership.</summary>
		// Token: 0x040008EC RID: 2284
		[Token(Token = "0x40008EC")]
		AddMembership,
		/// <summary>Drop an IP group membership.</summary>
		// Token: 0x040008ED RID: 2285
		[Token(Token = "0x40008ED")]
		DropMembership,
		/// <summary>Do not fragment IP datagrams.</summary>
		// Token: 0x040008EE RID: 2286
		[Token(Token = "0x40008EE")]
		DontFragment,
		/// <summary>Join a source group.</summary>
		// Token: 0x040008EF RID: 2287
		[Token(Token = "0x40008EF")]
		AddSourceMembership,
		/// <summary>Drop a source group.</summary>
		// Token: 0x040008F0 RID: 2288
		[Token(Token = "0x40008F0")]
		DropSourceMembership,
		/// <summary>Block data from a source.</summary>
		// Token: 0x040008F1 RID: 2289
		[Token(Token = "0x40008F1")]
		BlockSource,
		/// <summary>Unblock a previously blocked source.</summary>
		// Token: 0x040008F2 RID: 2290
		[Token(Token = "0x40008F2")]
		UnblockSource,
		/// <summary>Return information about received packets.</summary>
		// Token: 0x040008F3 RID: 2291
		[Token(Token = "0x40008F3")]
		PacketInformation,
		/// <summary>Specifies the maximum number of router hops for an Internet Protocol version 6 (IPv6) packet. This is similar to Time to Live (TTL) for Internet Protocol version 4.</summary>
		// Token: 0x040008F4 RID: 2292
		[Token(Token = "0x40008F4")]
		HopLimit = 21,
		/// <summary>Enables restriction of a IPv6 socket to a specified scope, such as addresses with the same link local or site local prefix.This socket option enables applications to place access restrictions on IPv6 sockets. Such restrictions enable an application running on a private LAN to simply and robustly harden itself against external attacks. This socket option widens or narrows the scope of a listening socket, enabling unrestricted access from public and private users when appropriate, or restricting access only to the same site, as required. This socket option has defined protection levels specified in the <see cref="T:System.Net.Sockets.IPProtectionLevel" /> enumeration.</summary>
		// Token: 0x040008F5 RID: 2293
		[Token(Token = "0x40008F5")]
		IPProtectionLevel = 23,
		/// <summary>Indicates if a socket created for the AF_INET6 address family is restricted to IPv6 communications only. Sockets created for the AF_INET6 address family may be used for both IPv6 and IPv4 communications. Some applications may want to restrict their use of a socket created for the AF_INET6 address family to IPv6 communications only. When this value is non-zero (the default on Windows), a socket created for the AF_INET6 address family can be used to send and receive IPv6 packets only. When this value is zero, a socket created for the AF_INET6 address family can be used to send and receive packets to and from an IPv6 address or an IPv4 address. Note that the ability to interact with an IPv4 address requires the use of IPv4 mapped addresses. This socket option is supported on Windows Vista or later.</summary>
		// Token: 0x040008F6 RID: 2294
		[Token(Token = "0x40008F6")]
		IPv6Only = 27,
		/// <summary>Disables the Nagle algorithm for send coalescing.</summary>
		// Token: 0x040008F7 RID: 2295
		[Token(Token = "0x40008F7")]
		NoDelay = 1,
		/// <summary>Use urgent data as defined in RFC-1222. This option can be set only once; after it is set, it cannot be turned off.</summary>
		// Token: 0x040008F8 RID: 2296
		[Token(Token = "0x40008F8")]
		BsdUrgent,
		/// <summary>Use expedited data as defined in RFC-1222. This option can be set only once; after it is set, it cannot be turned off.</summary>
		// Token: 0x040008F9 RID: 2297
		[Token(Token = "0x40008F9")]
		Expedited = 2,
		/// <summary>Send UDP datagrams with checksum set to zero.</summary>
		// Token: 0x040008FA RID: 2298
		[Token(Token = "0x40008FA")]
		NoChecksum = 1,
		/// <summary>Set or get the UDP checksum coverage.</summary>
		// Token: 0x040008FB RID: 2299
		[Token(Token = "0x40008FB")]
		ChecksumCoverage = 20,
		/// <summary>Updates an accepted socket's properties by using those of an existing socket. This is equivalent to using the Winsock2 SO_UPDATE_ACCEPT_CONTEXT socket option and is supported only on connection-oriented sockets.</summary>
		// Token: 0x040008FC RID: 2300
		[Token(Token = "0x40008FC")]
		UpdateAcceptContext = 28683,
		/// <summary>Updates a connected socket's properties by using those of an existing socket. This is equivalent to using the Winsock2 SO_UPDATE_CONNECT_CONTEXT socket option and is supported only on connection-oriented sockets.</summary>
		// Token: 0x040008FD RID: 2301
		[Token(Token = "0x40008FD")]
		UpdateConnectContext = 28688
	}
}
