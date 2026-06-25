using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="import" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is used to import schema components from other schemas.</summary>
	// Token: 0x02000241 RID: 577
	[Token(Token = "0x2000241")]
	public class XmlSchemaImport : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaImport" /> class.</summary>
		// Token: 0x06001661 RID: 5729 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001661")]
		[Address(RVA = "0x4A8750", Offset = "0x4A7B50", VA = "0x104A8750")]
		public XmlSchemaImport()
		{
		}

		/// <summary>Gets or sets the target namespace for the imported schema as a Uniform Resource Identifier (URI) reference.</summary>
		/// <returns>The target namespace for the imported schema as a URI reference.Optional.</returns>
		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000646")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x52630", Offset = "0x51A30")]
		public string Namespace
		{
			[Token(Token = "0x6001662")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001663")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001664")]
		[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990", Slot = "10")]
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x04000C3A RID: 3130
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C3A")]
		private string ns;

		// Token: 0x04000C3B RID: 3131
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C3B")]
		private XmlSchemaAnnotation annotation;
	}
}
