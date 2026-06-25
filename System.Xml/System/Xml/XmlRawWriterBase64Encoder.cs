using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	internal class XmlRawWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x1F0FB0", Offset = "0x1F03B0", VA = "0x101F0FB0")]
		internal XmlRawWriterBase64Encoder(XmlRawWriter rawWriter)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1F0F70", Offset = "0x1F0370", VA = "0x101F0F70", Slot = "4")]
		internal override void WriteChars(char[] chars, int index, int count)
		{
		}

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000BB")]
		private XmlRawWriter rawWriter;
	}
}
