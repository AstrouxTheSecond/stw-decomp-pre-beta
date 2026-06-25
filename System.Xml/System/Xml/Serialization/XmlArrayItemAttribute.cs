using System;
using System.Text;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Represents an attribute that specifies the derived types that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> can place in a serialized array.</summary>
	// Token: 0x0200011F RID: 287
	[Token(Token = "0x200011F")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class XmlArrayItemAttribute : Attribute
	{
		/// <summary>Gets or sets the XML data type of the generated XML element.</summary>
		/// <returns>An XML schema definition (XSD) data type, as defined by the World Wide Web Consortium (www.w3.org) document "XML Schema Part 2: DataTypes".</returns>
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000361")]
		public string DataType
		{
			[Token(Token = "0x6000CD5")]
			[Address(RVA = "0x511F00", Offset = "0x511300", VA = "0x10511F00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the name of the generated XML element.</summary>
		/// <returns>The name of the generated XML element. The default is the member identifier.</returns>
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000362")]
		public string ElementName
		{
			[Token(Token = "0x6000CD6")]
			[Address(RVA = "0x511F40", Offset = "0x511340", VA = "0x10511F40")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the name of the generated XML element is qualified.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is <see langword="XmlSchemaForm.None" />.</returns>
		/// <exception cref="T:System.Exception">The <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Form" /> property is set to <see langword="XmlSchemaForm.Unqualified" /> and a <see cref="P:System.Xml.Serialization.XmlArrayItemAttribute.Namespace" /> value is specified. </exception>
		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00006BD0 File Offset: 0x00004DD0
		[Token(Token = "0x17000363")]
		public XmlSchemaForm Form
		{
			[Token(Token = "0x6000CD7")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return XmlSchemaForm.None;
			}
		}

		/// <summary>Gets or sets the namespace of the generated XML element.</summary>
		/// <returns>The namespace of the generated XML element.</returns>
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000364")]
		public string Namespace
		{
			[Token(Token = "0x6000CD8")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member as an empty XML tag with the <see langword="xsi:nil" /> attribute set to <see langword="true" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the <see langword="xsi:nil" /> attribute; otherwise, <see langword="false" />, and no instance is generated. The default is <see langword="true" />.</returns>
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00006BE8 File Offset: 0x00004DE8
		[Token(Token = "0x17000365")]
		public bool IsNullable
		{
			[Token(Token = "0x6000CD9")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00006C00 File Offset: 0x00004E00
		[Token(Token = "0x17000366")]
		internal bool IsNullableSpecified
		{
			[Token(Token = "0x6000CDA")]
			[Address(RVA = "0x511F80", Offset = "0x511380", VA = "0x10511F80")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the type allowed in an array.</summary>
		/// <returns>A <see cref="T:System.Type" /> that is allowed in the array.</returns>
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000367")]
		public Type Type
		{
			[Token(Token = "0x6000CDB")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the level in a hierarchy of XML elements that the <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> affects.</summary>
		/// <returns>The zero-based index of a set of indexes in an array of arrays.</returns>
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00006C18 File Offset: 0x00004E18
		[Token(Token = "0x17000368")]
		public int NestingLevel
		{
			[Token(Token = "0x6000CDC")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CDD")]
		[Address(RVA = "0x511D20", Offset = "0x511120", VA = "0x10511D20")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x040006C0 RID: 1728
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006C0")]
		private string dataType;

		// Token: 0x040006C1 RID: 1729
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006C1")]
		private string elementName;

		// Token: 0x040006C2 RID: 1730
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006C2")]
		private XmlSchemaForm form;

		// Token: 0x040006C3 RID: 1731
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006C3")]
		private string ns;

		// Token: 0x040006C4 RID: 1732
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006C4")]
		private bool isNullable;

		// Token: 0x040006C5 RID: 1733
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x40006C5")]
		private bool isNullableSpecified;

		// Token: 0x040006C6 RID: 1734
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006C6")]
		private int nestingLevel;

		// Token: 0x040006C7 RID: 1735
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006C7")]
		private Type type;
	}
}
