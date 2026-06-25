using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Specifies the type of validation to perform.</summary>
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000059")]
	public enum ValidationType
	{
		/// <summary>No validation is performed. This setting creates an XML 1.0 compliant non-validating parser.</summary>
		// Token: 0x040001F6 RID: 502
		[Token(Token = "0x40001F6")]
		None,
		/// <summary>Validates if DTD or schema information is found.</summary>
		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x40001F7")]
		[Obsolete]
		Auto,
		/// <summary>Validates according to the DTD.</summary>
		// Token: 0x040001F8 RID: 504
		[Token(Token = "0x40001F8")]
		DTD,
		/// <summary>Validate according to XML-Data Reduced (XDR) schemas, including inline XDR schemas. XDR schemas are recognized using the <see langword="x-schema" /> namespace prefix or the <see cref="P:System.Xml.XmlValidatingReader.Schemas" /> property.</summary>
		// Token: 0x040001F9 RID: 505
		[Token(Token = "0x40001F9")]
		[Obsolete]
		XDR,
		/// <summary>Validate according to XML Schema definition language (XSD) schemas, including inline XML Schemas. XML Schemas are associated with namespace URIs either by using the <see langword="schemaLocation" /> attribute or the provided <see langword="Schemas" /> property.</summary>
		// Token: 0x040001FA RID: 506
		[Token(Token = "0x40001FA")]
		Schema
	}
}
