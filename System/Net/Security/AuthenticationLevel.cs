using System;
using Cpp2IlInjected;

namespace System.Net.Security
{
	/// <summary>Specifies client requirements for authentication and impersonation when using the <see cref="T:System.Net.WebRequest" /> class and derived classes to request a resource.</summary>
	// Token: 0x02000207 RID: 519
	[Token(Token = "0x2000207")]
	public enum AuthenticationLevel
	{
		/// <summary>No authentication is required for the client and server.</summary>
		// Token: 0x0400094D RID: 2381
		[Token(Token = "0x400094D")]
		None,
		/// <summary>The client and server should be authenticated. The request does not fail if the server is not authenticated. To determine whether mutual authentication occurred, check the value of the <see cref="P:System.Net.WebResponse.IsMutuallyAuthenticated" /> property.</summary>
		// Token: 0x0400094E RID: 2382
		[Token(Token = "0x400094E")]
		MutualAuthRequested,
		/// <summary>The client and server should be authenticated. If the server is not authenticated, your application will receive an <see cref="T:System.IO.IOException" /> with a <see cref="T:System.Net.ProtocolViolationException" /> inner exception that indicates that mutual authentication failed</summary>
		// Token: 0x0400094F RID: 2383
		[Token(Token = "0x400094F")]
		MutualAuthRequired
	}
}
