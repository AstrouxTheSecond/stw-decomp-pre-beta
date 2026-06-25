using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Provides a simple structure for storing X509 chain status and error information.</summary>
	// Token: 0x02000150 RID: 336
	[Token(Token = "0x2000150")]
	public struct X509ChainStatus
	{
		// Token: 0x040004B6 RID: 1206
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B6")]
		private X509ChainStatusFlags status;

		// Token: 0x040004B7 RID: 1207
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004B7")]
		private string info;
	}
}
