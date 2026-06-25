using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	[Flags]
	public enum MonoSslPolicyErrors
	{
		// Token: 0x040001A6 RID: 422
		[Token(Token = "0x40001A6")]
		None = 0,
		// Token: 0x040001A7 RID: 423
		[Token(Token = "0x40001A7")]
		RemoteCertificateNotAvailable = 1,
		// Token: 0x040001A8 RID: 424
		[Token(Token = "0x40001A8")]
		RemoteCertificateNameMismatch = 2,
		// Token: 0x040001A9 RID: 425
		[Token(Token = "0x40001A9")]
		RemoteCertificateChainErrors = 4
	}
}
