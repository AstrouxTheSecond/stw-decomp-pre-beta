using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	internal class DomNameTable
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x64B300", Offset = "0x64A700", VA = "0x1064B300")]
		public DomNameTable(XmlDocument document)
		{
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E0")]
		[Address(RVA = "0x64B0F0", Offset = "0x64A4F0", VA = "0x1064B0F0")]
		public XmlName GetName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo)
		{
			return null;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E1")]
		[Address(RVA = "0x64ADB0", Offset = "0x64A1B0", VA = "0x1064ADB0")]
		public XmlName AddName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo)
		{
			return null;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E2")]
		[Address(RVA = "0x64B200", Offset = "0x64A600", VA = "0x1064B200")]
		private void Grow()
		{
		}

		// Token: 0x040004CF RID: 1231
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004CF")]
		private XmlName[] entries;

		// Token: 0x040004D0 RID: 1232
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004D0")]
		private int count;

		// Token: 0x040004D1 RID: 1233
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004D1")]
		private int mask;

		// Token: 0x040004D2 RID: 1234
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004D2")]
		private XmlDocument ownerDocument;

		// Token: 0x040004D3 RID: 1235
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004D3")]
		private XmlNameTable nameTable;
	}
}
