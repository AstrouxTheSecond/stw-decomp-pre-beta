using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	[Flags]
	public enum TlsProtocols
	{
		// Token: 0x040001BD RID: 445
		[Token(Token = "0x40001BD")]
		Zero = 0,
		// Token: 0x040001BE RID: 446
		[Token(Token = "0x40001BE")]
		Tls10Client = 128,
		// Token: 0x040001BF RID: 447
		[Token(Token = "0x40001BF")]
		Tls10Server = 64,
		// Token: 0x040001C0 RID: 448
		[Token(Token = "0x40001C0")]
		Tls10 = 192,
		// Token: 0x040001C1 RID: 449
		[Token(Token = "0x40001C1")]
		Tls11Client = 512,
		// Token: 0x040001C2 RID: 450
		[Token(Token = "0x40001C2")]
		Tls11Server = 256,
		// Token: 0x040001C3 RID: 451
		[Token(Token = "0x40001C3")]
		Tls11 = 768,
		// Token: 0x040001C4 RID: 452
		[Token(Token = "0x40001C4")]
		Tls12Client = 2048,
		// Token: 0x040001C5 RID: 453
		[Token(Token = "0x40001C5")]
		Tls12Server = 1024,
		// Token: 0x040001C6 RID: 454
		[Token(Token = "0x40001C6")]
		Tls12 = 3072,
		// Token: 0x040001C7 RID: 455
		[Token(Token = "0x40001C7")]
		ClientMask = 2688,
		// Token: 0x040001C8 RID: 456
		[Token(Token = "0x40001C8")]
		ServerMask = 1344
	}
}
