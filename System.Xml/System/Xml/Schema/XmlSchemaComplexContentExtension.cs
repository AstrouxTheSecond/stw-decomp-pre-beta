using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="extension" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is for complex types with complex content model derived by extension. It extends the complex type by adding attributes or elements.</summary>
	// Token: 0x0200021C RID: 540
	[Token(Token = "0x200021C")]
	public class XmlSchemaComplexContentExtension : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of the complex type from which this type is derived by extension.</summary>
		/// <returns>The name of the complex type from which this type is derived by extension.</returns>
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001568 RID: 5480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E3")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4D080", Offset = "0x4C480")]
		public XmlQualifiedName BaseTypeName
		{
			[Token(Token = "0x6001567")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001568")]
			[Address(RVA = "0x4A4440", Offset = "0x4A3840", VA = "0x104A4440")]
			set
			{
			}
		}

		/// <summary>Gets or sets one of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600156A RID: 5482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E4")]
		public XmlSchemaParticle Particle
		{
			[Token(Token = "0x6001569")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600156A")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of attributes for the complex content. Contains <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" /> elements.</summary>
		/// <returns>The collection of attributes for the complex content.</returns>
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005E5")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x600156B")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex content model.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex content model.</returns>
		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E6")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x600156C")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x600156D")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600156E")]
		[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaComplexContentExtension" /> class.</summary>
		// Token: 0x0600156F RID: 5487 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600156F")]
		[Address(RVA = "0x4A43C0", Offset = "0x4A37C0", VA = "0x104A43C0")]
		public XmlSchemaComplexContentExtension()
		{
		}

		// Token: 0x04000BC6 RID: 3014
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BC6")]
		private XmlSchemaParticle particle;

		// Token: 0x04000BC7 RID: 3015
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BC7")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000BC8 RID: 3016
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BC8")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000BC9 RID: 3017
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BC9")]
		private XmlQualifiedName baseTypeName;
	}
}
