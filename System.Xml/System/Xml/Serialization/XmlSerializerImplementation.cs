using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Defines the reader, writer, and methods for pre-generated, typed serializers.</summary>
	// Token: 0x0200014A RID: 330
	[Token(Token = "0x200014A")]
	public abstract class XmlSerializerImplementation
	{
		/// <summary>Gets the XML writer object for the serializer.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> that is used to write to an XML data stream or document.</returns>
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003AC")]
		public virtual XmlSerializationWriter Writer
		{
			[Token(Token = "0x6000E43")]
			[Address(RVA = "0x3908E0", Offset = "0x38FCE0", VA = "0x103908E0", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
