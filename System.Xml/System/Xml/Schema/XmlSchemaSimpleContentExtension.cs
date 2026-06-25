using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="extension" /> element for simple content from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to derive simple types by extension. Such derivations are used to extend the simple type content of the element by adding attributes.</summary>
	// Token: 0x02000255 RID: 597
	[Token(Token = "0x2000255")]
	public class XmlSchemaSimpleContentExtension : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of a built-in data type or simple type from which this type is extended.</summary>
		/// <returns>The base type name.</returns>
		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600171B RID: 5915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000687")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4D080", Offset = "0x4C480")]
		public XmlQualifiedName BaseTypeName
		{
			[Token(Token = "0x600171A")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x600171B")]
			[Address(RVA = "0x2799C0", Offset = "0x278DC0", VA = "0x102799C0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" />.</summary>
		/// <returns>The collection of attributes for the <see langword="simpleType" /> element.</returns>
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000688")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x600171C")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see langword="XmlSchemaAnyAttribute" /> to be used for the attribute value.</summary>
		/// <returns>The <see langword="XmlSchemaAnyAttribute" />.Optional.</returns>
		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600171E RID: 5918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000689")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x600171D")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x600171E")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600171F")]
		[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleContentExtension" /> class.</summary>
		// Token: 0x06001720 RID: 5920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001720")]
		[Address(RVA = "0x279930", Offset = "0x278D30", VA = "0x10279930")]
		public XmlSchemaSimpleContentExtension()
		{
		}

		// Token: 0x04000C83 RID: 3203
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C83")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000C84 RID: 3204
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C84")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000C85 RID: 3205
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C85")]
		private XmlQualifiedName baseTypeName;
	}
}
