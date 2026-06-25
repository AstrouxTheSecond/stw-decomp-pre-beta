using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Creates typed versions of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> for more efficient serialization.</summary>
	// Token: 0x02000149 RID: 329
	[Token(Token = "0x2000149")]
	public class XmlSerializerFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class. </summary>
		// Token: 0x06000E3E RID: 3646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E3E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSerializerFactory()
		{
		}

		/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializerFactory" /> class that is used to serialize the specified type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
		/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that is specifically created to serialize the specified type.</returns>
		// Token: 0x06000E3F RID: 3647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3F")]
		[Address(RVA = "0x390480", Offset = "0x38F880", VA = "0x10390480")]
		public XmlSerializer CreateSerializer(Type type)
		{
			return null;
		}

		/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML documents, and vice versa. Specifies the object that represents the XML root element.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
		/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that represents the XML root element.</param>
		/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
		// Token: 0x06000E40 RID: 3648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E40")]
		[Address(RVA = "0x3904A0", Offset = "0x38F8A0", VA = "0x103904A0")]
		public XmlSerializer CreateSerializer(Type type, XmlRootAttribute root)
		{
			return null;
		}

		/// <summary>Returns a derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class that can serialize objects of the specified type into XML document instances, and vice versa. Each object to be serialized can itself contain instances of classes, which this overload can override with other classes. This overload also specifies the default namespace for all the XML elements, and the class to use as the XML root element.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to serialize.</param>
		/// <param name="overrides">An <see cref="T:System.Xml.Serialization.XmlAttributeOverrides" /> that contains fields that override the default serialization behavior.</param>
		/// <param name="extraTypes">A <see cref="T:System.Type" /> array of additional object types to serialize.</param>
		/// <param name="root">An <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> that represents the XML root element.</param>
		/// <param name="defaultNamespace">The default namespace of all XML elements in the XML document. </param>
		/// <returns>A derivation of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
		// Token: 0x06000E41 RID: 3649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E41")]
		[Address(RVA = "0x3904C0", Offset = "0x38F8C0", VA = "0x103904C0")]
		public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace)
		{
			return null;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000E42")]
		[Address(RVA = "0x390890", Offset = "0x38FC90", VA = "0x10390890")]
		static XmlSerializerFactory()
		{
		}

		// Token: 0x0400075A RID: 1882
		[Token(Token = "0x400075A")]
		private static Hashtable serializersBySource;
	}
}
