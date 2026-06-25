using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents a collection of attributes that can be accessed by name or index.</summary>
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x43FB0", Offset = "0x433B0")]
	public sealed class XmlAttributeCollection : XmlNamedNodeMap, ICollection, IEnumerable
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600080A")]
		[Address(RVA = "0x3830B0", Offset = "0x3824B0", VA = "0x103830B0")]
		internal XmlAttributeCollection(XmlNode parent)
		{
		}

		/// <summary>Gets the attribute with the specified index.</summary>
		/// <param name="i">The index of the attribute. </param>
		/// <returns>The <see cref="T:System.Xml.XmlAttribute" /> at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index being passed in is out of range. </exception>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000215")]
		public XmlAttribute ItemOf
		{
			[Token(Token = "0x600080B")]
			[Address(RVA = "0x3830C0", Offset = "0x3824C0", VA = "0x103830C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the attribute with the specified name.</summary>
		/// <param name="name">The qualified name of the attribute. </param>
		/// <returns>The <see cref="T:System.Xml.XmlAttribute" /> with the specified name. If the attribute does not exist, this property returns <see langword="null" />.</returns>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000216")]
		public XmlAttribute ItemOf
		{
			[Token(Token = "0x600080C")]
			[Address(RVA = "0x383310", Offset = "0x382710", VA = "0x10383310")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the attribute with the specified local name and namespace Uniform Resource Identifier (URI).</summary>
		/// <param name="localName">The local name of the attribute. </param>
		/// <param name="namespaceURI">The namespace URI of the attribute. </param>
		/// <returns>The <see cref="T:System.Xml.XmlAttribute" /> with the specified local name and namespace URI. If the attribute does not exist, this property returns <see langword="null" />.</returns>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000217")]
		public XmlAttribute ItemOf
		{
			[Token(Token = "0x600080D")]
			[Address(RVA = "0x383200", Offset = "0x382600", VA = "0x10383200")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x600080E")]
		[Address(RVA = "0x382480", Offset = "0x381880", VA = "0x10382480")]
		internal int FindNodeOffsetNS(XmlAttribute node)
		{
			return 0;
		}

		/// <summary>Adds a <see cref="T:System.Xml.XmlNode" /> using its <see cref="P:System.Xml.XmlNode.Name" /> property </summary>
		/// <param name="node">An attribute node to store in this collection. The node will later be accessible using the name of the node. If a node with that name is already present in the collection, it is replaced by the new one; otherwise, the node is appended to the end of the collection. </param>
		/// <returns>If the <paramref name="node" /> replaces an existing node with the same name, the old node is returned; otherwise, the added node is returned.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="node" /> was created from a different <see cref="T:System.Xml.XmlDocument" /> than the one that created this collection.This <see langword="XmlAttributeCollection" /> is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="node" /> is an <see cref="T:System.Xml.XmlAttribute" /> that is already an attribute of another <see cref="T:System.Xml.XmlElement" /> object. To re-use attributes in other elements, you must clone the <see langword="XmlAttribute" /> objects you want to re-use. </exception>
		// Token: 0x0600080F RID: 2063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x382E90", Offset = "0x382290", VA = "0x10382E90", Slot = "6")]
		public override XmlNode SetNamedItem(XmlNode node)
		{
			return null;
		}

		/// <summary>Inserts the specified attribute as the last node in the collection.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlAttribute" /> to insert. </param>
		/// <returns>The <see langword="XmlAttribute" /> to append to the collection.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="node" /> was created from a document different from the one that created this collection. </exception>
		// Token: 0x06000810 RID: 2064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x382250", Offset = "0x381650", VA = "0x10382250")]
		public XmlAttribute Append(XmlAttribute node)
		{
			return null;
		}

		/// <summary>Removes the specified attribute from the collection.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlAttribute" /> to remove. </param>
		/// <returns>The node removed or <see langword="null" /> if it is not found in the collection.</returns>
		// Token: 0x06000811 RID: 2065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000811")]
		[Address(RVA = "0x382D90", Offset = "0x382190", VA = "0x10382D90")]
		public XmlAttribute Remove(XmlAttribute node)
		{
			return null;
		}

		/// <summary>Removes the attribute corresponding to the specified index from the collection.</summary>
		/// <param name="i">The index of the node to remove. The first node has index 0. </param>
		/// <returns>Returns <see langword="null" /> if there is no attribute at the specified index.</returns>
		// Token: 0x06000812 RID: 2066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000812")]
		[Address(RVA = "0x382970", Offset = "0x381D70", VA = "0x10382970")]
		public XmlAttribute RemoveAt(int i)
		{
			return null;
		}

		/// <summary>Removes all attributes from the collection.</summary>
		// Token: 0x06000813 RID: 2067 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x3828C0", Offset = "0x381CC0", VA = "0x103828C0")]
		public void RemoveAll()
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.XmlAttributeCollection.CopyTo(System.Xml.XmlAttribute[],System.Int32)" />.</summary>
		/// <param name="array">The array that is the destination of the objects copied from this collection. </param>
		/// <param name="index">The index in the array where copying begins. </param>
		// Token: 0x06000814 RID: 2068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000814")]
		[Address(RVA = "0x383030", Offset = "0x382430", VA = "0x10383030", Slot = "13")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.XmlAttributeCollection.System#Collections#ICollection#SyncRoot" />.</summary>
		/// <returns>Returns the <see cref="T:System.Object" /> that is the root of the collection.</returns>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000218")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000815")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "15")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.XmlAttributeCollection.System#Collections#ICollection#Count" />.</summary>
		/// <returns>Returns an <see langword="int" /> that contains the count of the attributes.</returns>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x17000219")]
		int ICollection.Count
		{
			[Token(Token = "0x6000816")]
			[Address(RVA = "0x3830A0", Offset = "0x3824A0", VA = "0x103830A0", Slot = "14")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x3820C0", Offset = "0x3814C0", VA = "0x103820C0", Slot = "9")]
		internal override XmlNode AddNode(XmlNode node)
		{
			return null;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000818")]
		[Address(RVA = "0x3825B0", Offset = "0x3819B0", VA = "0x103825B0", Slot = "12")]
		internal override XmlNode InsertNodeAt(int i, XmlNode node)
		{
			return null;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x382AF0", Offset = "0x381EF0", VA = "0x10382AF0", Slot = "11")]
		internal override XmlNode RemoveNodeAt(int i)
		{
			return null;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x3823E0", Offset = "0x3817E0", VA = "0x103823E0")]
		internal void Detach(XmlAttribute attr)
		{
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x382640", Offset = "0x381A40", VA = "0x10382640")]
		internal void InsertParentIntoElementIdAttrMap(XmlAttribute attr)
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081C")]
		[Address(RVA = "0x382C60", Offset = "0x382060", VA = "0x10382C60")]
		internal void RemoveParentFromElementIdAttrMap(XmlAttribute attr)
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x600081D")]
		[Address(RVA = "0x382A10", Offset = "0x381E10", VA = "0x10382A10")]
		internal int RemoveDuplicateAttribute(XmlAttribute attr)
		{
			return 0;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x3827F0", Offset = "0x381BF0", VA = "0x103827F0")]
		internal bool PrepareParentInElementIdAttrMap(string attrPrefix, string attrLocalName)
		{
			return default(bool);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x382DF0", Offset = "0x3821F0", VA = "0x10382DF0")]
		internal void ResetParentInElementIdAttrMap(string oldVal, string newVal)
		{
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x382770", Offset = "0x381B70", VA = "0x10382770")]
		internal XmlAttribute InternalAppendAttribute(XmlAttribute node)
		{
			return null;
		}
	}
}
