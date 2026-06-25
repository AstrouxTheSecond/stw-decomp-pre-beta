using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="include" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to include declarations and definitions from an external schema. The included declarations and definitions are then available for processing in the containing schema.</summary>
	// Token: 0x02000242 RID: 578
	[Token(Token = "0x2000242")]
	public class XmlSchemaInclude : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInclude" /> class.</summary>
		// Token: 0x06001665 RID: 5733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001665")]
		[Address(RVA = "0x4A8770", Offset = "0x4A7B70", VA = "0x104A8770")]
		public XmlSchemaInclude()
		{
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001666")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50", Slot = "10")]
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x04000C3C RID: 3132
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C3C")]
		private XmlSchemaAnnotation annotation;
	}
}
