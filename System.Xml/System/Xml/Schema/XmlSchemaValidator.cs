using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents an XML Schema Definition Language (XSD) Schema validation engine. The <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> class cannot be inherited.</summary>
	// Token: 0x02000265 RID: 613
	[Token(Token = "0x2000265")]
	public sealed class XmlSchemaValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> class.</summary>
		/// <param name="nameTable">An <see cref="T:System.Xml.XmlNameTable" /> object containing element and attribute names as atomized strings.</param>
		/// <param name="schemas">An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object containing the XML Schema Definition Language (XSD) schemas used for validation.</param>
		/// <param name="namespaceResolver">An <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used for resolving namespaces encountered during validation.</param>
		/// <param name="validationFlags">An <see cref="T:System.Xml.Schema.XmlSchemaValidationFlags" /> value specifying schema validation options.</param>
		/// <exception cref="T:System.ArgumentNullException">One or more of the parameters specified are <see langword="null" />.</exception>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">An error occurred while compiling schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> parameter.</exception>
		// Token: 0x06001777 RID: 6007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001777")]
		[Address(RVA = "0x284CC0", Offset = "0x2840C0", VA = "0x10284CC0")]
		public XmlSchemaValidator(XmlNameTable nameTable, XmlSchemaSet schemas, IXmlNamespaceResolver namespaceResolver, XmlSchemaValidationFlags validationFlags)
		{
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001778")]
		[Address(RVA = "0x27F840", Offset = "0x27EC40", VA = "0x1027F840")]
		private void Init()
		{
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001779")]
		[Address(RVA = "0x281CF0", Offset = "0x2810F0", VA = "0x10281CF0")]
		private void Reset()
		{
		}

		/// <summary>Sets the <see cref="T:System.Xml.XmlResolver" /> object used to resolve xs:import and xs:include elements as well as xsi:schemaLocation and xsi:noNamespaceSchemaLocation attributes.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlResolver" /> object; the default is an <see cref="T:System.Xml.XmlUrlResolver" /> object.</returns>
		// Token: 0x170006AA RID: 1706
		// (set) Token: 0x0600177A RID: 6010 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006AA")]
		public XmlResolver XmlResolver
		{
			[Token(Token = "0x600177A")]
			[Address(RVA = "0x1AB050", Offset = "0x1AA450", VA = "0x101AB050")]
			set
			{
			}
		}

		/// <summary>Gets or sets the line number information for the XML node being validated.</summary>
		/// <returns>An <see cref="T:System.Xml.IXmlLineInfo" /> object.</returns>
		// Token: 0x170006AB RID: 1707
		// (set) Token: 0x0600177B RID: 6011 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006AB")]
		public IXmlLineInfo LineInfoProvider
		{
			[Token(Token = "0x600177B")]
			[Address(RVA = "0x285030", Offset = "0x284430", VA = "0x10285030")]
			set
			{
			}
		}

		/// <summary>Gets or sets the source URI for the XML node being validated.</summary>
		/// <returns>A <see cref="T:System.Uri" /> object representing the source URI for the XML node being validated; the default is <see langword="null" />.</returns>
		// Token: 0x170006AC RID: 1708
		// (set) Token: 0x0600177C RID: 6012 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006AC")]
		public Uri SourceUri
		{
			[Token(Token = "0x600177C")]
			[Address(RVA = "0x285050", Offset = "0x284450", VA = "0x10285050")]
			set
			{
			}
		}

		/// <summary>Gets or sets the object sent as the sender object of a validation event.</summary>
		/// <returns>An <see cref="T:System.Object" />; the default is this <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object.</returns>
		// Token: 0x170006AD RID: 1709
		// (set) Token: 0x0600177D RID: 6013 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006AD")]
		public object ValidationEventSender
		{
			[Token(Token = "0x600177D")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		/// <summary>The <see cref="T:System.Xml.Schema.ValidationEventHandler" /> that receives schema validation warnings and errors encountered during schema validation.</summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600177E RID: 6014 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x0600177F RID: 6015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000002")]
		public event ValidationEventHandler ValidationEventHandler
		{
			[Token(Token = "0x600177E")]
			[Address(RVA = "0x284E60", Offset = "0x284260", VA = "0x10284E60")]
			add
			{
			}
			[Token(Token = "0x600177F")]
			[Address(RVA = "0x284FD0", Offset = "0x2843D0", VA = "0x10284FD0")]
			remove
			{
			}
		}

		/// <summary>Adds an XML Schema Definition Language (XSD) schema to the set of schemas used for validation.</summary>
		/// <param name="schema">An <see cref="T:System.Xml.Schema.XmlSchema" /> object to add to the set of schemas used for validation.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchema" /> parameter specified is <see langword="null" />.</exception>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The target namespace of the <see cref="T:System.Xml.Schema.XmlSchema" /> parameter matches that of any element or attribute already encountered by the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object.</exception>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">The <see cref="T:System.Xml.Schema.XmlSchema" /> parameter is invalid.</exception>
		// Token: 0x06001780 RID: 6016 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001780")]
		[Address(RVA = "0x27AF50", Offset = "0x27A350", VA = "0x1027AF50")]
		public void AddSchema(XmlSchema schema)
		{
		}

		/// <summary>Initializes the state of the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object.</summary>
		/// <exception cref="T:System.InvalidOperationException">Calling the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.Initialize" /> method is valid immediately after the construction of an <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object or after a call to <see cref="M:System.Xml.Schema.XmlSchemaValidator.EndValidation" /> only.</exception>
		// Token: 0x06001781 RID: 6017 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001781")]
		[Address(RVA = "0x27FCC0", Offset = "0x27F0C0", VA = "0x1027FCC0")]
		public void Initialize()
		{
		}

		/// <summary>Initializes the state of the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object using the <see cref="T:System.Xml.Schema.XmlSchemaObject" /> specified for partial validation.</summary>
		/// <param name="partialValidationType">An <see cref="T:System.Xml.Schema.XmlSchemaElement" />, <see cref="T:System.Xml.Schema.XmlSchemaAttribute" />, or <see cref="T:System.Xml.Schema.XmlSchemaType" /> object used to initialize the validation context of the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object for partial validation.</param>
		/// <exception cref="T:System.InvalidOperationException">Calling the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.Initialize" /> method is valid immediately after the construction of an <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object or after a call to <see cref="M:System.Xml.Schema.XmlSchemaValidator.EndValidation" /> only.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> parameter is not an <see cref="T:System.Xml.Schema.XmlSchemaElement" />, <see cref="T:System.Xml.Schema.XmlSchemaAttribute" />, or <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> parameter cannot be <see langword="null" />.</exception>
		// Token: 0x06001782 RID: 6018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001782")]
		[Address(RVA = "0x27FA90", Offset = "0x27EE90", VA = "0x1027FA90")]
		public void Initialize(XmlSchemaObject partialValidationType)
		{
		}

		/// <summary>Validates the element in the current context with the xsi:Type, xsi:Nil, xsi:SchemaLocation, and xsi:NoNamespaceSchemaLocation attribute values specified.</summary>
		/// <param name="localName">The local name of the element to validate.</param>
		/// <param name="namespaceUri">The namespace URI of the element to validate.</param>
		/// <param name="schemaInfo">An <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> object whose properties are set on successful validation of the element's name. This parameter can be <see langword="null" />.</param>
		/// <param name="xsiType">The xsi:Type attribute value of the element. This parameter can be <see langword="null" />.</param>
		/// <param name="xsiNil">The xsi:Nil attribute value of the element. This parameter can be <see langword="null" />.</param>
		/// <param name="xsiSchemaLocation">The xsi:SchemaLocation attribute value of the element. This parameter can be <see langword="null" />.</param>
		/// <param name="xsiNoNamespaceSchemaLocation">The xsi:NoNamespaceSchemaLocation attribute value of the element. This parameter can be <see langword="null" />.</param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The element's name is not valid in the current context.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateElement" /> method was not called in the correct sequence. For example, the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateElement" /> method is called after calling <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateAttribute" />.</exception>
		// Token: 0x06001783 RID: 6019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001783")]
		[Address(RVA = "0x283C90", Offset = "0x283090", VA = "0x10283C90")]
		public void ValidateElement(string localName, string namespaceUri, XmlSchemaInfo schemaInfo, string xsiType, string xsiNil, string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
		}

		/// <summary>Validates the attribute name, namespace URI, and value in the current element context.</summary>
		/// <param name="localName">The local name of the attribute to validate.</param>
		/// <param name="namespaceUri">The namespace URI of the attribute to validate.</param>
		/// <param name="attributeValue">An <see cref="T:System.Xml.Schema.XmlValueGetter" /><see langword="delegate" /> used to pass the attribute's value as a Common Language Runtime (CLR) type compatible with the XML Schema Definition Language (XSD) type of the attribute.</param>
		/// <param name="schemaInfo">An <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> object whose properties are set on successful validation of the attribute. This parameter and can be <see langword="null" />.</param>
		/// <returns>The validated attribute's value.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The attribute is not valid in the current element context.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateAttribute" /> method was not called in the correct sequence. For example, calling <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateAttribute" /> after calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.ValidateEndOfAttributes(System.Xml.Schema.XmlSchemaInfo)" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">One or more of the parameters specified are <see langword="null" />.</exception>
		// Token: 0x06001784 RID: 6020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001784")]
		[Address(RVA = "0x283010", Offset = "0x282410", VA = "0x10283010")]
		public object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValue, XmlSchemaInfo schemaInfo)
		{
			return null;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001785")]
		[Address(RVA = "0x283080", Offset = "0x282480", VA = "0x10283080")]
		private object ValidateAttribute(string lName, string ns, XmlValueGetter attributeValueGetter, string attributeStringValue, XmlSchemaInfo schemaInfo)
		{
			return null;
		}

		/// <summary>Verifies whether all the required attributes in the element context are present and prepares the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object to validate the child content of the element.</summary>
		/// <param name="schemaInfo">An <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> object whose properties are set on successful verification that all the required attributes in the element context are present. This parameter can be <see langword="null" />.</param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">One or more of the required attributes in the current element context were not found.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Xml.Schema.XmlSchemaValidator.ValidateEndOfAttributes(System.Xml.Schema.XmlSchemaInfo)" /> method was not called in the correct sequence. For example, calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.ValidateEndOfAttributes(System.Xml.Schema.XmlSchemaInfo)" /> after calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.SkipToEndElement(System.Xml.Schema.XmlSchemaInfo)" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">One or more of the parameters specified are <see langword="null" />.</exception>
		// Token: 0x06001786 RID: 6022 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001786")]
		[Address(RVA = "0x2840C0", Offset = "0x2834C0", VA = "0x102840C0")]
		public void ValidateEndOfAttributes(XmlSchemaInfo schemaInfo)
		{
		}

		/// <summary>Validates whether the text returned by the <see cref="T:System.Xml.Schema.XmlValueGetter" /> object specified is allowed in the current element context, and accumulates the text for validation if the current element has simple content.</summary>
		/// <param name="elementValue">An <see cref="T:System.Xml.Schema.XmlValueGetter" /><see langword="delegate" /> used to pass the text value as a Common Language Runtime (CLR) type compatible with the XML Schema Definition Language (XSD) type of the attribute.</param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The text <see langword="string" /> specified is not allowed in the current element context.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateText" /> method was not called in the correct sequence. For example, the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateText" /> method is called after calling <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateAttribute" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The text <see langword="string" /> parameter cannot be <see langword="null" />.</exception>
		// Token: 0x06001787 RID: 6023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001787")]
		[Address(RVA = "0x284560", Offset = "0x283960", VA = "0x10284560")]
		public void ValidateText(XmlValueGetter elementValue)
		{
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001788")]
		[Address(RVA = "0x2841D0", Offset = "0x2835D0", VA = "0x102841D0")]
		private void ValidateText(string elementStringValue, XmlValueGetter elementValueGetter)
		{
		}

		/// <summary>Validates whether the white space returned by the <see cref="T:System.Xml.Schema.XmlValueGetter" /> object specified is allowed in the current element context, and accumulates the white space for validation if the current element has simple content.</summary>
		/// <param name="elementValue">An <see cref="T:System.Xml.Schema.XmlValueGetter" /><see langword="delegate" /> used to pass the white space value as a Common Language Runtime (CLR) type compatible with the XML Schema Definition Language (XSD) type of the attribute.</param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">White space is not allowed in the current element context.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateWhitespace" /> method was not called in the correct sequence. For example, if the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateWhitespace" /> method is called after calling <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateAttribute" />.</exception>
		// Token: 0x06001789 RID: 6025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001789")]
		[Address(RVA = "0x284790", Offset = "0x283B90", VA = "0x10284790")]
		public void ValidateWhitespace(XmlValueGetter elementValue)
		{
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600178A")]
		[Address(RVA = "0x2845D0", Offset = "0x2839D0", VA = "0x102845D0")]
		private void ValidateWhitespace(string elementStringValue, XmlValueGetter elementValueGetter)
		{
		}

		/// <summary>Verifies if the text content of the element is valid according to its data type for elements with simple content, and verifies if the content of the current element is complete for elements with complex content.</summary>
		/// <param name="schemaInfo">An <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> object whose properties are set on successful validation of the element. This parameter can be <see langword="null" />.</param>
		/// <returns>The parsed, typed text value of the element if the element has simple content.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The element's content is not valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateEndElement" /> method was not called in the correct sequence. For example, if the <see cref="Overload:System.Xml.Schema.XmlSchemaValidator.ValidateEndElement" /> method is called after calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.SkipToEndElement(System.Xml.Schema.XmlSchemaInfo)" />.</exception>
		// Token: 0x0600178B RID: 6027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600178B")]
		[Address(RVA = "0x2840A0", Offset = "0x2834A0", VA = "0x102840A0")]
		public object ValidateEndElement(XmlSchemaInfo schemaInfo)
		{
			return null;
		}

		/// <summary>Skips validation of the current element content and prepares the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> object to validate content in the parent element's context.</summary>
		/// <param name="schemaInfo">An <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> object whose properties are set if the current element content is successfully skipped. This parameter can be <see langword="null" />.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Xml.Schema.XmlSchemaValidator.SkipToEndElement(System.Xml.Schema.XmlSchemaInfo)" /> method was not called in the correct sequence. For example, calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.SkipToEndElement(System.Xml.Schema.XmlSchemaInfo)" /> after calling <see cref="M:System.Xml.Schema.XmlSchemaValidator.SkipToEndElement(System.Xml.Schema.XmlSchemaInfo)" />.</exception>
		// Token: 0x0600178C RID: 6028 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600178C")]
		[Address(RVA = "0x2825E0", Offset = "0x2819E0", VA = "0x102825E0")]
		public void SkipToEndElement(XmlSchemaInfo schemaInfo)
		{
		}

		/// <summary>Ends validation and checks identity constraints for the entire XML document.</summary>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">An identity constraint error was found in the XML document.</exception>
		// Token: 0x0600178D RID: 6029 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600178D")]
		[Address(RVA = "0x27E820", Offset = "0x27DC20", VA = "0x1027E820")]
		public void EndValidation()
		{
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600178E")]
		[Address(RVA = "0x27F3E0", Offset = "0x27E7E0", VA = "0x1027F3E0")]
		internal void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes, bool createNodeData)
		{
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006AE")]
		internal XmlSchemaSet SchemaSet
		{
			[Token(Token = "0x600178F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x00009D98 File Offset: 0x00007F98
		[Token(Token = "0x170006AF")]
		internal XmlSchemaValidationFlags ValidationFlags
		{
			[Token(Token = "0x6001790")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return XmlSchemaValidationFlags.None;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00009DB0 File Offset: 0x00007FB0
		[Token(Token = "0x170006B0")]
		internal XmlSchemaContentType CurrentContentType
		{
			[Token(Token = "0x6001791")]
			[Address(RVA = "0x284EC0", Offset = "0x2842C0", VA = "0x10284EC0")]
			get
			{
				return XmlSchemaContentType.TextOnly;
			}
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001792")]
		[Address(RVA = "0x2825C0", Offset = "0x2819C0", VA = "0x102825C0")]
		internal void SetDtdSchemaInfo(IDtdInfo dtdSchemaInfo)
		{
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x00009DC8 File Offset: 0x00007FC8
		[Token(Token = "0x170006B1")]
		private bool StrictlyAssessed
		{
			[Token(Token = "0x6001793")]
			[Address(RVA = "0x284F90", Offset = "0x284390", VA = "0x10284F90")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x00009DE0 File Offset: 0x00007FE0
		[Token(Token = "0x170006B2")]
		private bool HasSchema
		{
			[Token(Token = "0x6001794")]
			[Address(RVA = "0x284F10", Offset = "0x284310", VA = "0x10284F10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001795")]
		[Address(RVA = "0x27EDC0", Offset = "0x27E1C0", VA = "0x1027EDC0")]
		internal string GetConcatenatedValue()
		{
			return null;
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001796")]
		[Address(RVA = "0x27FE10", Offset = "0x27F210", VA = "0x1027FE10")]
		private object InternalValidateEndElement(XmlSchemaInfo schemaInfo, object typedValue)
		{
			return null;
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001797")]
		[Address(RVA = "0x281440", Offset = "0x280840", VA = "0x10281440")]
		private void ProcessSchemaLocations(string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001798")]
		[Address(RVA = "0x2838A0", Offset = "0x282CA0", VA = "0x102838A0")]
		private object ValidateElementContext(XmlQualifiedName elementName, out bool invalidElementInContext)
		{
			return null;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001799")]
		[Address(RVA = "0x27F120", Offset = "0x27E520", VA = "0x1027F120")]
		private XmlSchemaElement GetSubstitutionGroupHead(XmlQualifiedName member)
		{
			return null;
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179A")]
		[Address(RVA = "0x2829A0", Offset = "0x281DA0", VA = "0x102829A0")]
		private object ValidateAtomicValue(string stringValue, out XmlSchemaSimpleType memberType)
		{
			return null;
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179B")]
		[Address(RVA = "0x282BF0", Offset = "0x281FF0", VA = "0x10282BF0")]
		private object ValidateAtomicValue(object parsedValue, out XmlSchemaSimpleType memberType)
		{
			return null;
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179C")]
		[Address(RVA = "0x27F380", Offset = "0x27E780", VA = "0x1027F380")]
		private string GetTypeName(SchemaDeclBase decl)
		{
			return null;
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600179D")]
		[Address(RVA = "0x281D80", Offset = "0x281180", VA = "0x10281D80")]
		private void SaveTextValue(object value)
		{
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600179E")]
		[Address(RVA = "0x281A50", Offset = "0x280E50", VA = "0x10281A50")]
		private void Push(XmlQualifiedName elementName)
		{
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600179F")]
		[Address(RVA = "0x280720", Offset = "0x27FB20", VA = "0x10280720")]
		private void Pop()
		{
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017A0")]
		[Address(RVA = "0x27EB60", Offset = "0x27DF60", VA = "0x1027EB60")]
		private SchemaElementDecl FastGetElementDecl(XmlQualifiedName elementName, object particle)
		{
			return null;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017A1")]
		[Address(RVA = "0x27C680", Offset = "0x27BA80", VA = "0x1027C680")]
		private SchemaElementDecl CheckXsiTypeAndNil(SchemaElementDecl elementDecl, string xsiType, string xsiNil, ref bool declFound)
		{
			return null;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A2")]
		[Address(RVA = "0x2827C0", Offset = "0x281BC0", VA = "0x102827C0")]
		private void ThrowDeclNotFoundWarningOrError(bool declFound)
		{
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A3")]
		[Address(RVA = "0x27BAC0", Offset = "0x27AEC0", VA = "0x1027BAC0")]
		private void CheckElementProperties()
		{
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A4")]
		[Address(RVA = "0x284180", Offset = "0x283580", VA = "0x10284180")]
		private void ValidateStartElementIdentityConstraints()
		{
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017A5")]
		[Address(RVA = "0x27BF80", Offset = "0x27B380", VA = "0x1027BF80")]
		private SchemaAttDef CheckIsXmlAttribute(XmlQualifiedName attQName)
		{
			return null;
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A6")]
		[Address(RVA = "0x27B330", Offset = "0x27A730", VA = "0x1027B330")]
		private void AddXmlNamespaceSchema()
		{
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017A7")]
		[Address(RVA = "0x27C0A0", Offset = "0x27B4A0", VA = "0x1027C0A0")]
		internal object CheckMixedValueConstraint(string elementValue)
		{
			return null;
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A8")]
		[Address(RVA = "0x280320", Offset = "0x27F720", VA = "0x10280320")]
		private void LoadSchema(string uri, string url)
		{
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017A9")]
		[Address(RVA = "0x281BF0", Offset = "0x280FF0", VA = "0x10281BF0")]
		internal void RecompileSchemaSet()
		{
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017AA")]
		[Address(RVA = "0x2817F0", Offset = "0x280BF0", VA = "0x102817F0")]
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name, bool attrValue)
		{
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AB")]
		[Address(RVA = "0x27B7C0", Offset = "0x27ABC0", VA = "0x1027B7C0")]
		private object CheckAttributeValue(object value, SchemaAttDef attdef)
		{
			return null;
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AC")]
		[Address(RVA = "0x27BB80", Offset = "0x27AF80", VA = "0x1027BB80")]
		private object CheckElementValue(string stringValue)
		{
			return null;
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017AD")]
		[Address(RVA = "0x27C540", Offset = "0x27B940", VA = "0x1027C540")]
		private void CheckTokenizedTypes(XmlSchemaDatatype dtype, object typedValue, bool attrValue)
		{
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AE")]
		[Address(RVA = "0x27ED90", Offset = "0x27E190", VA = "0x1027ED90")]
		private object FindId(string name)
		{
			return null;
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017AF")]
		[Address(RVA = "0x27BEC0", Offset = "0x27B2C0", VA = "0x1027BEC0")]
		private void CheckForwardRefs()
		{
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x00009DF8 File Offset: 0x00007FF8
		[Token(Token = "0x170006B3")]
		private bool HasIdentityConstraints
		{
			[Token(Token = "0x60017B0")]
			[Address(RVA = "0x284EF0", Offset = "0x2842F0", VA = "0x10284EF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00009E10 File Offset: 0x00008010
		[Token(Token = "0x170006B4")]
		internal bool ProcessIdentityConstraints
		{
			[Token(Token = "0x60017B1")]
			[Address(RVA = "0x284F50", Offset = "0x284350", VA = "0x10284F50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00009E28 File Offset: 0x00008028
		[Token(Token = "0x170006B5")]
		internal bool ReportValidationWarnings
		{
			[Token(Token = "0x60017B2")]
			[Address(RVA = "0x284F80", Offset = "0x284380", VA = "0x10284F80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00009E40 File Offset: 0x00008040
		[Token(Token = "0x170006B6")]
		internal bool ProcessSchemaHints
		{
			[Token(Token = "0x60017B3")]
			[Address(RVA = "0x284F60", Offset = "0x284360", VA = "0x10284F60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017B4")]
		[Address(RVA = "0x27C300", Offset = "0x27B700", VA = "0x1027C300")]
		private void CheckStateTransition(ValidatorState toState, string methodName)
		{
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017B5")]
		[Address(RVA = "0x27CD10", Offset = "0x27C110", VA = "0x1027CD10")]
		private void ClearPSVI()
		{
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017B6")]
		[Address(RVA = "0x27C160", Offset = "0x27B560", VA = "0x1027C160")]
		private void CheckRequiredAttributes(SchemaElementDecl currentElementDecl)
		{
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B7")]
		[Address(RVA = "0x27F020", Offset = "0x27E420", VA = "0x1027F020")]
		private XmlSchemaElement GetSchemaElement()
		{
			return null;
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017B8")]
		[Address(RVA = "0x27EDF0", Offset = "0x27E1F0", VA = "0x1027EDF0")]
		internal string GetDefaultAttributePrefix(string attributeNS)
		{
			return null;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017B9")]
		[Address(RVA = "0x27AB40", Offset = "0x279F40", VA = "0x1027AB40")]
		private void AddIdentityConstraints()
		{
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017BA")]
		[Address(RVA = "0x27D300", Offset = "0x27C700", VA = "0x1027D300")]
		private void ElementIdentityConstraints()
		{
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017BB")]
		[Address(RVA = "0x27B3C0", Offset = "0x27A7C0", VA = "0x1027B3C0")]
		private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, XmlSchemaDatatype datatype)
		{
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017BC")]
		[Address(RVA = "0x27DEE0", Offset = "0x27D2E0", VA = "0x1027DEE0")]
		private void EndElementIdentityConstraints(object typedValue, string stringValue, XmlSchemaDatatype datatype)
		{
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017BD")]
		[Address(RVA = "0x27D5C0", Offset = "0x27C9C0", VA = "0x1027D5C0")]
		internal static void ElementValidationError(XmlQualifiedName name, ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017BE")]
		[Address(RVA = "0x27CD70", Offset = "0x27C170", VA = "0x1027CD70")]
		internal static void CompleteValidationError(ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017BF")]
		[Address(RVA = "0x280820", Offset = "0x27FC20", VA = "0x10280820")]
		internal static string PrintExpectedElements(ArrayList expected, bool getParticles)
		{
			return null;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C0")]
		[Address(RVA = "0x281200", Offset = "0x280600", VA = "0x10281200")]
		private static string PrintNames(ArrayList expected)
		{
			return null;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C1")]
		[Address(RVA = "0x280CF0", Offset = "0x2800F0", VA = "0x10280CF0")]
		private static void PrintNamesWithNS(ArrayList expected, StringBuilder builder)
		{
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C2")]
		[Address(RVA = "0x27E9A0", Offset = "0x27DDA0", VA = "0x1027E9A0")]
		private static void EnumerateAny(StringBuilder builder, string namespaces)
		{
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C3")]
		[Address(RVA = "0x281BA0", Offset = "0x280FA0", VA = "0x10281BA0")]
		internal static string QNameString(string localName, string ns)
		{
			return null;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C4")]
		[Address(RVA = "0x27B600", Offset = "0x27AA00", VA = "0x1027B600")]
		internal static string BuildElementName(XmlQualifiedName qname)
		{
			return null;
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C5")]
		[Address(RVA = "0x27B670", Offset = "0x27AA70", VA = "0x1027B670")]
		internal static string BuildElementName(string localName, string ns)
		{
			return null;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C6")]
		[Address(RVA = "0x281340", Offset = "0x280740", VA = "0x10281340")]
		private void ProcessEntity(string name)
		{
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C7")]
		[Address(RVA = "0x282280", Offset = "0x281680", VA = "0x10282280")]
		private void SendValidationEvent(string code)
		{
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C8")]
		[Address(RVA = "0x2823D0", Offset = "0x2817D0", VA = "0x102823D0")]
		private void SendValidationEvent(string code, string[] args)
		{
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017C9")]
		[Address(RVA = "0x2820F0", Offset = "0x2814F0", VA = "0x102820F0")]
		private void SendValidationEvent(string code, string arg)
		{
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CA")]
		[Address(RVA = "0x282470", Offset = "0x281870", VA = "0x10282470")]
		private void SendValidationEvent(string code, string arg1, string arg2)
		{
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CB")]
		[Address(RVA = "0x281F60", Offset = "0x281360", VA = "0x10281F60")]
		private void SendValidationEvent(string code, string[] args, Exception innerException, XmlSeverityType severity)
		{
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CC")]
		[Address(RVA = "0x2822C0", Offset = "0x2816C0", VA = "0x102822C0")]
		private void SendValidationEvent(string code, string[] args, Exception innerException)
		{
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CD")]
		[Address(RVA = "0x281EE0", Offset = "0x2812E0", VA = "0x10281EE0")]
		private void SendValidationEvent(XmlSchemaValidationException e)
		{
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CE")]
		[Address(RVA = "0x282190", Offset = "0x281590", VA = "0x10282190")]
		private void SendValidationEvent(XmlSchemaException e)
		{
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017CF")]
		[Address(RVA = "0x281DC0", Offset = "0x2811C0", VA = "0x10281DC0")]
		private void SendValidationEvent(string code, string msg, XmlSeverityType severity)
		{
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017D0")]
		[Address(RVA = "0x282020", Offset = "0x281420", VA = "0x10282020")]
		private void SendValidationEvent(XmlSchemaValidationException e, XmlSeverityType severity)
		{
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60017D1")]
		[Address(RVA = "0x281E70", Offset = "0x281270", VA = "0x10281E70")]
		internal static void SendValidationEvent(ValidationEventHandler eventHandler, object sender, XmlSchemaValidationException e, XmlSeverityType severity)
		{
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60017D2")]
		[Address(RVA = "0x284800", Offset = "0x283C00", VA = "0x10284800")]
		static XmlSchemaValidator()
		{
		}

		// Token: 0x04000CBF RID: 3263
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CBF")]
		private XmlSchemaSet schemaSet;

		// Token: 0x04000CC0 RID: 3264
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000CC0")]
		private XmlSchemaValidationFlags validationFlags;

		// Token: 0x04000CC1 RID: 3265
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CC1")]
		private int startIDConstraint;

		// Token: 0x04000CC2 RID: 3266
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000CC2")]
		private bool isRoot;

		// Token: 0x04000CC3 RID: 3267
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC3")]
		private bool rootHasSchema;

		// Token: 0x04000CC4 RID: 3268
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC4")]
		private bool attrValid;

		// Token: 0x04000CC5 RID: 3269
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC5")]
		private bool checkEntity;

		// Token: 0x04000CC6 RID: 3270
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC6")]
		private SchemaInfo compiledSchemaInfo;

		// Token: 0x04000CC7 RID: 3271
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000CC7")]
		private IDtdInfo dtdSchemaInfo;

		// Token: 0x04000CC8 RID: 3272
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CC8")]
		private Hashtable validatedNamespaces;

		// Token: 0x04000CC9 RID: 3273
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000CC9")]
		private HWStack validationStack;

		// Token: 0x04000CCA RID: 3274
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CCA")]
		private ValidationState context;

		// Token: 0x04000CCB RID: 3275
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000CCB")]
		private ValidatorState currentState;

		// Token: 0x04000CCC RID: 3276
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CCC")]
		private Hashtable attPresence;

		// Token: 0x04000CCD RID: 3277
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000CCD")]
		private SchemaAttDef wildID;

		// Token: 0x04000CCE RID: 3278
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000CCE")]
		private Hashtable IDs;

		// Token: 0x04000CCF RID: 3279
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000CCF")]
		private IdRefNode idRefListHead;

		// Token: 0x04000CD0 RID: 3280
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000CD0")]
		private XmlQualifiedName contextQName;

		// Token: 0x04000CD1 RID: 3281
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000CD1")]
		private string NsXs;

		// Token: 0x04000CD2 RID: 3282
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000CD2")]
		private string NsXsi;

		// Token: 0x04000CD3 RID: 3283
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000CD3")]
		private string NsXmlNs;

		// Token: 0x04000CD4 RID: 3284
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000CD4")]
		private string NsXml;

		// Token: 0x04000CD5 RID: 3285
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000CD5")]
		private XmlSchemaObject partialValidationType;

		// Token: 0x04000CD6 RID: 3286
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000CD6")]
		private StringBuilder textValue;

		// Token: 0x04000CD7 RID: 3287
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000CD7")]
		private ValidationEventHandler eventHandler;

		// Token: 0x04000CD8 RID: 3288
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000CD8")]
		private object validationEventSender;

		// Token: 0x04000CD9 RID: 3289
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000CD9")]
		private XmlNameTable nameTable;

		// Token: 0x04000CDA RID: 3290
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000CDA")]
		private IXmlLineInfo positionInfo;

		// Token: 0x04000CDB RID: 3291
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000CDB")]
		private IXmlLineInfo dummyPositionInfo;

		// Token: 0x04000CDC RID: 3292
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000CDC")]
		private XmlResolver xmlResolver;

		// Token: 0x04000CDD RID: 3293
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000CDD")]
		private Uri sourceUri;

		// Token: 0x04000CDE RID: 3294
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000CDE")]
		private string sourceUriString;

		// Token: 0x04000CDF RID: 3295
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000CDF")]
		private IXmlNamespaceResolver nsResolver;

		// Token: 0x04000CE0 RID: 3296
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000CE0")]
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000CE1 RID: 3297
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000CE1")]
		private string xsiTypeString;

		// Token: 0x04000CE2 RID: 3298
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000CE2")]
		private string xsiNilString;

		// Token: 0x04000CE3 RID: 3299
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000CE3")]
		private string xsiSchemaLocationString;

		// Token: 0x04000CE4 RID: 3300
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000CE4")]
		private string xsiNoNamespaceSchemaLocationString;

		// Token: 0x04000CE5 RID: 3301
		[Token(Token = "0x4000CE5")]
		private static readonly XmlSchemaDatatype dtQName;

		// Token: 0x04000CE6 RID: 3302
		[Token(Token = "0x4000CE6")]
		private static readonly XmlSchemaDatatype dtCDATA;

		// Token: 0x04000CE7 RID: 3303
		[Token(Token = "0x4000CE7")]
		private static readonly XmlSchemaDatatype dtStringArray;

		// Token: 0x04000CE8 RID: 3304
		[Token(Token = "0x4000CE8")]
		private static XmlSchemaParticle[] EmptyParticleArray;

		// Token: 0x04000CE9 RID: 3305
		[Token(Token = "0x4000CE9")]
		private static XmlSchemaAttribute[] EmptyAttributeArray;

		// Token: 0x04000CEA RID: 3306
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000CEA")]
		private XmlCharType xmlCharType;

		// Token: 0x04000CEB RID: 3307
		[Token(Token = "0x4000CEB")]
		internal static bool[,] ValidStates;

		// Token: 0x04000CEC RID: 3308
		[Token(Token = "0x4000CEC")]
		private static string[] MethodNames;
	}
}
