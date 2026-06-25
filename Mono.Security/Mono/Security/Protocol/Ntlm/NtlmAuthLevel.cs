using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	public enum NtlmAuthLevel
	{
		// Token: 0x04000054 RID: 84
		[Token(Token = "0x4000054")]
		LM_and_NTLM,
		// Token: 0x04000055 RID: 85
		[Token(Token = "0x4000055")]
		LM_and_NTLM_and_try_NTLMv2_Session,
		// Token: 0x04000056 RID: 86
		[Token(Token = "0x4000056")]
		NTLM_only,
		// Token: 0x04000057 RID: 87
		[Token(Token = "0x4000057")]
		NTLMv2_only
	}
}
