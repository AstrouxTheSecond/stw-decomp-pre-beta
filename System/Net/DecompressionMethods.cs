using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Represents the file compression and decompression encoding format to be used to compress the data received in response to an <see cref="T:System.Net.HttpWebRequest" />.</summary>
	// Token: 0x020001B9 RID: 441
	[Token(Token = "0x20001B9")]
	[Flags]
	public enum DecompressionMethods
	{
		/// <summary>Do not use compression.</summary>
		// Token: 0x04000694 RID: 1684
		[Token(Token = "0x4000694")]
		None = 0,
		/// <summary>Use the gZip compression-decompression algorithm.</summary>
		// Token: 0x04000695 RID: 1685
		[Token(Token = "0x4000695")]
		GZip = 1,
		/// <summary>Use the deflate compression-decompression algorithm.</summary>
		// Token: 0x04000696 RID: 1686
		[Token(Token = "0x4000696")]
		Deflate = 2
	}
}
