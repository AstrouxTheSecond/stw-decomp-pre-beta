using System;
using System.Collections;
using System.Text;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents a single node in the XML document. </summary>
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x44290", Offset = "0x43690")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x44290", Offset = "0x43690")]
	public abstract class XmlNode : ICloneable, IEnumerable
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal XmlNode()
		{
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000975")]
		[Address(RVA = "0x5BF770", Offset = "0x5BEB70", VA = "0x105BF770")]
		internal XmlNode(XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node, when overridden in a derived class.</summary>
		/// <returns>The qualified name of the node. The name returned is dependent on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node: Type Name Attribute The qualified name of the attribute. CDATA #cdata-section Comment #comment Document #document DocumentFragment #document-fragment DocumentType The document type name. Element The qualified name of the element. Entity The name of the entity. EntityReference The name of the entity referenced. Notation The notation name. ProcessingInstruction The target of the processing instruction. Text #text Whitespace #whitespace SignificantWhitespace #significant-whitespace XmlDeclaration #xml-declaration </returns>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000976 RID: 2422
		[Token(Token = "0x1700029D")]
		public abstract string Name { [Token(Token = "0x6000976")] [Address(Slot = "6")] get; }

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node: Type Value Attribute The value of the attribute. CDATASection The content of the CDATA Section. Comment The content of the comment. Document 
		///             <see langword="null" />. DocumentFragment 
		///             <see langword="null" />. DocumentType 
		///             <see langword="null" />. Element 
		///             <see langword="null" />. You can use the <see cref="P:System.Xml.XmlElement.InnerText" /> or <see cref="P:System.Xml.XmlElement.InnerXml" /> properties to access the value of the element node. Entity 
		///             <see langword="null" />. EntityReference 
		///             <see langword="null" />. Notation 
		///             <see langword="null" />. ProcessingInstruction The entire content excluding the target. Text The content of the text node. SignificantWhitespace The white space characters. White space can consist of one or more space characters, carriage returns, line feeds, or tabs. Whitespace The white space characters. White space can consist of one or more space characters, carriage returns, line feeds, or tabs. XmlDeclaration The content of the declaration (that is, everything between &lt;?xml and ?&gt;). </returns>
		/// <exception cref="T:System.ArgumentException">Setting the value of a node that is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">Setting the value of a node that is not supposed to have a value (for example, an Element node). </exception>
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700029E")]
		public virtual string Value
		{
			[Token(Token = "0x6000977")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000978")]
			[Address(RVA = "0x5C0060", Offset = "0x5BF460", VA = "0x105C0060", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets the type of the current node, when overridden in a derived class.</summary>
		/// <returns>One of the <see cref="T:System.Xml.XmlNodeType" /> values.</returns>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000979 RID: 2425
		[Token(Token = "0x1700029F")]
		public abstract XmlNodeType NodeType { [Token(Token = "0x6000979")] [Address(Slot = "9")] get; }

		/// <summary>Gets the parent of this node (for nodes that can have parents).</summary>
		/// <returns>The <see langword="XmlNode" /> that is the parent of the current node. If a node has just been created and not yet added to the tree, or if it has been removed from the tree, the parent is <see langword="null" />. For all other nodes, the value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node. The following table describes the possible return values for the <see langword="ParentNode" /> property.NodeType Return Value of ParentNode Attribute, Document, DocumentFragment, Entity, Notation Returns <see langword="null" />; these nodes do not have parents. CDATA Returns the element or entity reference containing the CDATA section. Comment Returns the element, entity reference, document type, or document containing the comment. DocumentType Returns the document node. Element Returns the parent node of the element. If the element is the root node in the tree, the parent is the document node. EntityReference Returns the element, attribute, or entity reference containing the entity reference. ProcessingInstruction Returns the document, element, document type, or entity reference containing the processing instruction. Text Returns the parent element, attribute, or entity reference containing the text node. </returns>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A0")]
		public virtual XmlNode ParentNode
		{
			[Token(Token = "0x600097A")]
			[Address(RVA = "0x5BFC10", Offset = "0x5BF010", VA = "0x105BFC10", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets all the child nodes of the node.</summary>
		/// <returns>An object that contains all the child nodes of the node.If there are no child nodes, this property returns an empty <see cref="T:System.Xml.XmlNodeList" />.</returns>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A1")]
		public virtual XmlNodeList ChildNodes
		{
			[Token(Token = "0x600097B")]
			[Address(RVA = "0x5BF8C0", Offset = "0x5BECC0", VA = "0x105BF8C0", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the node immediately preceding this node.</summary>
		/// <returns>The preceding <see langword="XmlNode" />. If there is no preceding node, <see langword="null" /> is returned.</returns>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A2")]
		public virtual XmlNode PreviousSibling
		{
			[Token(Token = "0x600097C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the node immediately following this node.</summary>
		/// <returns>The next <see langword="XmlNode" />. If there is no next node, <see langword="null" /> is returned.</returns>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A3")]
		public virtual XmlNode NextSibling
		{
			[Token(Token = "0x600097D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.XmlAttributeCollection" /> containing the attributes of this node.</summary>
		/// <returns>An <see langword="XmlAttributeCollection" /> containing the attributes of the node.If the node is of type XmlNodeType.Element, the attributes of the node are returned. Otherwise, this property returns <see langword="null" />.</returns>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A4")]
		public virtual XmlAttributeCollection Attributes
		{
			[Token(Token = "0x600097E")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlDocument" /> to which this node belongs.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlDocument" /> to which this node belongs.If the node is an <see cref="T:System.Xml.XmlDocument" /> (NodeType equals XmlNodeType.Document), this property returns <see langword="null" />.</returns>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A5")]
		public virtual XmlDocument OwnerDocument
		{
			[Token(Token = "0x600097F")]
			[Address(RVA = "0x5BFB70", Offset = "0x5BEF70", VA = "0x105BFB70", Slot = "15")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the first child of the node.</summary>
		/// <returns>The first child of the node. If there is no such node, <see langword="null" /> is returned.</returns>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A6")]
		public virtual XmlNode FirstChild
		{
			[Token(Token = "0x6000980")]
			[Address(RVA = "0x5BF910", Offset = "0x5BED10", VA = "0x105BF910", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the last child of the node.</summary>
		/// <returns>The last child of the node. If there is no such node, <see langword="null" /> is returned.</returns>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A7")]
		public virtual XmlNode LastChild
		{
			[Token(Token = "0x6000981")]
			[Address(RVA = "0x5BFB20", Offset = "0x5BEF20", VA = "0x105BFB20", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00005490 File Offset: 0x00003690
		[Token(Token = "0x170002A8")]
		internal virtual bool IsContainer
		{
			[Token(Token = "0x6000982")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002A9")]
		internal virtual XmlLinkedNode LastNode
		{
			[Token(Token = "0x6000983")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000984")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000054A8 File Offset: 0x000036A8
		[Token(Token = "0x6000985")]
		[Address(RVA = "0x5BDE20", Offset = "0x5BD220", VA = "0x105BDE20")]
		internal bool AncestorNode(XmlNode node)
		{
			return default(bool);
		}

		/// <summary>Inserts the specified node immediately before the specified reference node.</summary>
		/// <param name="newChild">The <see langword="XmlNode" /> to insert. </param>
		/// <param name="refChild">The <see langword="XmlNode" /> that is the reference node. The <paramref name="newChild" /> is placed before this node. </param>
		/// <returns>The node being inserted.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node. </exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.The <paramref name="refChild" /> is not a child of this node.This node is read-only. </exception>
		// Token: 0x06000986 RID: 2438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x5BECC0", Offset = "0x5BE0C0", VA = "0x105BECC0", Slot = "21")]
		public virtual XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		/// <summary>Inserts the specified node immediately after the specified reference node.</summary>
		/// <param name="newChild">The <see langword="XmlNode" /> to insert. </param>
		/// <param name="refChild">The <see langword="XmlNode" /> that is the reference node. The <paramref name="newNode" /> is placed after the <paramref name="refNode" />. </param>
		/// <returns>The node being inserted.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node. </exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.The <paramref name="refChild" /> is not a child of this node.This node is read-only. </exception>
		// Token: 0x06000987 RID: 2439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000987")]
		[Address(RVA = "0x5BE810", Offset = "0x5BDC10", VA = "0x105BE810", Slot = "22")]
		public virtual XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		/// <summary>Removes specified child node.</summary>
		/// <param name="oldChild">The node being removed. </param>
		/// <returns>The node removed.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="oldChild" /> is not a child of this node. Or this node is read-only. </exception>
		// Token: 0x06000988 RID: 2440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000988")]
		[Address(RVA = "0x5BF260", Offset = "0x5BE660", VA = "0x105BF260", Slot = "23")]
		public virtual XmlNode RemoveChild(XmlNode oldChild)
		{
			return null;
		}

		/// <summary>Adds the specified node to the beginning of the list of child nodes for this node.</summary>
		/// <param name="newChild">The node to add. All the contents of the node to be added are moved into the specified location.</param>
		/// <returns>The node added.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node. </exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.This node is read-only. </exception>
		// Token: 0x06000989 RID: 2441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x5BF1B0", Offset = "0x5BE5B0", VA = "0x105BF1B0", Slot = "24")]
		public virtual XmlNode PrependChild(XmlNode newChild)
		{
			return null;
		}

		/// <summary>Adds the specified node to the end of the list of child nodes, of this node.</summary>
		/// <param name="newChild">The node to add. All the contents of the node to be added are moved into the specified location. </param>
		/// <returns>The node added.</returns>
		/// <exception cref="T:System.InvalidOperationException">This node is of a type that does not allow child nodes of the type of the <paramref name="newChild" /> node.The <paramref name="newChild" /> is an ancestor of this node. </exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="newChild" /> was created from a different document than the one that created this node.This node is read-only. </exception>
		// Token: 0x0600098A RID: 2442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098A")]
		[Address(RVA = "0x5BE0E0", Offset = "0x5BD4E0", VA = "0x105BE0E0", Slot = "25")]
		public virtual XmlNode AppendChild(XmlNode newChild)
		{
			return null;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x5BDE70", Offset = "0x5BD270", VA = "0x105BDE70", Slot = "26")]
		internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			return null;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000054C0 File Offset: 0x000036C0
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "27")]
		internal virtual bool IsValidChildType(XmlNodeType type)
		{
			return default(bool);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000054D8 File Offset: 0x000036D8
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "28")]
		internal virtual bool CanInsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return default(bool);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000054F0 File Offset: 0x000036F0
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "29")]
		internal virtual bool CanInsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return default(bool);
		}

		/// <summary>Gets a value indicating whether this node has any child nodes.</summary>
		/// <returns>
		///     <see langword="true" /> if the node has child nodes; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00005508 File Offset: 0x00003708
		[Token(Token = "0x170002AA")]
		public virtual bool HasChildNodes
		{
			[Token(Token = "0x600098F")]
			[Address(RVA = "0x5BF940", Offset = "0x5BED40", VA = "0x105BF940", Slot = "30")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Creates a duplicate of the node, when overridden in a derived class.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. </param>
		/// <returns>The cloned node.</returns>
		/// <exception cref="T:System.InvalidOperationException">Calling this method on a node type that cannot be cloned. </exception>
		// Token: 0x06000990 RID: 2448
		[Token(Token = "0x6000990")]
		[Address(Slot = "31")]
		public abstract XmlNode CloneNode(bool deep);

		// Token: 0x06000991 RID: 2449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000991")]
		[Address(RVA = "0x5BE540", Offset = "0x5BD940", VA = "0x105BE540", Slot = "32")]
		internal virtual void CopyChildren(XmlDocument doc, XmlNode container, bool deep)
		{
		}

		/// <summary>Gets the namespace URI of this node.</summary>
		/// <returns>The namespace URI of this node. If there is no namespace URI, this property returns String.Empty.</returns>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002AB")]
		public virtual string NamespaceURI
		{
			[Token(Token = "0x6000992")]
			[Address(RVA = "0x5BFB40", Offset = "0x5BEF40", VA = "0x105BFB40", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the namespace prefix of this node.</summary>
		/// <returns>The namespace prefix of this node. For example, <see langword="Prefix" /> is bk for the element &lt;bk:book&gt;. If there is no prefix, this property returns String.Empty.</returns>
		/// <exception cref="T:System.ArgumentException">This node is read-only. </exception>
		/// <exception cref="T:System.Xml.XmlException">The specified prefix contains an invalid character.The specified prefix is malformed.The specified prefix is "xml" and the namespaceURI of this node is different from "http://www.w3.org/XML/1998/namespace".This node is an attribute and the specified prefix is "xmlns" and the namespaceURI of this node is different from "http://www.w3.org/2000/xmlns/ ".This node is an attribute and the qualifiedName of this node is "xmlns". </exception>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002AC")]
		public virtual string Prefix
		{
			[Token(Token = "0x6000993")]
			[Address(RVA = "0x5BFCD0", Offset = "0x5BF0D0", VA = "0x105BFCD0", Slot = "34")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000994")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "35")]
			set
			{
			}
		}

		/// <summary>Gets the local name of the node, when overridden in a derived class.</summary>
		/// <returns>The name of the node with the prefix removed. For example, <see langword="LocalName" /> is book for the element &lt;bk:book&gt;.The name returned is dependent on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node: Type Name Attribute The local name of the attribute. CDATA #cdata-section Comment #comment Document #document DocumentFragment #document-fragment DocumentType The document type name. Element The local name of the element. Entity The name of the entity. EntityReference The name of the entity referenced. Notation The notation name. ProcessingInstruction The target of the processing instruction. Text #text Whitespace #whitespace SignificantWhitespace #significant-whitespace XmlDeclaration #xml-declaration </returns>
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000995 RID: 2453
		[Token(Token = "0x170002AD")]
		public abstract string LocalName { [Token(Token = "0x6000995")] [Address(Slot = "36")] get; }

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.</returns>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x00005520 File Offset: 0x00003720
		[Token(Token = "0x170002AE")]
		public virtual bool IsReadOnly
		{
			[Token(Token = "0x6000996")]
			[Address(RVA = "0x5BFA60", Offset = "0x5BEE60", VA = "0x105BFA60", Slot = "37")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00005538 File Offset: 0x00003738
		[Token(Token = "0x6000997")]
		[Address(RVA = "0x5BE770", Offset = "0x5BDB70", VA = "0x105BE770")]
		internal static bool HasReadOnlyParent(XmlNode n)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.XmlNode.Clone" />.</summary>
		/// <returns>A copy of the node from which it is called.</returns>
		// Token: 0x06000998 RID: 2456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000998")]
		[Address(RVA = "0x5BF720", Offset = "0x5BEB20", VA = "0x105BF720", Slot = "4")]
		object ICloneable.Clone()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.XmlNode.GetEnumerator" />.</summary>
		/// <returns>Returns an enumerator for the collection.</returns>
		// Token: 0x06000999 RID: 2457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000999")]
		[Address(RVA = "0x5BF6D0", Offset = "0x5BEAD0", VA = "0x105BF6D0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Get an enumerator that iterates through the child nodes in the current node.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the child nodes in the current node.</returns>
		// Token: 0x0600099A RID: 2458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x5BE630", Offset = "0x5BDA30", VA = "0x105BE630")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x5BE010", Offset = "0x5BD410", VA = "0x105BE010")]
		private void AppendChildText(StringBuilder builder)
		{
		}

		/// <summary>Gets or sets the concatenated values of the node and all its child nodes.</summary>
		/// <returns>The concatenated values of the node and all its child nodes.</returns>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002AF")]
		public virtual string InnerText
		{
			[Token(Token = "0x600099C")]
			[Address(RVA = "0x5BF970", Offset = "0x5BED70", VA = "0x105BF970", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x600099D")]
			[Address(RVA = "0x5BFF30", Offset = "0x5BF330", VA = "0x105BFF30", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Gets or sets the markup representing only the child nodes of this node.</summary>
		/// <returns>The markup of the child nodes of this node.
		///       <see langword="InnerXml" /> does not return default attributes.</returns>
		/// <exception cref="T:System.InvalidOperationException">Setting this property on a node that cannot have child nodes. </exception>
		/// <exception cref="T:System.Xml.XmlException">The XML specified when setting this property is not well-formed. </exception>
		// Token: 0x170002B0 RID: 688
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002B0")]
		public virtual string InnerXml
		{
			[Token(Token = "0x600099E")]
			[Address(RVA = "0x5C0000", Offset = "0x5BF400", VA = "0x105C0000", Slot = "40")]
			set
			{
			}
		}

		/// <summary>Gets the post schema validation infoset that has been assigned to this node as a result of schema validation.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.IXmlSchemaInfo" /> object containing the post schema validation infoset of this node.</returns>
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B1")]
		public virtual IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x600099F")]
			[Address(RVA = "0x5BFD00", Offset = "0x5BF100", VA = "0x105BFD00", Slot = "41")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the base URI of the current node.</summary>
		/// <returns>The location from which the node was loaded or String.Empty if the node has no base URI.</returns>
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B2")]
		public virtual string BaseURI
		{
			[Token(Token = "0x60009A0")]
			[Address(RVA = "0x5BF7F0", Offset = "0x5BEBF0", VA = "0x105BF7F0", Slot = "42")]
			get
			{
				return null;
			}
		}

		/// <summary>Saves the current node to the specified <see cref="T:System.Xml.XmlWriter" />, when overridden in a derived class.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060009A1 RID: 2465
		[Token(Token = "0x60009A1")]
		[Address(Slot = "43")]
		public abstract void WriteTo(XmlWriter w);

		/// <summary>Saves all the child nodes of the node to the specified <see cref="T:System.Xml.XmlWriter" />, when overridden in a derived class.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060009A2 RID: 2466
		[Token(Token = "0x60009A2")]
		[Address(Slot = "44")]
		public abstract void WriteContentTo(XmlWriter w);

		/// <summary>Removes all the child nodes and/or attributes of the current node.</summary>
		// Token: 0x060009A3 RID: 2467 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x5BF1F0", Offset = "0x5BE5F0", VA = "0x105BF1F0", Slot = "45")]
		public virtual void RemoveAll()
		{
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x5BF610", Offset = "0x5BEA10", VA = "0x105BF610", Slot = "46")]
		internal virtual void SetParent(XmlNode node)
		{
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "47")]
		internal virtual void SetParentForLoad(XmlNode node)
		{
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0x5BF640", Offset = "0x5BEA40", VA = "0x105BF640")]
		internal static void SplitName(string name, out string prefix, out string localName)
		{
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0x5BE5C0", Offset = "0x5BD9C0", VA = "0x105BE5C0", Slot = "48")]
		internal virtual XmlNode FindChild(XmlNodeType type)
		{
			return null;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A8")]
		[Address(RVA = "0x5BE680", Offset = "0x5BDA80", VA = "0x105BE680", Slot = "49")]
		internal virtual XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
		{
			return null;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A9")]
		[Address(RVA = "0x5BE4F0", Offset = "0x5BD8F0", VA = "0x105BE4F0", Slot = "50")]
		internal virtual void BeforeEvent(XmlNodeChangedEventArgs args)
		{
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009AA")]
		[Address(RVA = "0x5BDDD0", Offset = "0x5BD1D0", VA = "0x105BDDD0", Slot = "51")]
		internal virtual void AfterEvent(XmlNodeChangedEventArgs args)
		{
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00005550 File Offset: 0x00003750
		[Token(Token = "0x170002B3")]
		internal virtual XmlSpace XmlSpace
		{
			[Token(Token = "0x60009AB")]
			[Address(RVA = "0x5BFE10", Offset = "0x5BF210", VA = "0x105BFE10", Slot = "52")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B4")]
		internal virtual string XmlLang
		{
			[Token(Token = "0x60009AC")]
			[Address(RVA = "0x5BFD50", Offset = "0x5BF150", VA = "0x105BFD50", Slot = "53")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00005568 File Offset: 0x00003768
		[Token(Token = "0x170002B5")]
		internal virtual bool IsText
		{
			[Token(Token = "0x60009AD")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "54")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x5BF190", Offset = "0x5BE590", VA = "0x105BF190")]
		internal static void NestTextNodes(XmlNode prevNode, XmlNode nextNode)
		{
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x5BF740", Offset = "0x5BEB40", VA = "0x105BF740")]
		internal static void UnnestTextNodes(XmlNode prevNode, XmlNode nextNode)
		{
		}

		// Token: 0x04000539 RID: 1337
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000539")]
		internal XmlNode parentNode;
	}
}
