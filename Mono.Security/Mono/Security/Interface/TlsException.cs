using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	public sealed class TlsException : Exception
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011A")]
		[Address(RVA = "0xC0A390", Offset = "0xC09790", VA = "0x10C0A390")]
		public TlsException(Alert alert, string message)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011B")]
		[Address(RVA = "0xC0A3F0", Offset = "0xC097F0", VA = "0x10C0A3F0")]
		public TlsException(AlertDescription description, string message)
		{
		}

		// Token: 0x040001BB RID: 443
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40001BB")]
		private Alert alert;
	}
}
