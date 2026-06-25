using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E5 RID: 229
	[Token(Token = "0x20000E5")]
	internal class XmlCachedStream : MemoryStream
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BA2")]
		[Address(RVA = "0x384DD0", Offset = "0x3841D0", VA = "0x10384DD0")]
		internal XmlCachedStream(Uri uri, Stream stream)
		{
		}

		// Token: 0x04000620 RID: 1568
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000620")]
		private Uri uri;
	}
}
