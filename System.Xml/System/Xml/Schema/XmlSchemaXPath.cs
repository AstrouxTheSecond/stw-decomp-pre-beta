using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="selector" /> element.</summary>
	// Token: 0x0200023D RID: 573
	[Token(Token = "0x200023D")]
	public class XmlSchemaXPath : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the attribute for the XPath expression.</summary>
		/// <returns>The string attribute value for the XPath expression.</returns>
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000644")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x52430", Offset = "0x51830")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x52430", Offset = "0x51830")]
		public string XPath
		{
			[Token(Token = "0x6001659")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600165A")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaXPath" /> class.</summary>
		// Token: 0x0600165B RID: 5723 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600165B")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public XmlSchemaXPath()
		{
		}

		// Token: 0x04000C38 RID: 3128
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C38")]
		private string xpath;
	}
}
