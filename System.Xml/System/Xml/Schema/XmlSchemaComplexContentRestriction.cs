using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="restriction" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is for complex types with a complex content model derived by restriction. It restricts the contents of the complex type to a subset of the inherited complex type.</summary>
	// Token: 0x0200021D RID: 541
	[Token(Token = "0x200021D")]
	public class XmlSchemaComplexContentRestriction : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of a complex type from which this type is derived by restriction.</summary>
		/// <returns>The name of the complex type from which this type is derived by restriction.</returns>
		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E7")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4D080", Offset = "0x4C480")]
		public XmlQualifiedName BaseTypeName
		{
			[Token(Token = "0x6001570")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001571")]
			[Address(RVA = "0x4A4550", Offset = "0x4A3950", VA = "0x104A4550")]
			set
			{
			}
		}

		/// <summary>Gets or sets one of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001573 RID: 5491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E8")]
		public XmlSchemaParticle Particle
		{
			[Token(Token = "0x6001572")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001573")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of attributes for the complex type. Contains the <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" /> elements.</summary>
		/// <returns>The collection of attributes for the complex type.</returns>
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005E9")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x6001574")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex content model.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex content model.</returns>
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001576 RID: 5494 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005EA")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x6001575")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001576")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001577")]
		[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaComplexContentRestriction" /> class.</summary>
		// Token: 0x06001578 RID: 5496 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001578")]
		[Address(RVA = "0x4A44D0", Offset = "0x4A38D0", VA = "0x104A44D0")]
		public XmlSchemaComplexContentRestriction()
		{
		}

		// Token: 0x04000BCA RID: 3018
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BCA")]
		private XmlSchemaParticle particle;

		// Token: 0x04000BCB RID: 3019
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BCB")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000BCC RID: 3020
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BCC")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000BCD RID: 3021
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BCD")]
		private XmlQualifiedName baseTypeName;
	}
}
