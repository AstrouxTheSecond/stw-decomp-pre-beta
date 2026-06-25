using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>A <see langword="delegate" /> used by the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> class to pass attribute, text, and white space values as a Common Language Runtime (CLR) type compatible with the XML Schema Definition Language (XSD) type of the attribute, text, or white space.</summary>
	/// <returns>An object containing the attribute, text, or white space value. The object is a CLR type that that corresponds to the XSD type of the attribute, text, or white space value.</returns>
	// Token: 0x02000261 RID: 609
	// (Invoke) Token: 0x06001773 RID: 6003
	[Token(Token = "0x2000261")]
	public delegate object XmlValueGetter();
}
