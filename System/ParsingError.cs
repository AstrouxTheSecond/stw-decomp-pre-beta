using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200007F RID: 127
	[Token(Token = "0x200007F")]
	internal enum ParsingError
	{
		// Token: 0x040001CC RID: 460
		[Token(Token = "0x40001CC")]
		None,
		// Token: 0x040001CD RID: 461
		[Token(Token = "0x40001CD")]
		BadFormat,
		// Token: 0x040001CE RID: 462
		[Token(Token = "0x40001CE")]
		BadScheme,
		// Token: 0x040001CF RID: 463
		[Token(Token = "0x40001CF")]
		BadAuthority,
		// Token: 0x040001D0 RID: 464
		[Token(Token = "0x40001D0")]
		EmptyUriString,
		// Token: 0x040001D1 RID: 465
		[Token(Token = "0x40001D1")]
		LastRelativeUriOkErrIndex = 4,
		// Token: 0x040001D2 RID: 466
		[Token(Token = "0x40001D2")]
		SchemeLimit,
		// Token: 0x040001D3 RID: 467
		[Token(Token = "0x40001D3")]
		SizeLimit,
		// Token: 0x040001D4 RID: 468
		[Token(Token = "0x40001D4")]
		MustRootedPath,
		// Token: 0x040001D5 RID: 469
		[Token(Token = "0x40001D5")]
		BadHostName,
		// Token: 0x040001D6 RID: 470
		[Token(Token = "0x40001D6")]
		NonEmptyHost,
		// Token: 0x040001D7 RID: 471
		[Token(Token = "0x40001D7")]
		BadPort,
		// Token: 0x040001D8 RID: 472
		[Token(Token = "0x40001D8")]
		BadAuthorityTerminator,
		// Token: 0x040001D9 RID: 473
		[Token(Token = "0x40001D9")]
		CannotCreateRelative
	}
}
