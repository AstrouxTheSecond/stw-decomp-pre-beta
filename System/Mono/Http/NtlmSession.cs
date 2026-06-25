using System;
using System.Net;
using Cpp2IlInjected;
using Mono.Security.Protocol.Ntlm;

namespace Mono.Http
{
	// Token: 0x0200006E RID: 110
	[Token(Token = "0x200006E")]
	internal class NtlmSession
	{
		// Token: 0x060001CB RID: 459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NtlmSession()
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x5DB8F0", Offset = "0x5DACF0", VA = "0x105DB8F0")]
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x04000124 RID: 292
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000124")]
		private MessageBase message;
	}
}
