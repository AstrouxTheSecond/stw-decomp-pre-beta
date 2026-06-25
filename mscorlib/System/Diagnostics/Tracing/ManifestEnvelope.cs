using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000644 RID: 1604
	[Token(Token = "0x2000644")]
	internal struct ManifestEnvelope
	{
		// Token: 0x040019BF RID: 6591
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40019BF")]
		public ManifestEnvelope.ManifestFormats Format;

		// Token: 0x040019C0 RID: 6592
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x40019C0")]
		public byte MajorVersion;

		// Token: 0x040019C1 RID: 6593
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40019C1")]
		public byte MinorVersion;

		// Token: 0x040019C2 RID: 6594
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x40019C2")]
		public byte Magic;

		// Token: 0x040019C3 RID: 6595
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40019C3")]
		public ushort TotalChunks;

		// Token: 0x040019C4 RID: 6596
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x40019C4")]
		public ushort ChunkNumber;

		// Token: 0x02000645 RID: 1605
		[Token(Token = "0x2000645")]
		public enum ManifestFormats : byte
		{
			// Token: 0x040019C6 RID: 6598
			[Token(Token = "0x40019C6")]
			SimpleXmlFormat = 1
		}
	}
}
