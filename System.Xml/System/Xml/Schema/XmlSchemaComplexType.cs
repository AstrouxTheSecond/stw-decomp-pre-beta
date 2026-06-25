using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="complexType" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class defines a complex type that determines the set of attributes and content of an element.</summary>
	// Token: 0x0200021E RID: 542
	[Token(Token = "0x200021E")]
	public class XmlSchemaComplexType : XmlSchemaType
	{
		// Token: 0x06001579 RID: 5497 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001579")]
		[Address(RVA = "0x4A5EF0", Offset = "0x4A52F0", VA = "0x104A5EF0")]
		static XmlSchemaComplexType()
		{
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600157A")]
		[Address(RVA = "0x4A57E0", Offset = "0x4A4BE0", VA = "0x104A57E0")]
		private static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaComplexType" /> class.</summary>
		// Token: 0x0600157B RID: 5499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600157B")]
		[Address(RVA = "0x4A6110", Offset = "0x4A5510", VA = "0x104A6110")]
		public XmlSchemaComplexType()
		{
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005EB")]
		[XmlIgnore]
		internal static XmlSchemaComplexType AnyType
		{
			[Token(Token = "0x600157C")]
			[Address(RVA = "0x4A61F0", Offset = "0x4A55F0", VA = "0x104A61F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005EC")]
		[XmlIgnore]
		internal static XmlSchemaComplexType UntypedAnyType
		{
			[Token(Token = "0x600157D")]
			[Address(RVA = "0x4A6350", Offset = "0x4A5750", VA = "0x104A6350")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005ED")]
		internal static ContentValidator AnyTypeContentValidator
		{
			[Token(Token = "0x600157E")]
			[Address(RVA = "0x4A6180", Offset = "0x4A5580", VA = "0x104A6180")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the information that determines if the <see langword="complexType" /> element can be used in the instance document.</summary>
		/// <returns>If <see langword="true" />, an element cannot use this <see langword="complexType" /> element directly and must use a complex type that is derived from this <see langword="complexType" /> element. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x00009738 File Offset: 0x00007938
		// (set) Token: 0x06001580 RID: 5504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005EE")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4DE40", Offset = "0x4D240")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4DE40", Offset = "0x4D240")]
		public bool IsAbstract
		{
			[Token(Token = "0x600157F")]
			[Address(RVA = "0x4A62E0", Offset = "0x4A56E0", VA = "0x104A62E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001580")]
			[Address(RVA = "0x4A63D0", Offset = "0x4A57D0", VA = "0x104A63D0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="block" /> attribute.</summary>
		/// <returns>The <see langword="block" /> attribute prevents a complex type from being used in the specified type of derivation. The default is <see langword="XmlSchemaDerivationMethod.None" />.Optional.</returns>
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x00009750 File Offset: 0x00007950
		// (set) Token: 0x06001582 RID: 5506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005EF")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4DFB0", Offset = "0x4D3B0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4DFB0", Offset = "0x4D3B0")]
		public XmlSchemaDerivationMethod Block
		{
			[Token(Token = "0x6001581")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x6001582")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		/// <summary>Gets or sets information that determines if the complex type has a mixed content model (markup within the content).</summary>
		/// <returns>
		///     <see langword="true" />, if character data can appear between child elements of this complex type; otherwise, <see langword="false" />. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x00009768 File Offset: 0x00007968
		// (set) Token: 0x06001584 RID: 5508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005F0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4E1B0", Offset = "0x4D5B0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4E1B0", Offset = "0x4D5B0")]
		public override bool IsMixed
		{
			[Token(Token = "0x6001583")]
			[Address(RVA = "0x4A62F0", Offset = "0x4A56F0", VA = "0x104A62F0", Slot = "14")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001584")]
			[Address(RVA = "0x4A6400", Offset = "0x4A5800", VA = "0x104A6400", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets or sets the post-compilation <see cref="T:System.Xml.Schema.XmlSchemaContentModel" /> of this complex type.</summary>
		/// <returns>The content model type that is one of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleContent" /> or <see cref="T:System.Xml.Schema.XmlSchemaComplexContent" /> classes.</returns>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001586 RID: 5510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005F1")]
		public XmlSchemaContentModel ContentModel
		{
			[Token(Token = "0x6001585")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001586")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		/// <summary>Gets or sets the compositor type as one of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>The compositor type.</returns>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001588 RID: 5512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005F2")]
		public XmlSchemaParticle Particle
		{
			[Token(Token = "0x6001587")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001588")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			set
			{
			}
		}

		/// <summary>Gets the collection of attributes for the complex type.</summary>
		/// <returns>Contains <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" /> classes.</returns>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005F3")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x6001589")]
			[Address(RVA = "0x4A6290", Offset = "0x4A5690", VA = "0x104A6290")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value for the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the complex type.</returns>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005F4")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x600158A")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return null;
			}
			[Token(Token = "0x600158B")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			set
			{
			}
		}

		/// <summary>Gets the content model of the complex type which holds the post-compilation value.</summary>
		/// <returns>The post-compilation value of the content model for the complex type.</returns>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x00009780 File Offset: 0x00007980
		[Token(Token = "0x170005F5")]
		[XmlIgnore]
		public XmlSchemaContentType ContentType
		{
			[Token(Token = "0x600158C")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return XmlSchemaContentType.TextOnly;
			}
		}

		/// <summary>Gets the particle that holds the post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaComplexType.ContentType" /> particle.</summary>
		/// <returns>The particle for the content type. The post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaComplexType.ContentType" /> particle.</returns>
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005F6")]
		[XmlIgnore]
		public XmlSchemaParticle ContentTypeParticle
		{
			[Token(Token = "0x600158D")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value after the type has been compiled to the post-schema-validation information set (infoset). This value indicates how the type is enforced when <see langword="xsi:type" /> is used in the instance document.</summary>
		/// <returns>The post-schema-validated infoset value. The default is <see langword="BlockDefault" /> value on the <see langword="schema" /> element.</returns>
		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x00009798 File Offset: 0x00007998
		[Token(Token = "0x170005F7")]
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			[Token(Token = "0x600158E")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
		}

		/// <summary>Gets the collection of all the complied attributes of this complex type and its base types.</summary>
		/// <returns>The collection of all the attributes from this complex type and its base types. The post-compilation value of the <see langword="AttributeUses" /> property.</returns>
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x0600158F RID: 5519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005F8")]
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeUses
		{
			[Token(Token = "0x600158F")]
			[Address(RVA = "0x4A6240", Offset = "0x4A5640", VA = "0x104A6240")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-compilation value for <see langword="anyAttribute" /> for this complex type and its base type(s).</summary>
		/// <returns>The post-compilation value of the <see langword="anyAttribute" /> element.</returns>
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005F9")]
		[XmlIgnore]
		public XmlSchemaAnyAttribute AttributeWildcard
		{
			[Token(Token = "0x6001590")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005FA")]
		[XmlIgnore]
		internal XmlSchemaObjectTable LocalElements
		{
			[Token(Token = "0x6001591")]
			[Address(RVA = "0x4A6300", Offset = "0x4A5700", VA = "0x104A6300")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001592")]
		[Address(RVA = "0x4A5ED0", Offset = "0x4A52D0", VA = "0x104A5ED0")]
		internal void SetContentTypeParticle(XmlSchemaParticle value)
		{
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001593")]
		[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001594")]
		[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
		internal void SetAttributeWildcard(XmlSchemaAnyAttribute value)
		{
		}

		// Token: 0x170005FB RID: 1531
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005FB")]
		internal bool HasWildCard
		{
			[Token(Token = "0x6001595")]
			[Address(RVA = "0x4A63A0", Offset = "0x4A57A0", VA = "0x104A63A0")]
			set
			{
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001596")]
		[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x000097B0 File Offset: 0x000079B0
		[Token(Token = "0x6001597")]
		[Address(RVA = "0x4A55E0", Offset = "0x4A49E0", VA = "0x104A55E0")]
		internal bool ContainsIdAttribute(bool findAll)
		{
			return default(bool);
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001598")]
		[Address(RVA = "0x4A55C0", Offset = "0x4A49C0", VA = "0x104A55C0", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001599")]
		[Address(RVA = "0x4A4D60", Offset = "0x4A4160", VA = "0x104A4D60")]
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			return null;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600159A")]
		[Address(RVA = "0x4A4610", Offset = "0x4A3A10", VA = "0x104A4610")]
		private void ClearCompiledState()
		{
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600159B")]
		[Address(RVA = "0x4A4680", Offset = "0x4A3A80", VA = "0x104A4680")]
		internal static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes)
		{
			return null;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600159C")]
		[Address(RVA = "0x4A4870", Offset = "0x4A3C70", VA = "0x104A4870")]
		private static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema)
		{
			return null;
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600159D")]
		[Address(RVA = "0x4A4970", Offset = "0x4A3D70", VA = "0x104A4970")]
		internal static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			return null;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x000097C8 File Offset: 0x000079C8
		[Token(Token = "0x600159E")]
		[Address(RVA = "0x4A5B40", Offset = "0x4A4F40", VA = "0x104A5B40")]
		private static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element)
		{
			return XmlSchemaForm.None;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x000097E0 File Offset: 0x000079E0
		[Token(Token = "0x600159F")]
		[Address(RVA = "0x4A5C60", Offset = "0x4A5060", VA = "0x104A5C60")]
		internal static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			return default(bool);
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x000097F8 File Offset: 0x000079F8
		[Token(Token = "0x60015A0")]
		[Address(RVA = "0x4A5B70", Offset = "0x4A4F70", VA = "0x104A5B70")]
		internal static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes)
		{
			return default(bool);
		}

		// Token: 0x04000BCE RID: 3022
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000BCE")]
		private XmlSchemaDerivationMethod block;

		// Token: 0x04000BCF RID: 3023
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000BCF")]
		private XmlSchemaContentModel contentModel;

		// Token: 0x04000BD0 RID: 3024
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000BD0")]
		private XmlSchemaParticle particle;

		// Token: 0x04000BD1 RID: 3025
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000BD1")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000BD2 RID: 3026
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000BD2")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000BD3 RID: 3027
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000BD3")]
		private XmlSchemaParticle contentTypeParticle;

		// Token: 0x04000BD4 RID: 3028
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000BD4")]
		private XmlSchemaDerivationMethod blockResolved;

		// Token: 0x04000BD5 RID: 3029
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000BD5")]
		private XmlSchemaObjectTable localElements;

		// Token: 0x04000BD6 RID: 3030
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000BD6")]
		private XmlSchemaObjectTable attributeUses;

		// Token: 0x04000BD7 RID: 3031
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000BD7")]
		private XmlSchemaAnyAttribute attributeWildcard;

		// Token: 0x04000BD8 RID: 3032
		[Token(Token = "0x4000BD8")]
		private static XmlSchemaComplexType anyTypeLax;

		// Token: 0x04000BD9 RID: 3033
		[Token(Token = "0x4000BD9")]
		private static XmlSchemaComplexType anyTypeSkip;

		// Token: 0x04000BDA RID: 3034
		[Token(Token = "0x4000BDA")]
		private static XmlSchemaComplexType untypedAnyType;

		// Token: 0x04000BDB RID: 3035
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000BDB")]
		private byte pvFlags;
	}
}
