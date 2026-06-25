using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	[Flags]
	internal enum UriSyntaxFlags
	{
		// Token: 0x04000217 RID: 535
		[Token(Token = "0x4000217")]
		None = 0,
		// Token: 0x04000218 RID: 536
		[Token(Token = "0x4000218")]
		MustHaveAuthority = 1,
		// Token: 0x04000219 RID: 537
		[Token(Token = "0x4000219")]
		OptionalAuthority = 2,
		// Token: 0x0400021A RID: 538
		[Token(Token = "0x400021A")]
		MayHaveUserInfo = 4,
		// Token: 0x0400021B RID: 539
		[Token(Token = "0x400021B")]
		MayHavePort = 8,
		// Token: 0x0400021C RID: 540
		[Token(Token = "0x400021C")]
		MayHavePath = 16,
		// Token: 0x0400021D RID: 541
		[Token(Token = "0x400021D")]
		MayHaveQuery = 32,
		// Token: 0x0400021E RID: 542
		[Token(Token = "0x400021E")]
		MayHaveFragment = 64,
		// Token: 0x0400021F RID: 543
		[Token(Token = "0x400021F")]
		AllowEmptyHost = 128,
		// Token: 0x04000220 RID: 544
		[Token(Token = "0x4000220")]
		AllowUncHost = 256,
		// Token: 0x04000221 RID: 545
		[Token(Token = "0x4000221")]
		AllowDnsHost = 512,
		// Token: 0x04000222 RID: 546
		[Token(Token = "0x4000222")]
		AllowIPv4Host = 1024,
		// Token: 0x04000223 RID: 547
		[Token(Token = "0x4000223")]
		AllowIPv6Host = 2048,
		// Token: 0x04000224 RID: 548
		[Token(Token = "0x4000224")]
		AllowAnInternetHost = 3584,
		// Token: 0x04000225 RID: 549
		[Token(Token = "0x4000225")]
		AllowAnyOtherHost = 4096,
		// Token: 0x04000226 RID: 550
		[Token(Token = "0x4000226")]
		FileLikeUri = 8192,
		// Token: 0x04000227 RID: 551
		[Token(Token = "0x4000227")]
		MailToLikeUri = 16384,
		// Token: 0x04000228 RID: 552
		[Token(Token = "0x4000228")]
		V1_UnknownUri = 65536,
		// Token: 0x04000229 RID: 553
		[Token(Token = "0x4000229")]
		SimpleUserSyntax = 131072,
		// Token: 0x0400022A RID: 554
		[Token(Token = "0x400022A")]
		BuiltInSyntax = 262144,
		// Token: 0x0400022B RID: 555
		[Token(Token = "0x400022B")]
		ParserSchemeOnly = 524288,
		// Token: 0x0400022C RID: 556
		[Token(Token = "0x400022C")]
		AllowDOSPath = 1048576,
		// Token: 0x0400022D RID: 557
		[Token(Token = "0x400022D")]
		PathIsRooted = 2097152,
		// Token: 0x0400022E RID: 558
		[Token(Token = "0x400022E")]
		ConvertPathSlashes = 4194304,
		// Token: 0x0400022F RID: 559
		[Token(Token = "0x400022F")]
		CompressPath = 8388608,
		// Token: 0x04000230 RID: 560
		[Token(Token = "0x4000230")]
		CanonicalizeAsFilePath = 16777216,
		// Token: 0x04000231 RID: 561
		[Token(Token = "0x4000231")]
		UnEscapeDotsAndSlashes = 33554432,
		// Token: 0x04000232 RID: 562
		[Token(Token = "0x4000232")]
		AllowIdn = 67108864,
		// Token: 0x04000233 RID: 563
		[Token(Token = "0x4000233")]
		AllowIriParsing = 268435456
	}
}
