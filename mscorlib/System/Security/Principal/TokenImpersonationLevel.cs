using System;
using Cpp2IlInjected;

namespace System.Security.Principal
{
	/// <summary>Defines security impersonation levels. Security impersonation levels govern the degree to which a server process can act on behalf of a client process.</summary>
	// Token: 0x02000394 RID: 916
	[Token(Token = "0x2000394")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum TokenImpersonationLevel
	{
		/// <summary>The server process cannot obtain identification information about the client, and it cannot impersonate the client.</summary>
		// Token: 0x04001167 RID: 4455
		[Token(Token = "0x4001167")]
		Anonymous = 1,
		/// <summary>The server process can impersonate the client's security context on remote systems.</summary>
		// Token: 0x04001168 RID: 4456
		[Token(Token = "0x4001168")]
		Delegation = 4,
		/// <summary>The server process can obtain information about the client, such as security identifiers and privileges, but it cannot impersonate the client. This is useful for servers that export their own objects, for example, database products that export tables and views. Using the retrieved client-security information, the server can make access-validation decisions without being able to use other services that are using the client's security context.</summary>
		// Token: 0x04001169 RID: 4457
		[Token(Token = "0x4001169")]
		Identification = 2,
		/// <summary>The server process can impersonate the client's security context on its local system. The server cannot impersonate the client on remote systems.</summary>
		// Token: 0x0400116A RID: 4458
		[Token(Token = "0x400116A")]
		Impersonation,
		/// <summary>An impersonation level is not assigned.</summary>
		// Token: 0x0400116B RID: 4459
		[Token(Token = "0x400116B")]
		None = 0
	}
}
