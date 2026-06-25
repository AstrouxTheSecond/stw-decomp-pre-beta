using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an attribute. Valid and default values for the attribute are defined in a document type definition (DTD) or schema.</summary>
	// Token: 0x020000A5 RID: 165
	[Token(Token = "0x20000A5")]
	public class XmlAttribute : XmlNode
	{
		// Token: 0x060007E3 RID: 2019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E3")]
		[Address(RVA = "0x383C00", Offset = "0x383000", VA = "0x10383C00")]
		internal XmlAttribute(XmlName name, XmlDocument doc)
		{
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00004E00 File Offset: 0x00003000
		[Token(Token = "0x17000201")]
		internal int LocalNameHash
		{
			[Token(Token = "0x60007E4")]
			[Address(RVA = "0x2AC200", Offset = "0x2AB600", VA = "0x102AC200")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlAttribute" /> class.</summary>
		/// <param name="prefix">The namespace prefix.</param>
		/// <param name="localName">The local name of the attribute.</param>
		/// <param name="namespaceURI">The namespace uniform resource identifier (URI).</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x060007E5 RID: 2021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x383BC0", Offset = "0x382FC0", VA = "0x10383BC0")]
		protected internal XmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc)
		{
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000202")]
		internal XmlName XmlName
		{
			[Token(Token = "0x60007E6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007E7")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself </param>
		/// <returns>The duplicate node.</returns>
		// Token: 0x060007E8 RID: 2024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0x383600", Offset = "0x382A00", VA = "0x10383600", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets the parent of this node. For <see langword="XmlAttribute" /> nodes, this property always returns <see langword="null" />.</summary>
		/// <returns>For <see langword="XmlAttribute" /> nodes, this property always returns <see langword="null" />.</returns>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000203")]
		public override XmlNode ParentNode
		{
			[Token(Token = "0x60007E9")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>The qualified name of the attribute node.</returns>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000204")]
		public override string Name
		{
			[Token(Token = "0x60007EA")]
			[Address(RVA = "0x383D70", Offset = "0x383170", VA = "0x10383D70", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>The name of the attribute node with the prefix removed. In the following example &lt;book bk:genre= 'novel'&gt;, the <see langword="LocalName" /> of the attribute is <see langword="genre" />.</returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000205")]
		public override string LocalName
		{
			[Token(Token = "0x60007EB")]
			[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the namespace URI of this node.</summary>
		/// <returns>The namespace URI of this node. If the attribute is not explicitly given a namespace, this property returns String.Empty.</returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000206")]
		public override string NamespaceURI
		{
			[Token(Token = "0x60007EC")]
			[Address(RVA = "0x2AC130", Offset = "0x2AB530", VA = "0x102AC130", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the namespace prefix of this node.</summary>
		/// <returns>The namespace prefix of this node. If there is no prefix, this property returns String.Empty.</returns>
		/// <exception cref="T:System.ArgumentException">This node is read-only.</exception>
		/// <exception cref="T:System.Xml.XmlException">The specified prefix contains an invalid character.The specified prefix is malformed.The namespaceURI of this node is <see langword="null" />.The specified prefix is "xml", and the namespaceURI of this node is different from "http://www.w3.org/XML/1998/namespace".This node is an attribute, the specified prefix is "xmlns", and the namespaceURI of this node is different from "http://www.w3.org/2000/xmlns/".This node is an attribute, and the qualifiedName of this node is "xmlns" [Namespaces].</exception>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000207")]
		public override string Prefix
		{
			[Token(Token = "0x60007ED")]
			[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150", Slot = "34")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007EE")]
			[Address(RVA = "0x383FF0", Offset = "0x3833F0", VA = "0x10383FF0", Slot = "35")]
			set
			{
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type for <see langword="XmlAttribute" /> nodes is XmlNodeType.Attribute.</returns>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x17000208")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x60007EF")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlDocument" /> to which this node belongs.</summary>
		/// <returns>An XML document to which this node belongs.</returns>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000209")]
		public override XmlDocument OwnerDocument
		{
			[Token(Token = "0x60007F0")]
			[Address(RVA = "0x2AC220", Offset = "0x2AB620", VA = "0x102AC220", Slot = "15")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node. For <see langword="XmlAttribute" /> nodes, this property is the value of attribute.</returns>
		/// <exception cref="T:System.ArgumentException">The node is read-only and a set operation is called.</exception>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020A")]
		public override string Value
		{
			[Token(Token = "0x60007F1")]
			[Address(RVA = "0x383E20", Offset = "0x383220", VA = "0x10383E20", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007F2")]
			[Address(RVA = "0x384070", Offset = "0x383470", VA = "0x10384070", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets the post-schema-validation-infoset that has been assigned to this node as a result of schema validation.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.IXmlSchemaInfo" /> containing the post-schema-validation-infoset of this node.</returns>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700020B")]
		public override IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x60007F3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "41")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the concatenated values of the node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children. For attribute nodes, this property has the same functionality as the <see cref="P:System.Xml.XmlAttribute.Value" /> property.</returns>
		// Token: 0x1700020C RID: 524
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020C")]
		public override string InnerText
		{
			[Token(Token = "0x60007F4")]
			[Address(RVA = "0x383F30", Offset = "0x383330", VA = "0x10383F30", Slot = "39")]
			set
			{
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x60007F5")]
		[Address(RVA = "0x3837B0", Offset = "0x382BB0", VA = "0x103837B0")]
		internal bool PrepareOwnerElementInElementIdAttrMap()
		{
			return default(bool);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007F6")]
		[Address(RVA = "0x3839D0", Offset = "0x382DD0", VA = "0x103839D0")]
		internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText)
		{
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00004E48 File Offset: 0x00003048
		[Token(Token = "0x1700020D")]
		internal override bool IsContainer
		{
			[Token(Token = "0x60007F7")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F8")]
		[Address(RVA = "0x3833F0", Offset = "0x3827F0", VA = "0x103833F0", Slot = "26")]
		internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			return null;
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020E")]
		internal override XmlLinkedNode LastNode
		{
			[Token(Token = "0x60007F9")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007FA")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x60007FB")]
		[Address(RVA = "0x383790", Offset = "0x382B90", VA = "0x10383790", Slot = "27")]
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return default(bool);
		}

		/// <summary>Gets a value indicating whether the attribute value was explicitly set.</summary>
		/// <returns>
		///     <see langword="true" /> if this attribute was explicitly given a value in the original instance document; otherwise, <see langword="false" />. A value of <see langword="false" /> indicates that the value of the attribute came from the DTD.</returns>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x1700020F")]
		public virtual bool Specified
		{
			[Token(Token = "0x60007FC")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "55")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Inserts the specified node immediately before the specified reference node.</summary>
		/// <param name="newChild">The <see cref="T:System.Xml.XmlNode" /> to insert.</param>
		/// <param name="refChild">The <see cref="T:System.Xml.XmlNode" /> that is the reference node. The <paramref name="newChild" /> is placed before this node.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> inserted.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.The <paramref name="refChild" /> is not a child of this node.This node is read-only.</exception>
		// Token: 0x060007FD RID: 2045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FD")]
		[Address(RVA = "0x383720", Offset = "0x382B20", VA = "0x10383720", Slot = "21")]
		public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		/// <summary>Inserts the specified node immediately after the specified reference node.</summary>
		/// <param name="newChild">The <see cref="T:System.Xml.XmlNode" /> to insert.</param>
		/// <param name="refChild">The <see cref="T:System.Xml.XmlNode" /> that is the reference node. The <paramref name="newChild" /> is placed after the <paramref name="refChild" />.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> inserted.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.The <paramref name="refChild" /> is not a child of this node.This node is read-only.</exception>
		// Token: 0x060007FE RID: 2046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FE")]
		[Address(RVA = "0x3836B0", Offset = "0x382AB0", VA = "0x103836B0", Slot = "22")]
		public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		/// <summary>Removes the specified child node.</summary>
		/// <param name="oldChild">The <see cref="T:System.Xml.XmlNode" /> to remove.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> removed.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="oldChild" /> is not a child of this node. Or this node is read-only.</exception>
		// Token: 0x060007FF RID: 2047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x383970", Offset = "0x382D70", VA = "0x10383970", Slot = "23")]
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			return null;
		}

		/// <summary>Adds the specified node to the beginning of the list of child nodes for this node.</summary>
		/// <param name="newChild">The <see cref="T:System.Xml.XmlNode" /> to add. If it is an <see cref="T:System.Xml.XmlDocumentFragment" />, the entire contents of the document fragment are moved into the child list of this node.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> added.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.This node is read-only.</exception>
		// Token: 0x06000800 RID: 2048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000800")]
		[Address(RVA = "0x383910", Offset = "0x382D10", VA = "0x10383910", Slot = "24")]
		public override XmlNode PrependChild(XmlNode newChild)
		{
			return null;
		}

		/// <summary>Adds the specified node to the end of the list of child nodes, of this node.</summary>
		/// <param name="newChild">The <see cref="T:System.Xml.XmlNode" /> to add.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> added.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.This node is read-only.</exception>
		// Token: 0x06000801 RID: 2049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000801")]
		[Address(RVA = "0x3835A0", Offset = "0x3829A0", VA = "0x103835A0", Slot = "25")]
		public override XmlNode AppendChild(XmlNode newChild)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlElement" /> to which the attribute belongs.</summary>
		/// <returns>The <see langword="XmlElement" /> that the attribute belongs to or <see langword="null" /> if this attribute is not part of an <see langword="XmlElement" />.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000210")]
		public virtual XmlElement OwnerElement
		{
			[Token(Token = "0x6000802")]
			[Address(RVA = "0x383DB0", Offset = "0x3831B0", VA = "0x10383DB0", Slot = "56")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the value of the attribute.</summary>
		/// <returns>The attribute value.</returns>
		/// <exception cref="T:System.Xml.XmlException">The XML specified when setting this property is not well-formed.</exception>
		// Token: 0x17000211 RID: 529
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000211")]
		public override string InnerXml
		{
			[Token(Token = "0x6000803")]
			[Address(RVA = "0x383F80", Offset = "0x383380", VA = "0x10383F80", Slot = "40")]
			set
			{
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save.</param>
		// Token: 0x06000804 RID: 2052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000804")]
		[Address(RVA = "0x383B20", Offset = "0x382F20", VA = "0x10383B20", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save.</param>
		// Token: 0x06000805 RID: 2053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000805")]
		[Address(RVA = "0x383AC0", Offset = "0x382EC0", VA = "0x10383AC0", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the node.</summary>
		/// <returns>The location from which the node was loaded or String.Empty if the node has no base URI. Attribute nodes have the same base URI as their owner element. If an attribute node does not have an owner element, <see langword="BaseURI" /> returns String.Empty.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000212")]
		public override string BaseURI
		{
			[Token(Token = "0x6000806")]
			[Address(RVA = "0x383CE0", Offset = "0x3830E0", VA = "0x10383CE0", Slot = "42")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "46")]
		internal override void SetParent(XmlNode node)
		{
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00004E90 File Offset: 0x00003090
		[Token(Token = "0x17000213")]
		internal override XmlSpace XmlSpace
		{
			[Token(Token = "0x6000808")]
			[Address(RVA = "0x383ED0", Offset = "0x3832D0", VA = "0x10383ED0", Slot = "52")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000214")]
		internal override string XmlLang
		{
			[Token(Token = "0x6000809")]
			[Address(RVA = "0x383E40", Offset = "0x383240", VA = "0x10383E40", Slot = "53")]
			get
			{
				return null;
			}
		}

		// Token: 0x040004D4 RID: 1236
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004D4")]
		private XmlName name;

		// Token: 0x040004D5 RID: 1237
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004D5")]
		private XmlLinkedNode lastChild;
	}
}
