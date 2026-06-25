using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Represents an abstract class used for controlling serialization by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class.</summary>
	// Token: 0x02000143 RID: 323
	[Token(Token = "0x2000143")]
	public abstract class XmlSerializationWriter : XmlSerializationGeneratedCode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> class.</summary>
		// Token: 0x06000DDC RID: 3548 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0x989A40", Offset = "0x988E40", VA = "0x10989A40")]
		protected XmlSerializationWriter()
		{
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x987750", Offset = "0x986B50", VA = "0x10987750")]
		internal void Initialize(XmlWriter writer, XmlSerializerNamespaces nss)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlWriter" /> that is being used by the <see cref="T:System.Xml.Serialization.XmlSerializationWriter" />.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlWriter" /> used by the class instance.</returns>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003AA")]
		protected XmlWriter Writer
		{
			[Token(Token = "0x6000DDE")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Stores an implementation of the <see cref="T:System.Xml.Serialization.XmlSerializationWriteCallback" /> delegate and the type it applies to, for a later invocation.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of objects that are serialized.</param>
		/// <param name="typeName">The name of the type of objects that are serialized.</param>
		/// <param name="typeNs">The namespace of the type of objects that are serialized.</param>
		/// <param name="callback">An instance of the <see cref="T:System.Xml.Serialization.XmlSerializationWriteCallback" /> delegate.</param>
		// Token: 0x06000DDF RID: 3551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0x987140", Offset = "0x986540", VA = "0x10987140")]
		protected void AddWriteCallback(Type type, string typeName, string typeNs, XmlSerializationWriteCallback callback)
		{
		}

		/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that an XML element that should adhere to the XML Schema <see langword="any" /> element declaration cannot be processed.</summary>
		/// <param name="name">The XML element that cannot be processed.</param>
		/// <param name="ns">The namespace of the XML element.</param>
		/// <returns>The newly created exception.</returns>
		// Token: 0x06000DE0 RID: 3552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0x987290", Offset = "0x986690", VA = "0x10987290")]
		protected Exception CreateUnknownAnyElementException(string name, string ns)
		{
			return null;
		}

		/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that a type being serialized is not being used in a valid manner or is unexpectedly encountered.</summary>
		/// <param name="o">The object whose type cannot be serialized.</param>
		/// <returns>The newly created exception.</returns>
		// Token: 0x06000DE1 RID: 3553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0x987350", Offset = "0x986750", VA = "0x10987350")]
		protected Exception CreateUnknownTypeException(object o)
		{
			return null;
		}

		/// <summary>Creates an <see cref="T:System.InvalidOperationException" /> that indicates that a type being serialized is not being used in a valid manner or is unexpectedly encountered.</summary>
		/// <param name="type">The type that cannot be serialized.</param>
		/// <returns>The newly created exception.</returns>
		// Token: 0x06000DE2 RID: 3554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0x9872F0", Offset = "0x9866F0", VA = "0x109872F0")]
		protected Exception CreateUnknownTypeException(Type type)
		{
			return null;
		}

		/// <summary>Returns an XML qualified name, with invalid characters replaced by escape sequences.</summary>
		/// <param name="xmlQualifiedName">An <see cref="T:System.Xml.XmlQualifiedName" /> that represents the XML to be written.</param>
		/// <returns>An XML qualified name, with invalid characters replaced by escape sequences.</returns>
		// Token: 0x06000DE3 RID: 3555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE3")]
		[Address(RVA = "0x9873C0", Offset = "0x9867C0", VA = "0x109873C0")]
		protected string FromXmlQualifiedName(XmlQualifiedName xmlQualifiedName)
		{
			return null;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE4")]
		[Address(RVA = "0x987470", Offset = "0x986870", VA = "0x10987470")]
		private string GetId(object o, bool addToReferencesList)
		{
			return null;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00006EA0 File Offset: 0x000050A0
		[Token(Token = "0x6000DE5")]
		[Address(RVA = "0x9871F0", Offset = "0x9865F0", VA = "0x109871F0")]
		private bool AlreadyQueued(object ob)
		{
			return default(bool);
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0x987540", Offset = "0x986940", VA = "0x10987540")]
		private string GetNamespacePrefix(string ns)
		{
			return null;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0x987610", Offset = "0x986A10", VA = "0x10987610")]
		private string GetQualifiedName(string name, string ns)
		{
			return null;
		}

		/// <summary>Initializes an instances of the <see cref="T:System.Xml.Serialization.XmlSerializationWriteCallback" /> delegate to serialize SOAP-encoded XML data.</summary>
		// Token: 0x06000DE8 RID: 3560
		[Token(Token = "0x6000DE8")]
		[Address(Slot = "4")]
		protected abstract void InitCallbacks();

		/// <summary>Initializes object references only while serializing a SOAP-encoded SOAP message.</summary>
		// Token: 0x06000DE9 RID: 3561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0x987910", Offset = "0x986D10", VA = "0x10987910")]
		protected void TopLevelElement()
		{
		}

		/// <summary>Writes an XML attribute.</summary>
		/// <param name="localName">The local name of the XML attribute.</param>
		/// <param name="ns">The namespace of the XML attribute.</param>
		/// <param name="value">The value of the XML attribute as a string.</param>
		// Token: 0x06000DEA RID: 3562 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0x987B40", Offset = "0x986F40", VA = "0x10987B40")]
		protected void WriteAttribute(string localName, string ns, string value)
		{
		}

		/// <summary>Writes an XML attribute where the namespace prefix is provided manually.</summary>
		/// <param name="prefix">The namespace prefix to write.</param>
		/// <param name="localName">The local name of the XML attribute.</param>
		/// <param name="ns">The namespace represented by the prefix.</param>
		/// <param name="value">The value of the XML attribute as a string.</param>
		// Token: 0x06000DEB RID: 3563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEB")]
		[Address(RVA = "0x987B10", Offset = "0x986F10", VA = "0x10987B10")]
		protected void WriteAttribute(string prefix, string localName, string ns, string value)
		{
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEC")]
		[Address(RVA = "0x9898E0", Offset = "0x988CE0", VA = "0x109898E0")]
		private void WriteXmlNode(XmlNode node)
		{
		}

		/// <summary>Writes an XML node object within the body of a named XML element.</summary>
		/// <param name="node">The XML node to write, possibly a child XML element.</param>
		/// <param name="name">The local name of the parent XML element to write.</param>
		/// <param name="ns">The namespace of the parent XML element to write.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the object to serialize is <see langword="null" />; otherwise, <see langword="false" />.</param>
		/// <param name="any">
		///       <see langword="true" /> to indicate that the node, if an XML element, adheres to an XML Schema <see langword="any" /> element declaration; otherwise, <see langword="false" />.</param>
		// Token: 0x06000DED RID: 3565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DED")]
		[Address(RVA = "0x987B70", Offset = "0x986F70", VA = "0x10987B70")]
		protected void WriteElementEncoded(XmlNode node, string name, string ns, bool isNullable, bool any)
		{
		}

		/// <summary>Instructs an <see cref="T:System.Xml.XmlWriter" /> object to write an <see cref="T:System.Xml.XmlNode" /> object within the body of a named XML element.</summary>
		/// <param name="node">The XML node to write, possibly a child XML element.</param>
		/// <param name="name">The local name of the parent XML element to write.</param>
		/// <param name="ns">The namespace of the parent XML element to write.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the object to serialize is <see langword="null" />; otherwise, <see langword="false" />.</param>
		/// <param name="any">
		///       <see langword="true" /> to indicate that the node, if an XML element, adheres to an XML Schema <see langword="any" /> element declaration; otherwise, <see langword="false" />.</param>
		// Token: 0x06000DEE RID: 3566 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEE")]
		[Address(RVA = "0x987C50", Offset = "0x987050", VA = "0x10987C50")]
		protected void WriteElementLiteral(XmlNode node, string name, string ns, bool isNullable, bool any)
		{
		}

		/// <summary>Writes an XML element with a specified qualified name in its body.</summary>
		/// <param name="localName">The local name of the XML element.</param>
		/// <param name="ns">The namespace of the XML element.</param>
		/// <param name="value">The name to write, using its prefix if namespace-qualified, in the element text.</param>
		// Token: 0x06000DEF RID: 3567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEF")]
		[Address(RVA = "0x987D30", Offset = "0x987130", VA = "0x10987D30")]
		protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value)
		{
		}

		/// <summary>Writes an XML element with a specified qualified name in its body.</summary>
		/// <param name="localName">The local name of the XML element.</param>
		/// <param name="ns">The namespace of the XML element.</param>
		/// <param name="value">The name to write, using its prefix if namespace-qualified, in the element text.</param>
		/// <param name="xsiType">The name of the XML Schema data type to be written to the <see langword="xsi:type" /> attribute.</param>
		// Token: 0x06000DF0 RID: 3568 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF0")]
		[Address(RVA = "0x987D50", Offset = "0x987150", VA = "0x10987D50")]
		protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value, XmlQualifiedName xsiType)
		{
		}

		/// <summary>Writes an XML element with a specified value in its body.</summary>
		/// <param name="localName">The local name of the XML element.</param>
		/// <param name="ns">The namespace of the XML element.</param>
		/// <param name="value">The text value of the XML element.</param>
		// Token: 0x06000DF1 RID: 3569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF1")]
		[Address(RVA = "0x987E50", Offset = "0x987250", VA = "0x10987E50")]
		protected void WriteElementString(string localName, string ns, string value)
		{
		}

		/// <summary>Writes an XML element with a specified value in its body.</summary>
		/// <param name="localName">The local name of the XML element.</param>
		/// <param name="ns">The namespace of the XML element.</param>
		/// <param name="value">The text value of the XML element.</param>
		/// <param name="xsiType">The name of the XML Schema data type to be written to the <see langword="xsi:type" /> attribute.</param>
		// Token: 0x06000DF2 RID: 3570 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF2")]
		[Address(RVA = "0x987E70", Offset = "0x987270", VA = "0x10987E70")]
		protected void WriteElementString(string localName, string ns, string value, XmlQualifiedName xsiType)
		{
		}

		/// <summary>Writes a <see langword="&lt;closing&gt;" /> element tag.</summary>
		// Token: 0x06000DF3 RID: 3571 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF3")]
		[Address(RVA = "0x987FE0", Offset = "0x9873E0", VA = "0x10987FE0")]
		protected void WriteEndElement()
		{
		}

		/// <summary>Writes a <see langword="&lt;closing&gt;" /> element tag.</summary>
		/// <param name="o">The object being serialized.</param>
		// Token: 0x06000DF4 RID: 3572 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF4")]
		[Address(RVA = "0x987F90", Offset = "0x987390", VA = "0x10987F90")]
		protected void WriteEndElement(object o)
		{
		}

		/// <summary>Writes the namespace declaration attributes.</summary>
		/// <param name="xmlns">The XML namespaces to declare.</param>
		// Token: 0x06000DF5 RID: 3573 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF5")]
		[Address(RVA = "0x988010", Offset = "0x987410", VA = "0x10988010")]
		protected void WriteNamespaceDeclarations(XmlSerializerNamespaces xmlns)
		{
		}

		/// <summary>Writes an XML element whose body contains a valid XML qualified name. <see cref="T:System.Xml.XmlWriter" /> inserts an <see langword="xsi:nil='true'" /> attribute if the string's value is <see langword="null" />.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="value">The XML qualified name to write in the body of the XML element.</param>
		/// <param name="xsiType">The name of the XML Schema data type to be written to the <see langword="xsi:type" /> attribute.</param>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0x9883F0", Offset = "0x9877F0", VA = "0x109883F0")]
		protected void WriteNullableQualifiedNameEncoded(string name, string ns, XmlQualifiedName value, XmlQualifiedName xsiType)
		{
		}

		/// <summary>Writes an XML element whose body contains a valid XML qualified name. <see cref="T:System.Xml.XmlWriter" /> inserts an <see langword="xsi:nil='true'" /> attribute if the string's value is <see langword="null" />.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="value">The XML qualified name to write in the body of the XML element.</param>
		// Token: 0x06000DF7 RID: 3575 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF7")]
		[Address(RVA = "0x988470", Offset = "0x987870", VA = "0x10988470")]
		protected void WriteNullableQualifiedNameLiteral(string name, string ns, XmlQualifiedName value)
		{
		}

		/// <summary>Writes an XML element that contains a string as the body. <see cref="T:System.Xml.XmlWriter" /> inserts an <see langword="xsi:nil='true'" /> attribute if the string's value is <see langword="null" />.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="value">The string to write in the body of the XML element.</param>
		/// <param name="xsiType">The name of the XML Schema data type to be written to the <see langword="xsi:type" /> attribute.</param>
		// Token: 0x06000DF8 RID: 3576 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF8")]
		[Address(RVA = "0x9884F0", Offset = "0x9878F0", VA = "0x109884F0")]
		protected void WriteNullableStringEncoded(string name, string ns, string value, XmlQualifiedName xsiType)
		{
		}

		/// <summary>Writes an XML element that contains a string as the body. <see cref="T:System.Xml.XmlWriter" /> inserts an <see langword="xsi:nil='true'" /> attribute if the string's value is <see langword="null" />.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="value">The string to write in the body of the XML element.</param>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0x988520", Offset = "0x987920", VA = "0x10988520")]
		protected void WriteNullableStringLiteral(string name, string ns, string value)
		{
		}

		/// <summary>Writes an XML element with an <see langword="xsi:nil='true'" /> attribute.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		// Token: 0x06000DFA RID: 3578 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFA")]
		[Address(RVA = "0x9882D0", Offset = "0x9876D0", VA = "0x109882D0")]
		protected void WriteNullTagEncoded(string name, string ns)
		{
		}

		/// <summary>Writes an XML element with an <see langword="xsi:nil='true'" /> attribute.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		// Token: 0x06000DFB RID: 3579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0x988360", Offset = "0x987760", VA = "0x10988360")]
		protected void WriteNullTagLiteral(string name, string ns)
		{
		}

		/// <summary>Writes a SOAP message XML element that can contain a reference to a <see langword="multiRef" /> XML element for a given object.</summary>
		/// <param name="n">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="o">The object being serialized either in the current XML element or a <see langword="multiRef" /> element that referenced by the current element.</param>
		/// <param name="ambientType">The type stored in the object's type mapping (as opposed to the object's type found directly through the <see langword="typeof" /> operation).</param>
		/// <param name="suppressReference">
		///       <see langword="true" /> to serialize the object directly into the XML element rather than make the element reference another element that contains the data; otherwise, <see langword="false" />.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the object to serialize is <see langword="null" />; otherwise, <see langword="false" />.</param>
		// Token: 0x06000DFC RID: 3580 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0x988560", Offset = "0x987960", VA = "0x10988560")]
		protected void WritePotentiallyReferencingElement(string n, string ns, object o, Type ambientType, bool suppressReference, bool isNullable)
		{
		}

		/// <summary>Serializes objects into SOAP-encoded <see langword="multiRef" /> XML elements in a SOAP message.</summary>
		// Token: 0x06000DFD RID: 3581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFD")]
		[Address(RVA = "0x988980", Offset = "0x987D80", VA = "0x10988980")]
		protected void WriteReferencedElements()
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00006EB8 File Offset: 0x000050B8
		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0x987840", Offset = "0x986C40", VA = "0x10987840")]
		private bool IsPrimitiveArray(TypeData td)
		{
			return default(bool);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFF")]
		[Address(RVA = "0x987920", Offset = "0x986D20", VA = "0x10987920")]
		private void WriteArray(object o, TypeData td)
		{
		}

		/// <summary>Writes a SOAP message XML element that contains a reference to a <see langword="multiRef" /> element for a given object.</summary>
		/// <param name="n">The local name of the referencing element being written.</param>
		/// <param name="ns">The namespace of the referencing element being written.</param>
		/// <param name="o">The object being serialized.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the object to serialize is <see langword="null" />; otherwise, <see langword="false" />.</param>
		// Token: 0x06000E00 RID: 3584 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E00")]
		[Address(RVA = "0x988B80", Offset = "0x987F80", VA = "0x10988B80")]
		protected void WriteReferencingElement(string n, string ns, object o, bool isNullable)
		{
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x987230", Offset = "0x986630", VA = "0x10987230")]
		private void CheckReferenceQueue()
		{
		}

		/// <summary>Writes an object that uses custom XML formatting as an XML element.</summary>
		/// <param name="serializable">An object that implements the <see cref="T:System.Xml.Serialization.IXmlSerializable" /> interface that uses custom XML formatting.</param>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the <see cref="T:System.Xml.Serialization.IXmlSerializable" /> class object is <see langword="null" />; otherwise, <see langword="false" />.</param>
		// Token: 0x06000E02 RID: 3586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0x988CA0", Offset = "0x9880A0", VA = "0x10988CA0")]
		protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable)
		{
		}

		/// <summary>Instructs <see cref="T:System.Xml.XmlNode" /> to write an object that uses custom XML formatting as an XML element.</summary>
		/// <param name="serializable">An object that implements the <see cref="T:System.Xml.Serialization.IXmlSerializable" /> interface that uses custom XML formatting.</param>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="isNullable">
		///       <see langword="true" /> to write an <see langword="xsi:nil='true'" /> attribute if the <see cref="T:System.Xml.Serialization.IXmlSerializable" /> object is <see langword="null" />; otherwise, <see langword="false" />.</param>
		/// <param name="wrapped">
		///       <see langword="true" /> to ignore writing the opening element tag; otherwise, <see langword="false" /> to write the opening element tag.</param>
		// Token: 0x06000E03 RID: 3587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E03")]
		[Address(RVA = "0x988CC0", Offset = "0x9880C0", VA = "0x10988CC0")]
		protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable, bool wrapped)
		{
		}

		/// <summary>Writes the XML declaration if the writer is positioned at the start of an XML document.</summary>
		// Token: 0x06000E04 RID: 3588 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x988DE0", Offset = "0x9881E0", VA = "0x10988DE0")]
		protected void WriteStartDocument()
		{
		}

		/// <summary>Writes an opening element tag, including any attributes.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		// Token: 0x06000E05 RID: 3589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x9893C0", Offset = "0x9887C0", VA = "0x109893C0")]
		protected void WriteStartElement(string name, string ns)
		{
		}

		/// <summary>Writes an opening element tag, including any attributes.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="writePrefixed">
		///       <see langword="true" /> to write the element name with a prefix if none is available for the specified namespace; otherwise, <see langword="false" />.</param>
		// Token: 0x06000E06 RID: 3590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x989360", Offset = "0x988760", VA = "0x10989360")]
		protected void WriteStartElement(string name, string ns, bool writePrefixed)
		{
		}

		/// <summary>Writes an opening element tag, including any attributes.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="o">The object being serialized as an XML element.</param>
		// Token: 0x06000E07 RID: 3591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x989390", Offset = "0x988790", VA = "0x10989390")]
		protected void WriteStartElement(string name, string ns, object o)
		{
		}

		/// <summary>Writes an opening element tag, including any attributes.</summary>
		/// <param name="name">The local name of the XML element to write.</param>
		/// <param name="ns">The namespace of the XML element to write.</param>
		/// <param name="o">The object being serialized as an XML element.</param>
		/// <param name="writePrefixed">
		///       <see langword="true" /> to write the element name with a prefix if none is available for the specified namespace; otherwise, <see langword="false" />.</param>
		// Token: 0x06000E08 RID: 3592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x988E30", Offset = "0x988230", VA = "0x10988E30")]
		protected void WriteStartElement(string name, string ns, object o, bool writePrefixed)
		{
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x988E60", Offset = "0x988260", VA = "0x10988E60")]
		private void WriteStartElement(string name, string ns, object o, bool writePrefixed, ICollection namespaces)
		{
		}

		/// <summary>Writes an XML element whose text body is a value of a simple XML Schema data type.</summary>
		/// <param name="name">The local name of the element to write.</param>
		/// <param name="ns">The namespace of the element to write.</param>
		/// <param name="o">The object to be serialized in the element body.</param>
		/// <param name="xsiType">
		///       <see langword="true" /> if the XML element explicitly specifies the text value's type using the <see langword="xsi:type" /> attribute; otherwise, <see langword="false" />.</param>
		// Token: 0x06000E0A RID: 3594 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E0A")]
		[Address(RVA = "0x9893E0", Offset = "0x9887E0", VA = "0x109893E0")]
		protected void WriteTypedPrimitive(string name, string ns, object o, bool xsiType)
		{
		}

		/// <summary>Writes a specified string value.</summary>
		/// <param name="value">The value of the string to write.</param>
		// Token: 0x06000E0B RID: 3595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E0B")]
		[Address(RVA = "0x989670", Offset = "0x988A70", VA = "0x10989670")]
		protected void WriteValue(string value)
		{
		}

		/// <summary>Writes the specified <see cref="T:System.Xml.XmlNode" /> object as an XML attribute.</summary>
		/// <param name="node">The XML node to write.</param>
		/// <param name="container">An <see cref="T:System.Xml.Schema.XmlSchemaObject" /> object (or <see langword="null" />) used to generate a qualified name value for an <see langword="arrayType" /> attribute from the Web Services Description Language (WSDL) namespace ("http://schemas.xmlsoap.org/wsdl/").</param>
		// Token: 0x06000E0C RID: 3596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E0C")]
		[Address(RVA = "0x9896A0", Offset = "0x988AA0", VA = "0x109896A0")]
		protected void WriteXmlAttribute(XmlNode node, object container)
		{
		}

		/// <summary>Writes an <see langword="xsi:type" /> attribute for an XML element that is being serialized into a document.</summary>
		/// <param name="name">The local name of an XML Schema data type.</param>
		/// <param name="ns">The namespace of an XML Schema data type.</param>
		// Token: 0x06000E0D RID: 3597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E0D")]
		[Address(RVA = "0x989990", Offset = "0x988D90", VA = "0x10989990")]
		protected void WriteXsiType(string name, string ns)
		{
		}

		// Token: 0x04000739 RID: 1849
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000739")]
		private ObjectIDGenerator idGenerator;

		// Token: 0x0400073A RID: 1850
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400073A")]
		private int qnameCount;

		// Token: 0x0400073B RID: 1851
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400073B")]
		private bool topLevelElement;

		// Token: 0x0400073C RID: 1852
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400073C")]
		private ArrayList namespaces;

		// Token: 0x0400073D RID: 1853
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400073D")]
		private XmlWriter writer;

		// Token: 0x0400073E RID: 1854
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400073E")]
		private Queue referencedElements;

		// Token: 0x0400073F RID: 1855
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400073F")]
		private Hashtable callbacks;

		// Token: 0x04000740 RID: 1856
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000740")]
		private Hashtable serializedObjects;

		// Token: 0x02000144 RID: 324
		[Token(Token = "0x2000144")]
		private class WriteCallbackInfo
		{
			// Token: 0x06000E0E RID: 3598 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E0E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public WriteCallbackInfo()
			{
			}

			// Token: 0x04000741 RID: 1857
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000741")]
			public Type Type;

			// Token: 0x04000742 RID: 1858
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000742")]
			public string TypeName;

			// Token: 0x04000743 RID: 1859
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000743")]
			public string TypeNs;

			// Token: 0x04000744 RID: 1860
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000744")]
			public XmlSerializationWriteCallback Callback;
		}
	}
}
