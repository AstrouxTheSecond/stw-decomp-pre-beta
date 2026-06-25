using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x200005D")]
	internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x3806B0", Offset = "0x37FAB0", VA = "0x103806B0")]
		public XmlAsyncCheckReaderWithLineInfo(XmlReader reader)
		{
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x170000B9")]
		public virtual int LineNumber
		{
			[Token(Token = "0x60002C8")]
			[Address(RVA = "0x380720", Offset = "0x37FB20", VA = "0x10380720", Slot = "55")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x170000BA")]
		public virtual int LinePosition
		{
			[Token(Token = "0x60002C9")]
			[Address(RVA = "0x380770", Offset = "0x37FB70", VA = "0x10380770", Slot = "56")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000202")]
		private readonly IXmlLineInfo readerAsIXmlLineInfo;
	}
}
