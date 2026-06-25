using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Defines error codes for the <see cref="T:System.Net.Sockets.Socket" /> class.</summary>
	// Token: 0x020001F7 RID: 503
	[Token(Token = "0x20001F7")]
	public enum SocketError
	{
		/// <summary>The <see cref="T:System.Net.Sockets.Socket" /> operation succeeded.</summary>
		// Token: 0x0400088F RID: 2191
		[Token(Token = "0x400088F")]
		Success,
		/// <summary>An unspecified <see cref="T:System.Net.Sockets.Socket" /> error has occurred.</summary>
		// Token: 0x04000890 RID: 2192
		[Token(Token = "0x4000890")]
		SocketError = -1,
		/// <summary>A blocking <see cref="T:System.Net.Sockets.Socket" /> call was canceled.</summary>
		// Token: 0x04000891 RID: 2193
		[Token(Token = "0x4000891")]
		Interrupted = 10004,
		/// <summary>An attempt was made to access a <see cref="T:System.Net.Sockets.Socket" /> in a way that is forbidden by its access permissions.</summary>
		// Token: 0x04000892 RID: 2194
		[Token(Token = "0x4000892")]
		AccessDenied = 10013,
		/// <summary>An invalid pointer address was detected by the underlying socket provider.</summary>
		// Token: 0x04000893 RID: 2195
		[Token(Token = "0x4000893")]
		Fault,
		/// <summary>An invalid argument was supplied to a <see cref="T:System.Net.Sockets.Socket" /> member.</summary>
		// Token: 0x04000894 RID: 2196
		[Token(Token = "0x4000894")]
		InvalidArgument = 10022,
		/// <summary>There are too many open sockets in the underlying socket provider.</summary>
		// Token: 0x04000895 RID: 2197
		[Token(Token = "0x4000895")]
		TooManyOpenSockets = 10024,
		/// <summary>An operation on a nonblocking socket cannot be completed immediately.</summary>
		// Token: 0x04000896 RID: 2198
		[Token(Token = "0x4000896")]
		WouldBlock = 10035,
		/// <summary>A blocking operation is in progress.</summary>
		// Token: 0x04000897 RID: 2199
		[Token(Token = "0x4000897")]
		InProgress,
		/// <summary>The nonblocking <see cref="T:System.Net.Sockets.Socket" /> already has an operation in progress.</summary>
		// Token: 0x04000898 RID: 2200
		[Token(Token = "0x4000898")]
		AlreadyInProgress,
		/// <summary>A <see cref="T:System.Net.Sockets.Socket" /> operation was attempted on a non-socket.</summary>
		// Token: 0x04000899 RID: 2201
		[Token(Token = "0x4000899")]
		NotSocket,
		/// <summary>A required address was omitted from an operation on a <see cref="T:System.Net.Sockets.Socket" />.</summary>
		// Token: 0x0400089A RID: 2202
		[Token(Token = "0x400089A")]
		DestinationAddressRequired,
		/// <summary>The datagram is too long.</summary>
		// Token: 0x0400089B RID: 2203
		[Token(Token = "0x400089B")]
		MessageSize,
		/// <summary>The protocol type is incorrect for this <see cref="T:System.Net.Sockets.Socket" />.</summary>
		// Token: 0x0400089C RID: 2204
		[Token(Token = "0x400089C")]
		ProtocolType,
		/// <summary>An unknown, invalid, or unsupported option or level was used with a <see cref="T:System.Net.Sockets.Socket" />.</summary>
		// Token: 0x0400089D RID: 2205
		[Token(Token = "0x400089D")]
		ProtocolOption,
		/// <summary>The protocol is not implemented or has not been configured.</summary>
		// Token: 0x0400089E RID: 2206
		[Token(Token = "0x400089E")]
		ProtocolNotSupported,
		/// <summary>The support for the specified socket type does not exist in this address family.</summary>
		// Token: 0x0400089F RID: 2207
		[Token(Token = "0x400089F")]
		SocketNotSupported,
		/// <summary>The address family is not supported by the protocol family.</summary>
		// Token: 0x040008A0 RID: 2208
		[Token(Token = "0x40008A0")]
		OperationNotSupported,
		/// <summary>The protocol family is not implemented or has not been configured.</summary>
		// Token: 0x040008A1 RID: 2209
		[Token(Token = "0x40008A1")]
		ProtocolFamilyNotSupported,
		/// <summary>The address family specified is not supported. This error is returned if the IPv6 address family was specified and the IPv6 stack is not installed on the local machine. This error is returned if the IPv4 address family was specified and the IPv4 stack is not installed on the local machine.</summary>
		// Token: 0x040008A2 RID: 2210
		[Token(Token = "0x40008A2")]
		AddressFamilyNotSupported,
		/// <summary>Only one use of an address is normally permitted.</summary>
		// Token: 0x040008A3 RID: 2211
		[Token(Token = "0x40008A3")]
		AddressAlreadyInUse,
		/// <summary>The selected IP address is not valid in this context.</summary>
		// Token: 0x040008A4 RID: 2212
		[Token(Token = "0x40008A4")]
		AddressNotAvailable,
		/// <summary>The network is not available.</summary>
		// Token: 0x040008A5 RID: 2213
		[Token(Token = "0x40008A5")]
		NetworkDown,
		/// <summary>No route to the remote host exists.</summary>
		// Token: 0x040008A6 RID: 2214
		[Token(Token = "0x40008A6")]
		NetworkUnreachable,
		/// <summary>The application tried to set <see cref="F:System.Net.Sockets.SocketOptionName.KeepAlive" /> on a connection that has already timed out.</summary>
		// Token: 0x040008A7 RID: 2215
		[Token(Token = "0x40008A7")]
		NetworkReset,
		/// <summary>The connection was aborted by the .NET Framework or the underlying socket provider.</summary>
		// Token: 0x040008A8 RID: 2216
		[Token(Token = "0x40008A8")]
		ConnectionAborted,
		/// <summary>The connection was reset by the remote peer.</summary>
		// Token: 0x040008A9 RID: 2217
		[Token(Token = "0x40008A9")]
		ConnectionReset,
		/// <summary>No free buffer space is available for a <see cref="T:System.Net.Sockets.Socket" /> operation.</summary>
		// Token: 0x040008AA RID: 2218
		[Token(Token = "0x40008AA")]
		NoBufferSpaceAvailable,
		/// <summary>The <see cref="T:System.Net.Sockets.Socket" /> is already connected.</summary>
		// Token: 0x040008AB RID: 2219
		[Token(Token = "0x40008AB")]
		IsConnected,
		/// <summary>The application tried to send or receive data, and the <see cref="T:System.Net.Sockets.Socket" /> is not connected.</summary>
		// Token: 0x040008AC RID: 2220
		[Token(Token = "0x40008AC")]
		NotConnected,
		/// <summary>A request to send or receive data was disallowed because the <see cref="T:System.Net.Sockets.Socket" /> has already been closed.</summary>
		// Token: 0x040008AD RID: 2221
		[Token(Token = "0x40008AD")]
		Shutdown,
		/// <summary>The connection attempt timed out, or the connected host has failed to respond.</summary>
		// Token: 0x040008AE RID: 2222
		[Token(Token = "0x40008AE")]
		TimedOut = 10060,
		/// <summary>The remote host is actively refusing a connection.</summary>
		// Token: 0x040008AF RID: 2223
		[Token(Token = "0x40008AF")]
		ConnectionRefused,
		/// <summary>The operation failed because the remote host is down.</summary>
		// Token: 0x040008B0 RID: 2224
		[Token(Token = "0x40008B0")]
		HostDown = 10064,
		/// <summary>There is no network route to the specified host.</summary>
		// Token: 0x040008B1 RID: 2225
		[Token(Token = "0x40008B1")]
		HostUnreachable,
		/// <summary>Too many processes are using the underlying socket provider.</summary>
		// Token: 0x040008B2 RID: 2226
		[Token(Token = "0x40008B2")]
		ProcessLimit = 10067,
		/// <summary>The network subsystem is unavailable.</summary>
		// Token: 0x040008B3 RID: 2227
		[Token(Token = "0x40008B3")]
		SystemNotReady = 10091,
		/// <summary>The version of the underlying socket provider is out of range.</summary>
		// Token: 0x040008B4 RID: 2228
		[Token(Token = "0x40008B4")]
		VersionNotSupported,
		/// <summary>The underlying socket provider has not been initialized.</summary>
		// Token: 0x040008B5 RID: 2229
		[Token(Token = "0x40008B5")]
		NotInitialized,
		/// <summary>A graceful shutdown is in progress.</summary>
		// Token: 0x040008B6 RID: 2230
		[Token(Token = "0x40008B6")]
		Disconnecting = 10101,
		/// <summary>The specified class was not found.</summary>
		// Token: 0x040008B7 RID: 2231
		[Token(Token = "0x40008B7")]
		TypeNotFound = 10109,
		/// <summary>No such host is known. The name is not an official host name or alias.</summary>
		// Token: 0x040008B8 RID: 2232
		[Token(Token = "0x40008B8")]
		HostNotFound = 11001,
		/// <summary>The name of the host could not be resolved. Try again later.</summary>
		// Token: 0x040008B9 RID: 2233
		[Token(Token = "0x40008B9")]
		TryAgain,
		/// <summary>The error is unrecoverable or the requested database cannot be located.</summary>
		// Token: 0x040008BA RID: 2234
		[Token(Token = "0x40008BA")]
		NoRecovery,
		/// <summary>The requested name or IP address was not found on the name server.</summary>
		// Token: 0x040008BB RID: 2235
		[Token(Token = "0x40008BB")]
		NoData,
		/// <summary>The application has initiated an overlapped operation that cannot be completed immediately.</summary>
		// Token: 0x040008BC RID: 2236
		[Token(Token = "0x40008BC")]
		IOPending = 997,
		/// <summary>The overlapped operation was aborted due to the closure of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		// Token: 0x040008BD RID: 2237
		[Token(Token = "0x40008BD")]
		OperationAborted = 995
	}
}
