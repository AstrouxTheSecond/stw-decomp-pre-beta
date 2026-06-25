using System;
using Cpp2IlInjected;

namespace System.IO.Compression
{
	/// <summary>Specifies whether to compress or decompress the underlying stream.</summary>
	// Token: 0x02000159 RID: 345
	[Token(Token = "0x2000159")]
	public enum CompressionMode
	{
		/// <summary>Decompresses the underlying stream.</summary>
		// Token: 0x040004C7 RID: 1223
		[Token(Token = "0x40004C7")]
		Decompress,
		/// <summary>Compresses the underlying stream.</summary>
		// Token: 0x040004C8 RID: 1224
		[Token(Token = "0x40004C8")]
		Compress
	}
}
