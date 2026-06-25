using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F5 RID: 501
	[Token(Token = "0x20001F5")]
	internal class SchemaNamespaceManager : XmlNamespaceManager
	{
		// Token: 0x060013A4 RID: 5028 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013A4")]
		[Address(RVA = "0x3A4E20", Offset = "0x3A4220", VA = "0x103A4E20")]
		public SchemaNamespaceManager(XmlSchemaObject node)
		{
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013A5")]
		[Address(RVA = "0x3A4AA0", Offset = "0x3A3EA0", VA = "0x103A4AA0", Slot = "15")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013A6")]
		[Address(RVA = "0x3A4B90", Offset = "0x3A3F90", VA = "0x103A4B90", Slot = "16")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x04000AD7 RID: 2775
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AD7")]
		private XmlSchemaObject node;
	}
}
