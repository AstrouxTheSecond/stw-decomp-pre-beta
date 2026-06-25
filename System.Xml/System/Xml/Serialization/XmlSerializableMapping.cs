using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000159 RID: 345
	[Token(Token = "0x2000159")]
	internal class XmlSerializableMapping : XmlTypeMapping
	{
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0x979890", Offset = "0x978C90", VA = "0x10979890")]
		internal XmlSerializableMapping(XmlRootAttribute root, string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace)
		{
		}

		// Token: 0x04000788 RID: 1928
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000788")]
		private XmlSchema _schema;

		// Token: 0x04000789 RID: 1929
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000789")]
		private XmlSchemaComplexType _schemaType;

		// Token: 0x0400078A RID: 1930
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400078A")]
		private XmlQualifiedName _schemaTypeName;
	}
}
