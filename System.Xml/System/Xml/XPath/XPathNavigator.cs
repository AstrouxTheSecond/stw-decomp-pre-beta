using System;
using System.Collections.Generic;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml.XPath
{
	/// <summary>Provides a cursor model for navigating and editing XML data.</summary>
	// Token: 0x02000103 RID: 259
	[Token(Token = "0x2000103")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x45E90", Offset = "0x45290")]
	public abstract class XPathNavigator : XPathItem, ICloneable, IXmlNamespaceResolver
	{
		/// <summary>Gets the text value of the current node.</summary>
		/// <returns>A <see langword="string" /> that contains the text value of the current node.</returns>
		// Token: 0x06000C45 RID: 3141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0x37F3E0", Offset = "0x37E7E0", VA = "0x1037F3E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaType" /> information for the current node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object; default is <see langword="null" />.</returns>
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000336")]
		public override XmlSchemaType XmlType
		{
			[Token(Token = "0x6000C46")]
			[Address(RVA = "0x380150", Offset = "0x37F550", VA = "0x10380150", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the current node as a boxed object of the most appropriate .NET Framework type.</summary>
		/// <returns>The current node as a boxed object of the most appropriate .NET Framework type.</returns>
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000337")]
		public override object TypedValue
		{
			[Token(Token = "0x6000C47")]
			[Address(RVA = "0x37F6B0", Offset = "0x37EAB0", VA = "0x1037F6B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the .NET Framework <see cref="T:System.Type" /> of the current node.</summary>
		/// <returns>The .NET Framework <see cref="T:System.Type" /> of the current node. The default value is <see cref="T:System.String" />.</returns>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000338")]
		public override Type ValueType
		{
			[Token(Token = "0x6000C48")]
			[Address(RVA = "0x380080", Offset = "0x37F480", VA = "0x10380080", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the current node's value as a <see cref="T:System.Boolean" />.</summary>
		/// <returns>The current node's value as a <see cref="T:System.Boolean" />.</returns>
		/// <exception cref="T:System.FormatException">The current node's string value cannot be converted to a <see cref="T:System.Boolean" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Boolean" /> is not valid.</exception>
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x000068E8 File Offset: 0x00004AE8
		[Token(Token = "0x17000339")]
		public override bool ValueAsBoolean
		{
			[Token(Token = "0x6000C49")]
			[Address(RVA = "0x37F860", Offset = "0x37EC60", VA = "0x1037F860", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the current node's value as a <see cref="T:System.DateTime" />.</summary>
		/// <returns>The current node's value as a <see cref="T:System.DateTime" />.</returns>
		/// <exception cref="T:System.FormatException">The current node's string value cannot be converted to a <see cref="T:System.DateTime" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.DateTime" /> is not valid.</exception>
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00006900 File Offset: 0x00004B00
		[Token(Token = "0x1700033A")]
		public override DateTime ValueAsDateTime
		{
			[Token(Token = "0x6000C4A")]
			[Address(RVA = "0x37FA00", Offset = "0x37EE00", VA = "0x1037FA00", Slot = "9")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the current node's value as a <see cref="T:System.Double" />.</summary>
		/// <returns>The current node's value as a <see cref="T:System.Double" />.</returns>
		/// <exception cref="T:System.FormatException">The current node's string value cannot be converted to a <see cref="T:System.Double" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Double" /> is not valid.</exception>
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00006918 File Offset: 0x00004B18
		[Token(Token = "0x1700033B")]
		public override double ValueAsDouble
		{
			[Token(Token = "0x6000C4B")]
			[Address(RVA = "0x37FBA0", Offset = "0x37EFA0", VA = "0x1037FBA0", Slot = "10")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the current node's value as an <see cref="T:System.Int32" />.</summary>
		/// <returns>The current node's value as an <see cref="T:System.Int32" />.</returns>
		/// <exception cref="T:System.FormatException">The current node's string value cannot be converted to a <see cref="T:System.Int32" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Int32" /> is not valid.</exception>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00006930 File Offset: 0x00004B30
		[Token(Token = "0x1700033C")]
		public override int ValueAsInt
		{
			[Token(Token = "0x6000C4C")]
			[Address(RVA = "0x37FD40", Offset = "0x37F140", VA = "0x1037FD40", Slot = "11")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the current node's value as an <see cref="T:System.Int64" />.</summary>
		/// <returns>The current node's value as an <see cref="T:System.Int64" />.</returns>
		/// <exception cref="T:System.FormatException">The current node's string value cannot be converted to a <see cref="T:System.Int64" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast to <see cref="T:System.Int64" /> is not valid.</exception>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00006948 File Offset: 0x00004B48
		[Token(Token = "0x1700033D")]
		public override long ValueAsLong
		{
			[Token(Token = "0x6000C4D")]
			[Address(RVA = "0x37FEE0", Offset = "0x37F2E0", VA = "0x1037FEE0", Slot = "12")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the current node's value as the <see cref="T:System.Type" /> specified, using the <see cref="T:System.Xml.IXmlNamespaceResolver" /> object specified to resolve namespace prefixes.</summary>
		/// <param name="returnType">The <see cref="T:System.Type" /> to return the current node's value as.</param>
		/// <param name="nsResolver">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object used to resolve namespace prefixes.</param>
		/// <returns>The value of the current node as the <see cref="T:System.Type" /> requested.</returns>
		/// <exception cref="T:System.FormatException">The current node's value is not in the correct format for the target type.</exception>
		/// <exception cref="T:System.InvalidCastException">The attempted cast is not valid.</exception>
		// Token: 0x06000C4E RID: 3150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C4E")]
		[Address(RVA = "0x37F400", Offset = "0x37E800", VA = "0x1037F400", Slot = "14")]
		public override object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		/// <summary>Creates a new copy of the <see cref="T:System.Xml.XPath.XPathNavigator" /> object.</summary>
		/// <returns>A new copy of the <see cref="T:System.Xml.XPath.XPathNavigator" /> object.</returns>
		// Token: 0x06000C4F RID: 3151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x37F3C0", Offset = "0x37E7C0", VA = "0x1037F3C0", Slot = "15")]
		object ICloneable.Clone()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Xml.XmlNameTable" /> of the <see cref="T:System.Xml.XPath.XPathNavigator" />.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNameTable" /> object enabling you to get the atomized version of a <see cref="T:System.String" /> within the XML document.</returns>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000C50 RID: 3152
		[Token(Token = "0x1700033E")]
		public abstract XmlNameTable NameTable { [Token(Token = "0x6000C50")] [Address(Slot = "19")] get; }

		/// <summary>Gets the namespace URI for the specified prefix.</summary>
		/// <param name="prefix">The prefix whose namespace URI you want to resolve. To match the default namespace, pass <see cref="F:System.String.Empty" />.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the namespace URI assigned to the namespace prefix specified; <see langword="null" /> if no namespace URI is assigned to the prefix specified. The <see cref="T:System.String" /> returned is atomized.</returns>
		// Token: 0x06000C51 RID: 3153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x37F050", Offset = "0x37E450", VA = "0x1037F050", Slot = "20")]
		public virtual string LookupNamespace(string prefix)
		{
			return null;
		}

		/// <summary>Gets the prefix declared for the specified namespace URI.</summary>
		/// <param name="namespaceURI">The namespace URI to resolve for the prefix.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the namespace prefix assigned to the namespace URI specified; otherwise, <see cref="F:System.String.Empty" /> if no prefix is assigned to the namespace URI specified. The <see cref="T:System.String" /> returned is atomized.</returns>
		// Token: 0x06000C52 RID: 3154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C52")]
		[Address(RVA = "0x37F190", Offset = "0x37E590", VA = "0x1037F190", Slot = "21")]
		public virtual string LookupPrefix(string namespaceURI)
		{
			return null;
		}

		/// <summary>Returns the in-scope namespaces of the current node.</summary>
		/// <param name="scope">An <see cref="T:System.Xml.XmlNamespaceScope" /> value specifying the namespaces to return.</param>
		/// <returns>An <see cref="T:System.Collections.Generic.IDictionary`2" /> collection of namespace names keyed by prefix.</returns>
		// Token: 0x06000C53 RID: 3155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0x37EE90", Offset = "0x37E290", VA = "0x1037EE90", Slot = "22")]
		public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, creates a new <see cref="T:System.Xml.XPath.XPathNavigator" /> positioned at the same node as this <see cref="T:System.Xml.XPath.XPathNavigator" />.</summary>
		/// <returns>A new <see cref="T:System.Xml.XPath.XPathNavigator" /> positioned at the same node as this <see cref="T:System.Xml.XPath.XPathNavigator" />.</returns>
		// Token: 0x06000C54 RID: 3156
		[Token(Token = "0x6000C54")]
		[Address(Slot = "23")]
		public abstract XPathNavigator Clone();

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Xml.XPath.XPathNodeType" /> of the current node.</summary>
		/// <returns>One of the <see cref="T:System.Xml.XPath.XPathNodeType" /> values representing the current node.</returns>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000C55 RID: 3157
		[Token(Token = "0x1700033F")]
		public abstract XPathNodeType NodeType { [Token(Token = "0x6000C55")] [Address(Slot = "24")] get; }

		/// <summary>When overridden in a derived class, gets the <see cref="P:System.Xml.XPath.XPathNavigator.Name" /> of the current node without any namespace prefix.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the local name of the current node, or <see cref="F:System.String.Empty" /> if the current node does not have a name (for example, text or comment nodes).</returns>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000C56 RID: 3158
		[Token(Token = "0x17000340")]
		public abstract string LocalName { [Token(Token = "0x6000C56")] [Address(Slot = "25")] get; }

		/// <summary>When overridden in a derived class, gets the namespace URI of the current node.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the namespace URI of the current node, or <see cref="F:System.String.Empty" /> if the current node has no namespace URI.</returns>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000C57 RID: 3159
		[Token(Token = "0x17000341")]
		public abstract string NamespaceURI { [Token(Token = "0x6000C57")] [Address(Slot = "26")] get; }

		/// <summary>When overridden in a derived class, gets the namespace prefix associated with the current node.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the namespace prefix associated with the current node.</returns>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000C58 RID: 3160
		[Token(Token = "0x17000342")]
		public abstract string Prefix { [Token(Token = "0x6000C58")] [Address(Slot = "27")] get; }

		/// <summary>Used by <see cref="T:System.Xml.XPath.XPathNavigator" /> implementations which provide a "virtualized" XML view over a store, to provide access to underlying objects.</summary>
		/// <returns>The default is <see langword="null" />.</returns>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000343")]
		public virtual object UnderlyingObject
		{
			[Token(Token = "0x6000C59")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "28")]
			get
			{
				return null;
			}
		}

		/// <summary>Moves the <see cref="T:System.Xml.XPath.XPathNavigator" /> to the namespace node with the specified namespace prefix.</summary>
		/// <param name="name">The namespace prefix of the namespace node.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.XPath.XPathNavigator" /> is successful moving to the specified namespace; <see langword="false" /> if a matching namespace node was not found, or if the <see cref="T:System.Xml.XPath.XPathNavigator" /> is not positioned on an element node. If <see langword="false" />, the position of the <see cref="T:System.Xml.XPath.XPathNavigator" /> is unchanged.</returns>
		// Token: 0x06000C5A RID: 3162 RVA: 0x00006960 File Offset: 0x00004B60
		[Token(Token = "0x6000C5A")]
		[Address(RVA = "0x37F330", Offset = "0x37E730", VA = "0x1037F330", Slot = "29")]
		public virtual bool MoveToNamespace(string name)
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, moves the <see cref="T:System.Xml.XPath.XPathNavigator" /> to the first namespace node that matches the <see cref="T:System.Xml.XPath.XPathNamespaceScope" /> specified.</summary>
		/// <param name="namespaceScope">An <see cref="T:System.Xml.XPath.XPathNamespaceScope" /> value describing the namespace scope. </param>
		/// <returns>Returns <see langword="true" /> if the <see cref="T:System.Xml.XPath.XPathNavigator" /> is successful moving to the first namespace node; otherwise, <see langword="false" />. If <see langword="false" />, the position of the <see cref="T:System.Xml.XPath.XPathNavigator" /> is unchanged.</returns>
		// Token: 0x06000C5B RID: 3163
		[Token(Token = "0x6000C5B")]
		[Address(Slot = "30")]
		public abstract bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope);

		/// <summary>When overridden in a derived class, moves the <see cref="T:System.Xml.XPath.XPathNavigator" /> to the next namespace node matching the <see cref="T:System.Xml.XPath.XPathNamespaceScope" /> specified.</summary>
		/// <param name="namespaceScope">An <see cref="T:System.Xml.XPath.XPathNamespaceScope" /> value describing the namespace scope. </param>
		/// <returns>Returns <see langword="true" /> if the <see cref="T:System.Xml.XPath.XPathNavigator" /> is successful moving to the next namespace node; otherwise, <see langword="false" />. If <see langword="false" />, the position of the <see cref="T:System.Xml.XPath.XPathNavigator" /> is unchanged.</returns>
		// Token: 0x06000C5C RID: 3164
		[Token(Token = "0x6000C5C")]
		[Address(Slot = "31")]
		public abstract bool MoveToNextNamespace(XPathNamespaceScope namespaceScope);

		/// <summary>When overridden in a derived class, moves the <see cref="T:System.Xml.XPath.XPathNavigator" /> to the parent node of the current node.</summary>
		/// <returns>Returns <see langword="true" /> if the <see cref="T:System.Xml.XPath.XPathNavigator" /> is successful moving to the parent node of the current node; otherwise, <see langword="false" />. If <see langword="false" />, the position of the <see cref="T:System.Xml.XPath.XPathNavigator" /> is unchanged.</returns>
		// Token: 0x06000C5D RID: 3165
		[Token(Token = "0x6000C5D")]
		[Address(Slot = "32")]
		public abstract bool MoveToParent();

		/// <summary>When overridden in a derived class, determines whether the current <see cref="T:System.Xml.XPath.XPathNavigator" /> is at the same position as the specified <see cref="T:System.Xml.XPath.XPathNavigator" />.</summary>
		/// <param name="other">The <see cref="T:System.Xml.XPath.XPathNavigator" /> to compare to this <see cref="T:System.Xml.XPath.XPathNavigator" />.</param>
		/// <returns>
		///     <see langword="true" /> if the two <see cref="T:System.Xml.XPath.XPathNavigator" /> objects have the same position; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C5E RID: 3166
		[Token(Token = "0x6000C5E")]
		[Address(Slot = "33")]
		public abstract bool IsSamePosition(XPathNavigator other);

		/// <summary>Gets the schema information that has been assigned to the current node as a result of schema validation.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.IXmlSchemaInfo" /> object that contains the schema information for the current node.</returns>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000344")]
		public virtual IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x6000C5F")]
			[Address(RVA = "0x37F670", Offset = "0x37EA70", VA = "0x1037F670", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00006978 File Offset: 0x00004B78
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x37F030", Offset = "0x37E430", VA = "0x1037F030")]
		internal static bool IsText(XPathNodeType type)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathNavigator" /> class.</summary>
		// Token: 0x06000C61 RID: 3169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XPathNavigator()
		{
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x37F5B0", Offset = "0x37E9B0", VA = "0x1037F5B0")]
		static XPathNavigator()
		{
		}

		// Token: 0x04000671 RID: 1649
		[Token(Token = "0x4000671")]
		internal static readonly XPathNavigatorKeyComparer comparer;

		// Token: 0x04000672 RID: 1650
		[Token(Token = "0x4000672")]
		internal static readonly char[] NodeTypeLetter;

		// Token: 0x04000673 RID: 1651
		[Token(Token = "0x4000673")]
		internal static readonly char[] UniqueIdTbl;

		// Token: 0x04000674 RID: 1652
		[Token(Token = "0x4000674")]
		internal static readonly int[] ContentKindMasks;
	}
}
