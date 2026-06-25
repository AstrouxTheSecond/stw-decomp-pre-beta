using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Defines status codes for the <see cref="T:System.Net.WebException" /> class.</summary>
	// Token: 0x0200017D RID: 381
	[Token(Token = "0x200017D")]
	public enum WebExceptionStatus
	{
		/// <summary>No error was encountered.</summary>
		// Token: 0x04000596 RID: 1430
		[Token(Token = "0x4000596")]
		Success,
		/// <summary>The name resolver service could not resolve the host name.</summary>
		// Token: 0x04000597 RID: 1431
		[Token(Token = "0x4000597")]
		NameResolutionFailure,
		/// <summary>The remote service point could not be contacted at the transport level.</summary>
		// Token: 0x04000598 RID: 1432
		[Token(Token = "0x4000598")]
		ConnectFailure,
		/// <summary>A complete response was not received from the remote server.</summary>
		// Token: 0x04000599 RID: 1433
		[Token(Token = "0x4000599")]
		ReceiveFailure,
		/// <summary>A complete request could not be sent to the remote server.</summary>
		// Token: 0x0400059A RID: 1434
		[Token(Token = "0x400059A")]
		SendFailure,
		/// <summary>The request was a pipelined request and the connection was closed before the response was received.</summary>
		// Token: 0x0400059B RID: 1435
		[Token(Token = "0x400059B")]
		PipelineFailure,
		/// <summary>The request was canceled, the <see cref="M:System.Net.WebRequest.Abort" /> method was called, or an unclassifiable error occurred. This is the default value for <see cref="P:System.Net.WebException.Status" />.</summary>
		// Token: 0x0400059C RID: 1436
		[Token(Token = "0x400059C")]
		RequestCanceled,
		/// <summary>The response received from the server was complete but indicated a protocol-level error. For example, an HTTP protocol error such as 401 Access Denied would use this status.</summary>
		// Token: 0x0400059D RID: 1437
		[Token(Token = "0x400059D")]
		ProtocolError,
		/// <summary>The connection was prematurely closed.</summary>
		// Token: 0x0400059E RID: 1438
		[Token(Token = "0x400059E")]
		ConnectionClosed,
		/// <summary>A server certificate could not be validated.</summary>
		// Token: 0x0400059F RID: 1439
		[Token(Token = "0x400059F")]
		TrustFailure,
		/// <summary>An error occurred while establishing a connection using SSL.</summary>
		// Token: 0x040005A0 RID: 1440
		[Token(Token = "0x40005A0")]
		SecureChannelFailure,
		/// <summary>The server response was not a valid HTTP response.</summary>
		// Token: 0x040005A1 RID: 1441
		[Token(Token = "0x40005A1")]
		ServerProtocolViolation,
		/// <summary>The connection for a request that specifies the Keep-alive header was closed unexpectedly.</summary>
		// Token: 0x040005A2 RID: 1442
		[Token(Token = "0x40005A2")]
		KeepAliveFailure,
		/// <summary>An internal asynchronous request is pending.</summary>
		// Token: 0x040005A3 RID: 1443
		[Token(Token = "0x40005A3")]
		Pending,
		/// <summary>No response was received during the time-out period for a request.</summary>
		// Token: 0x040005A4 RID: 1444
		[Token(Token = "0x40005A4")]
		Timeout,
		/// <summary>The name resolver service could not resolve the proxy host name.</summary>
		// Token: 0x040005A5 RID: 1445
		[Token(Token = "0x40005A5")]
		ProxyNameResolutionFailure,
		/// <summary>An exception of unknown type has occurred.</summary>
		// Token: 0x040005A6 RID: 1446
		[Token(Token = "0x40005A6")]
		UnknownError,
		/// <summary>A message was received that exceeded the specified limit when sending a request or receiving a response from the server.</summary>
		// Token: 0x040005A7 RID: 1447
		[Token(Token = "0x40005A7")]
		MessageLengthLimitExceeded,
		/// <summary>The specified cache entry was not found.</summary>
		// Token: 0x040005A8 RID: 1448
		[Token(Token = "0x40005A8")]
		CacheEntryNotFound,
		/// <summary>The request was not permitted by the cache policy. In general, this occurs when a request is not cacheable and the effective policy prohibits sending the request to the server. You might receive this status if a request method implies the presence of a request body, a request method requires direct interaction with the server, or a request contains a conditional header.</summary>
		// Token: 0x040005A9 RID: 1449
		[Token(Token = "0x40005A9")]
		RequestProhibitedByCachePolicy,
		/// <summary>This request was not permitted by the proxy.</summary>
		// Token: 0x040005AA RID: 1450
		[Token(Token = "0x40005AA")]
		RequestProhibitedByProxy
	}
}
