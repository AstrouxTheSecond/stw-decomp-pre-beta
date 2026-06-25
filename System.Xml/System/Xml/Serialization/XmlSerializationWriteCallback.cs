using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Delegate that is used by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class for serialization of types from SOAP-encoded, non-root XML data. </summary>
	/// <param name="o">The object being serialized.</param>
	// Token: 0x02000142 RID: 322
	// (Invoke) Token: 0x06000DD9 RID: 3545
	[Token(Token = "0x2000142")]
	public delegate void XmlSerializationWriteCallback(object o);
}
