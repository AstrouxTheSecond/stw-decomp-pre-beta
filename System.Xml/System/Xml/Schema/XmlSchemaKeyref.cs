using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>This class represents the <see langword="keyref" /> element from XMLSchema as specified by the World Wide Web Consortium (W3C).</summary>
	// Token: 0x02000240 RID: 576
	[Token(Token = "0x2000240")]
	public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
	{
		/// <summary>Gets or sets the name of the key that this constraint refers to in another simple or complex type.</summary>
		/// <returns>The QName of the key that this constraint refers to.</returns>
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000645")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x52520", Offset = "0x51920")]
		public XmlQualifiedName Refer
		{
			[Token(Token = "0x600165E")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600165F")]
			[Address(RVA = "0x4B1370", Offset = "0x4B0770", VA = "0x104B1370")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaKeyref" /> class.</summary>
		// Token: 0x06001660 RID: 5728 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001660")]
		[Address(RVA = "0x4B1310", Offset = "0x4B0710", VA = "0x104B1310")]
		public XmlSchemaKeyref()
		{
		}

		// Token: 0x04000C39 RID: 3129
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C39")]
		private XmlQualifiedName refer;
	}
}
