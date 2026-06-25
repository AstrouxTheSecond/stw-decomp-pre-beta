using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the severity of the validation event.</summary>
	// Token: 0x02000267 RID: 615
	[Token(Token = "0x2000267")]
	public enum XmlSeverityType
	{
		/// <summary>Indicates a validation error occurred when validating the instance document. This applies to document type definitions (DTDs) and XML Schema definition language (XSD) schemas. The World Wide Web Consortium (W3C) validity constraints are considered errors. If no validation event handler has been created, errors throw an exception.</summary>
		// Token: 0x04000CF2 RID: 3314
		[Token(Token = "0x4000CF2")]
		Error,
		/// <summary>Indicates that a validation event occurred that is not an error. A warning is typically issued when there is no DTD, or XML Schema to validate a particular element or attribute against. Unlike errors, warnings do not throw an exception if there is no validation event handler.</summary>
		// Token: 0x04000CF3 RID: 3315
		[Token(Token = "0x4000CF3")]
		Warning
	}
}
