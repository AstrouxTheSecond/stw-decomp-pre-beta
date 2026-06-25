using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	// Token: 0x02000136 RID: 310
	[Token(Token = "0x2000136")]
	internal enum AsnDecodeStatus
	{
		// Token: 0x0400043E RID: 1086
		[Token(Token = "0x400043E")]
		NotDecoded = -1,
		// Token: 0x0400043F RID: 1087
		[Token(Token = "0x400043F")]
		Ok,
		// Token: 0x04000440 RID: 1088
		[Token(Token = "0x4000440")]
		BadAsn,
		// Token: 0x04000441 RID: 1089
		[Token(Token = "0x4000441")]
		BadTag,
		// Token: 0x04000442 RID: 1090
		[Token(Token = "0x4000442")]
		BadLength,
		// Token: 0x04000443 RID: 1091
		[Token(Token = "0x4000443")]
		InformationNotAvailable
	}
}
