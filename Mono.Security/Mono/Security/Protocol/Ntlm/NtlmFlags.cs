using System;
using Cpp2IlInjected;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	[Flags]
	public enum NtlmFlags
	{
		// Token: 0x04000059 RID: 89
		[Token(Token = "0x4000059")]
		NegotiateUnicode = 1,
		// Token: 0x0400005A RID: 90
		[Token(Token = "0x400005A")]
		NegotiateOem = 2,
		// Token: 0x0400005B RID: 91
		[Token(Token = "0x400005B")]
		RequestTarget = 4,
		// Token: 0x0400005C RID: 92
		[Token(Token = "0x400005C")]
		NegotiateNtlm = 512,
		// Token: 0x0400005D RID: 93
		[Token(Token = "0x400005D")]
		NegotiateDomainSupplied = 4096,
		// Token: 0x0400005E RID: 94
		[Token(Token = "0x400005E")]
		NegotiateWorkstationSupplied = 8192,
		// Token: 0x0400005F RID: 95
		[Token(Token = "0x400005F")]
		NegotiateAlwaysSign = 32768,
		// Token: 0x04000060 RID: 96
		[Token(Token = "0x4000060")]
		NegotiateNtlm2Key = 524288,
		// Token: 0x04000061 RID: 97
		[Token(Token = "0x4000061")]
		Negotiate128 = 536870912,
		// Token: 0x04000062 RID: 98
		[Token(Token = "0x4000062")]
		Negotiate56 = -2147483648
	}
}
