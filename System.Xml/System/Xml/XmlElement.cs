using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an element.</summary>
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	public class XmlElement : XmlLinkedNode
	{
		// Token: 0x060008CE RID: 2254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CE")]
		[Address(RVA = "0x5AEFD0", Offset = "0x5AE3D0", VA = "0x105AEFD0")]
		internal XmlElement(XmlName name, bool empty, XmlDocument doc)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlElement" /> class.</summary>
		/// <param name="prefix">The namespace prefix; see the <see cref="P:System.Xml.XmlElement.Prefix" /> property.</param>
		/// <param name="localName">The local name; see the <see cref="P:System.Xml.XmlElement.LocalName" /> property.</param>
		/// <param name="namespaceURI">The namespace URI; see the <see cref="P:System.Xml.XmlElement.NamespaceURI" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x060008CF RID: 2255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CF")]
		[Address(RVA = "0x5AEEB0", Offset = "0x5AE2B0", VA = "0x105AEEB0")]
		protected internal XmlElement(string prefix, string localName, string namespaceURI, XmlDocument doc)
		{
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700025E")]
		internal XmlName XmlName
		{
			[Token(Token = "0x60008D0")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008D1")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself (and its attributes if the node is an <see langword="XmlElement" />). </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060008D2 RID: 2258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x5AE160", Offset = "0x5AD560", VA = "0x105AE160", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>The qualified name of the node. For <see langword="XmlElement" /> nodes, this is the tag name of the element.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025F")]
		public override string Name
		{
			[Token(Token = "0x60008D3")]
			[Address(RVA = "0x5AF2D0", Offset = "0x5AE6D0", VA = "0x105AF2D0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the current node.</summary>
		/// <returns>The name of the current node with the prefix removed. For example, <see langword="LocalName" /> is book for the element &lt;bk:book&gt;.</returns>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000260")]
		public override string LocalName
		{
			[Token(Token = "0x60008D4")]
			[Address(RVA = "0x5AF2B0", Offset = "0x5AE6B0", VA = "0x105AF2B0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the namespace URI of this node.</summary>
		/// <returns>The namespace URI of this node. If there is no namespace URI, this property returns String.Empty.</returns>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000261")]
		public override string NamespaceURI
		{
			[Token(Token = "0x60008D5")]
			[Address(RVA = "0x5AF300", Offset = "0x5AE700", VA = "0x105AF300", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the namespace prefix of this node.</summary>
		/// <returns>The namespace prefix of this node. If there is no prefix, this property returns String.Empty.</returns>
		/// <exception cref="T:System.ArgumentException">This node is read-only </exception>
		/// <exception cref="T:System.Xml.XmlException">The specified prefix contains an invalid character.The specified prefix is malformed.The namespaceURI of this node is <see langword="null" />.The specified prefix is "xml" and the namespaceURI of this node is different from http://www.w3.org/XML/1998/namespace. </exception>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000262")]
		public override string Prefix
		{
			[Token(Token = "0x60008D6")]
			[Address(RVA = "0x297C20", Offset = "0x297020", VA = "0x10297C20", Slot = "34")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008D7")]
			[Address(RVA = "0x5AF520", Offset = "0x5AE920", VA = "0x105AF520", Slot = "35")]
			set
			{
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type. For <see langword="XmlElement" /> nodes, this value is XmlNodeType.Element.</returns>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x000051D8 File Offset: 0x000033D8
		[Token(Token = "0x17000263")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x60008D8")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the parent of this node (for nodes that can have parents).</summary>
		/// <returns>The <see langword="XmlNode" /> that is the parent of the current node. If a node has just been created and not yet added to the tree, or if it has been removed from the tree, the parent is <see langword="null" />. For all other nodes, the value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node. The following table describes the possible return values for the <see langword="ParentNode" /> property.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000264")]
		public override XmlNode ParentNode
		{
			[Token(Token = "0x60008D9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlDocument" /> to which this node belongs.</summary>
		/// <returns>The <see langword="XmlDocument" /> to which this element belongs.</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000265")]
		public override XmlDocument OwnerDocument
		{
			[Token(Token = "0x60008DA")]
			[Address(RVA = "0x5AF360", Offset = "0x5AE760", VA = "0x105AF360", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x000051F0 File Offset: 0x000033F0
		[Token(Token = "0x17000266")]
		internal override bool IsContainer
		{
			[Token(Token = "0x60008DB")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x5AE020", Offset = "0x5AD420", VA = "0x105AE020", Slot = "26")]
		internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			return null;
		}

		/// <summary>Gets or sets the tag format of the element.</summary>
		/// <returns>Returns <see langword="true" /> if the element is to be serialized in the short tag format "&lt;item/&gt;"; <see langword="false" /> for the long format "&lt;item&gt;&lt;/item&gt;".When setting this property, if set to <see langword="true" />, the children of the element are removed and the element is serialized in the short tag format. If set to <see langword="false" />, the value of the property is changed (regardless of whether or not the element has content); if the element is empty, it is serialized in the long format.This property is a Microsoft extension to the Document Object Model (DOM).</returns>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00005208 File Offset: 0x00003408
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000267")]
		public bool IsEmpty
		{
			[Token(Token = "0x60008DD")]
			[Address(RVA = "0x5AF280", Offset = "0x5AE680", VA = "0x105AF280")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60008DE")]
			[Address(RVA = "0x5AF4E0", Offset = "0x5AE8E0", VA = "0x105AF4E0")]
			set
			{
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000268")]
		internal override XmlLinkedNode LastNode
		{
			[Token(Token = "0x60008DF")]
			[Address(RVA = "0x5AF290", Offset = "0x5AE690", VA = "0x105AF290", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008E0")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00005220 File Offset: 0x00003420
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0x5AE6E0", Offset = "0x5ADAE0", VA = "0x105AE6E0", Slot = "27")]
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return default(bool);
		}

		/// <summary>Gets an <see cref="T:System.Xml.XmlAttributeCollection" /> containing the list of attributes for this node.</summary>
		/// <returns>
		///     <see cref="T:System.Xml.XmlAttributeCollection" /> containing the list of attributes for this node.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000269")]
		public override XmlAttributeCollection Attributes
		{
			[Token(Token = "0x60008E2")]
			[Address(RVA = "0x5AF110", Offset = "0x5AE510", VA = "0x105AF110", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see langword="boolean" /> value indicating whether the current node has any attributes.</summary>
		/// <returns>
		///     <see langword="true" /> if the current node has attributes; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00005238 File Offset: 0x00003438
		[Token(Token = "0x1700026A")]
		public virtual bool HasAttributes
		{
			[Token(Token = "0x60008E3")]
			[Address(RVA = "0x5AF240", Offset = "0x5AE640", VA = "0x105AF240", Slot = "55")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns the value for the attribute with the specified name.</summary>
		/// <param name="name">The name of the attribute to retrieve. This is a qualified name. It is matched against the <see langword="Name" /> property of the matching node. </param>
		/// <returns>The value of the specified attribute. An empty string is returned if a matching attribute is not found or if the attribute does not have a specified or default value.</returns>
		// Token: 0x060008E4 RID: 2276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x5AE5D0", Offset = "0x5AD9D0", VA = "0x105AE5D0", Slot = "56")]
		public virtual string GetAttribute(string name)
		{
			return null;
		}

		/// <summary>Sets the value of the attribute with the specified name.</summary>
		/// <param name="name">The name of the attribute to create or alter. This is a qualified name. If the name contains a colon it is parsed into prefix and local name components. </param>
		/// <param name="value">The value to set for the attribute. </param>
		/// <exception cref="T:System.Xml.XmlException">The specified name contains an invalid character. </exception>
		/// <exception cref="T:System.ArgumentException">The node is read-only. </exception>
		// Token: 0x060008E5 RID: 2277 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x5AEA40", Offset = "0x5ADE40", VA = "0x105AEA40", Slot = "57")]
		public virtual void SetAttribute(string name, string value)
		{
		}

		/// <summary>Returns the <see langword="XmlAttribute" /> with the specified name.</summary>
		/// <param name="name">The name of the attribute to retrieve. This is a qualified name. It is matched against the <see langword="Name" /> property of the matching node. </param>
		/// <returns>The specified <see langword="XmlAttribute" /> or <see langword="null" /> if a matching attribute was not found.</returns>
		// Token: 0x060008E6 RID: 2278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x5AE570", Offset = "0x5AD970", VA = "0x105AE570", Slot = "58")]
		public virtual XmlAttribute GetAttributeNode(string name)
		{
			return null;
		}

		/// <summary>Adds the specified <see cref="T:System.Xml.XmlAttribute" />.</summary>
		/// <param name="newAttr">The <see langword="XmlAttribute" /> node to add to the attribute collection for this element. </param>
		/// <returns>If the attribute replaces an existing attribute with the same name, the old <see langword="XmlAttribute" /> is returned; otherwise, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newAttr" /> was created from a different document than the one that created this node. Or this node is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="newAttr" /> is already an attribute of another <see langword="XmlElement" /> object. You must explicitly clone <see langword="XmlAttribute" /> nodes to re-use them in other <see langword="XmlElement" /> objects. </exception>
		// Token: 0x060008E7 RID: 2279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x5AE860", Offset = "0x5ADC60", VA = "0x105AE860", Slot = "59")]
		public virtual XmlAttribute SetAttributeNode(XmlAttribute newAttr)
		{
			return null;
		}

		/// <summary>Returns the value for the attribute with the specified local name and namespace URI.</summary>
		/// <param name="localName">The local name of the attribute to retrieve. </param>
		/// <param name="namespaceURI">The namespace URI of the attribute to retrieve. </param>
		/// <returns>The value of the specified attribute. An empty string is returned if a matching attribute is not found or if the attribute does not have a specified or default value.</returns>
		// Token: 0x060008E8 RID: 2280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E8")]
		[Address(RVA = "0x5AE640", Offset = "0x5ADA40", VA = "0x105AE640", Slot = "60")]
		public virtual string GetAttribute(string localName, string namespaceURI)
		{
			return null;
		}

		/// <summary>Sets the value of the attribute with the specified local name and namespace URI.</summary>
		/// <param name="localName">The local name of the attribute. </param>
		/// <param name="namespaceURI">The namespace URI of the attribute. </param>
		/// <param name="value">The value to set for the attribute. </param>
		/// <returns>The attribute value.</returns>
		// Token: 0x060008E9 RID: 2281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E9")]
		[Address(RVA = "0x5AE950", Offset = "0x5ADD50", VA = "0x105AE950", Slot = "61")]
		public virtual string SetAttribute(string localName, string namespaceURI, string value)
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.Xml.XmlAttribute" /> with the specified local name and namespace URI.</summary>
		/// <param name="localName">The local name of the attribute. </param>
		/// <param name="namespaceURI">The namespace URI of the attribute. </param>
		/// <returns>The specified <see langword="XmlAttribute" /> or <see langword="null" /> if a matching attribute was not found.</returns>
		// Token: 0x060008EA RID: 2282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008EA")]
		[Address(RVA = "0x5AE510", Offset = "0x5AD910", VA = "0x105AE510", Slot = "62")]
		public virtual XmlAttribute GetAttributeNode(string localName, string namespaceURI)
		{
			return null;
		}

		/// <summary>Adds the specified <see cref="T:System.Xml.XmlAttribute" />.</summary>
		/// <param name="localName">The local name of the attribute. </param>
		/// <param name="namespaceURI">The namespace URI of the attribute. </param>
		/// <returns>The <see langword="XmlAttribute" /> to add.</returns>
		// Token: 0x060008EB RID: 2283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008EB")]
		[Address(RVA = "0x5AE7A0", Offset = "0x5ADBA0", VA = "0x105AE7A0", Slot = "63")]
		public virtual XmlAttribute SetAttributeNode(string localName, string namespaceURI)
		{
			return null;
		}

		/// <summary>Determines whether the current node has an attribute with the specified name.</summary>
		/// <param name="name">The name of the attribute to find. This is a qualified name. It is matched against the <see langword="Name" /> property of the matching node. </param>
		/// <returns>
		///     <see langword="true" /> if the current node has the specified attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008EC RID: 2284 RVA: 0x00005250 File Offset: 0x00003450
		[Token(Token = "0x60008EC")]
		[Address(RVA = "0x5AE6B0", Offset = "0x5ADAB0", VA = "0x105AE6B0", Slot = "64")]
		public virtual bool HasAttribute(string name)
		{
			return default(bool);
		}

		/// <summary>Saves the current node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060008ED RID: 2285 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008ED")]
		[Address(RVA = "0x5AEDC0", Offset = "0x5AE1C0", VA = "0x105AEDC0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008EE")]
		[Address(RVA = "0x5AEAF0", Offset = "0x5ADEF0", VA = "0x105AEAF0")]
		private static void WriteElementTo(XmlWriter writer, XmlElement e)
		{
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008EF")]
		[Address(RVA = "0x5AECD0", Offset = "0x5AE0D0", VA = "0x105AECD0")]
		private void WriteStartElement(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060008F0 RID: 2288 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F0")]
		[Address(RVA = "0x383AC0", Offset = "0x382EC0", VA = "0x10383AC0", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Removes all specified attributes from the element. Default attributes are not removed.</summary>
		// Token: 0x060008F1 RID: 2289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F1")]
		[Address(RVA = "0x5AE720", Offset = "0x5ADB20", VA = "0x105AE720", Slot = "65")]
		public virtual void RemoveAllAttributes()
		{
		}

		/// <summary>Removes all specified attributes and children of the current node. Default attributes are not removed.</summary>
		// Token: 0x060008F2 RID: 2290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F2")]
		[Address(RVA = "0x5AE770", Offset = "0x5ADB70", VA = "0x105AE770", Slot = "45")]
		public override void RemoveAll()
		{
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F3")]
		[Address(RVA = "0x5AE760", Offset = "0x5ADB60", VA = "0x105AE760")]
		internal void RemoveAllChildren()
		{
		}

		/// <summary>Gets the post schema validation infoset that has been assigned to this node as a result of schema validation.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.IXmlSchemaInfo" /> object containing the post schema validation infoset of this node.</returns>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700026B")]
		public override IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x60008F4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "41")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the markup representing just the children of this node.</summary>
		/// <returns>The markup of the children of this node.</returns>
		/// <exception cref="T:System.Xml.XmlException">The XML specified when setting this property is not well-formed. </exception>
		// Token: 0x1700026C RID: 620
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026C")]
		public override string InnerXml
		{
			[Token(Token = "0x60008F5")]
			[Address(RVA = "0x5AF430", Offset = "0x5AE830", VA = "0x105AF430", Slot = "40")]
			set
			{
			}
		}

		/// <summary>Gets or sets the concatenated values of the node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026D")]
		public override string InnerText
		{
			[Token(Token = "0x60008F6")]
			[Address(RVA = "0x5AF270", Offset = "0x5AE670", VA = "0x105AF270", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008F7")]
			[Address(RVA = "0x5AF380", Offset = "0x5AE780", VA = "0x105AF380", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlNode" /> immediately following this element.</summary>
		/// <returns>The <see langword="XmlNode" /> immediately following this element.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700026E")]
		public override XmlNode NextSibling
		{
			[Token(Token = "0x60008F8")]
			[Address(RVA = "0x5AF320", Offset = "0x5AE720", VA = "0x105AF320", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F9")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "46")]
		internal override void SetParent(XmlNode node)
		{
		}

		// Token: 0x04000513 RID: 1299
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000513")]
		private XmlName name;

		// Token: 0x04000514 RID: 1300
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000514")]
		private XmlAttributeCollection attributes;

		// Token: 0x04000515 RID: 1301
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000515")]
		private XmlLinkedNode lastChild;
	}
}
