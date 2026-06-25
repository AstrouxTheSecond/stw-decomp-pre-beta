using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	internal class XmlTextWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x1F0FB0", Offset = "0x1F03B0", VA = "0x101F0FB0")]
		internal XmlTextWriterBase64Encoder(XmlTextEncoder xmlTextEncoder)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x677DF0", Offset = "0x6771F0", VA = "0x10677DF0", Slot = "4")]
		internal override void WriteChars(char[] chars, int index, int count)
		{
		}

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000BC")]
		private XmlTextEncoder xmlTextEncoder;
	}
}
