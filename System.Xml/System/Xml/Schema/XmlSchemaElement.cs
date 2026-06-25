using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="element" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is the base class for all particle types and is used to describe an element in an XML document.</summary>
	// Token: 0x02000226 RID: 550
	[Token(Token = "0x2000226")]
	public class XmlSchemaElement : XmlSchemaParticle
	{
		/// <summary>Gets or sets information to indicate if the element can be used in an instance document.</summary>
		/// <returns>If <see langword="true" />, the element cannot appear in the instance document. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00009858 File Offset: 0x00007A58
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060B")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4DE40", Offset = "0x4D240")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4DE40", Offset = "0x4D240")]
		public bool IsAbstract
		{
			[Token(Token = "0x60015C8")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60015C9")]
			[Address(RVA = "0x4A72C0", Offset = "0x4A66C0", VA = "0x104A72C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see langword="Block" /> derivation.</summary>
		/// <returns>The attribute used to block a type derivation. Default value is <see langword="XmlSchemaDerivationMethod.None" />.Optional.</returns>
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00009870 File Offset: 0x00007A70
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060C")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4F910", Offset = "0x4ED10")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4F910", Offset = "0x4ED10")]
		public XmlSchemaDerivationMethod Block
		{
			[Token(Token = "0x60015CA")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x60015CB")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		/// <summary>Gets or sets the default value of the element if its content is a simple type or content of the element is <see langword="textOnly" />.</summary>
		/// <returns>The default value for the element. The default is a null reference.Optional.</returns>
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060D")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4BD70", Offset = "0x4B170")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4BD70", Offset = "0x4B170")]
		public string DefaultValue
		{
			[Token(Token = "0x60015CC")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015CD")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="Final" /> property to indicate that no further derivations are allowed.</summary>
		/// <returns>The <see langword="Final" /> property. The default is <see langword="XmlSchemaDerivationMethod.None" />.Optional.</returns>
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x00009888 File Offset: 0x00007A88
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060E")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4FC50", Offset = "0x4F050")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4FC50", Offset = "0x4F050")]
		public XmlSchemaDerivationMethod Final
		{
			[Token(Token = "0x60015CE")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x60015CF")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			set
			{
			}
		}

		/// <summary>Gets or sets the fixed value.</summary>
		/// <returns>The fixed value that is predetermined and unchangeable. The default is a null reference.Optional.</returns>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060F")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4BEC0", Offset = "0x4B2C0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4BEC0", Offset = "0x4B2C0")]
		public string FixedValue
		{
			[Token(Token = "0x60015D0")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015D1")]
			[Address(RVA = "0x4A5ED0", Offset = "0x4A52D0", VA = "0x104A5ED0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the form for the element.</summary>
		/// <returns>The form for the element. The default is the <see cref="P:System.Xml.Schema.XmlSchema.ElementFormDefault" /> value.Optional.</returns>
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x000098A0 File Offset: 0x00007AA0
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000610")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x50000", Offset = "0x4F400")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x50000", Offset = "0x4F400")]
		public XmlSchemaForm Form
		{
			[Token(Token = "0x60015D2")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return XmlSchemaForm.None;
			}
			[Token(Token = "0x60015D3")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the element.</summary>
		/// <returns>The name of the element. The default is <see langword="String.Empty" />.</returns>
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000611")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x501C0", Offset = "0x4F5C0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x501C0", Offset = "0x4F5C0")]
		public string Name
		{
			[Token(Token = "0x60015D4")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015D5")]
			[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
			set
			{
			}
		}

		/// <summary>Gets or sets information that indicates if <see langword="xsi:nil" /> can occur in the instance data. Indicates if an explicit nil value can be assigned to the element.</summary>
		/// <returns>If nillable is <see langword="true" />, this enables an instance of the element to have the <see langword="nil" /> attribute set to <see langword="true" />. The <see langword="nil" /> attribute is defined as part of the XML Schema namespace for instances. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x000098B8 File Offset: 0x00007AB8
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000612")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x502B0", Offset = "0x4F6B0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x502B0", Offset = "0x4F6B0")]
		public bool IsNillable
		{
			[Token(Token = "0x60015D6")]
			[Address(RVA = "0x1F1F30", Offset = "0x1F1330", VA = "0x101F1F30")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60015D7")]
			[Address(RVA = "0x4A72F0", Offset = "0x4A66F0", VA = "0x104A72F0")]
			set
			{
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x000098D0 File Offset: 0x00007AD0
		[Token(Token = "0x17000613")]
		[XmlIgnore]
		internal bool HasNillableAttribute
		{
			[Token(Token = "0x60015D8")]
			[Address(RVA = "0x4A7270", Offset = "0x4A6670", VA = "0x104A7270")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x000098E8 File Offset: 0x00007AE8
		[Token(Token = "0x17000614")]
		[XmlIgnore]
		internal bool HasAbstractAttribute
		{
			[Token(Token = "0x60015D9")]
			[Address(RVA = "0x4A7230", Offset = "0x4A6630", VA = "0x104A7230")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the reference name of an element declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The reference name of the element.</returns>
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000615")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C0C0", Offset = "0x4B4C0")]
		public XmlQualifiedName RefName
		{
			[Token(Token = "0x60015DA")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015DB")]
			[Address(RVA = "0x4A7310", Offset = "0x4A6710", VA = "0x104A7310")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of an element that is being substituted by this element.</summary>
		/// <returns>The qualified name of an element that is being substituted by this element.Optional.</returns>
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015DD RID: 5597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000616")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x50580", Offset = "0x4F980")]
		public XmlQualifiedName SubstitutionGroup
		{
			[Token(Token = "0x60015DC")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015DD")]
			[Address(RVA = "0x4A7430", Offset = "0x4A6830", VA = "0x104A7430")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of a built-in data type defined in this schema or another schema indicated by the specified namespace.</summary>
		/// <returns>The name of the built-in data type.</returns>
		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015DF RID: 5599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000617")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C120", Offset = "0x4B520")]
		public XmlQualifiedName SchemaTypeName
		{
			[Token(Token = "0x60015DE")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015DF")]
			[Address(RVA = "0x4A73A0", Offset = "0x4A67A0", VA = "0x104A73A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the type of the element. This can either be a complex type or a simple type.</summary>
		/// <returns>The type of the element.</returns>
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015E1 RID: 5601 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000618")]
		public XmlSchemaType SchemaType
		{
			[Token(Token = "0x60015E0")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015E1")]
			[Address(RVA = "0x1A9130", Offset = "0x1A8530", VA = "0x101A9130")]
			set
			{
			}
		}

		/// <summary>Gets the collection of constraints on the element.</summary>
		/// <returns>The collection of constraints.</returns>
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000619")]
		public XmlSchemaObjectCollection Constraints
		{
			[Token(Token = "0x60015E2")]
			[Address(RVA = "0x4A71D0", Offset = "0x4A65D0", VA = "0x104A71D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the actual qualified name for the given element. </summary>
		/// <returns>The qualified name of the element. The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700061A")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x60015E3")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaType" /> object representing the type of the element based on the <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaElement.SchemaTypeName" /> values of the element.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</returns>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700061B")]
		[XmlIgnore]
		public XmlSchemaType ElementSchemaType
		{
			[Token(Token = "0x60015E4")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-compilation value of the <see langword="Block" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Block" /> property. The default is the <see langword="BlockDefault" /> value on the <see langword="schema" /> element.</returns>
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00009900 File Offset: 0x00007B00
		[Token(Token = "0x1700061C")]
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			[Token(Token = "0x60015E5")]
			[Address(RVA = "0x442160", Offset = "0x441560", VA = "0x10442160")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
		}

		/// <summary>Gets the post-compilation value of the <see langword="Final" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Final" /> property. Default value is the <see langword="FinalDefault" /> value on the <see langword="schema" /> element.</returns>
		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x00009918 File Offset: 0x00007B18
		[Token(Token = "0x1700061D")]
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			[Token(Token = "0x60015E6")]
			[Address(RVA = "0x1A2910", Offset = "0x1A1D10", VA = "0x101A2910")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015E7")]
		[Address(RVA = "0x1A9110", Offset = "0x1A8510", VA = "0x101A9110")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015E8")]
		[Address(RVA = "0x1A9140", Offset = "0x1A8540", VA = "0x101A9140")]
		internal void SetElementType(XmlSchemaType value)
		{
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015E9")]
		[Address(RVA = "0x4A70F0", Offset = "0x4A64F0", VA = "0x104A70F0")]
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015EA")]
		[Address(RVA = "0x38F970", Offset = "0x38ED70", VA = "0x1038F970")]
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x00009930 File Offset: 0x00007B30
		[Token(Token = "0x1700061E")]
		internal bool HasConstraints
		{
			[Token(Token = "0x60015EB")]
			[Address(RVA = "0x4A7240", Offset = "0x4A6640", VA = "0x104A7240")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x00009948 File Offset: 0x00007B48
		// (set) Token: 0x060015ED RID: 5613 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700061F")]
		internal bool IsLocalTypeDerivationChecked
		{
			[Token(Token = "0x60015EC")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60015ED")]
			[Address(RVA = "0x4A72E0", Offset = "0x4A66E0", VA = "0x104A72E0")]
			set
			{
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015EF RID: 5615 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000620")]
		internal SchemaElementDecl ElementDecl
		{
			[Token(Token = "0x60015EE")]
			[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015EF")]
			[Address(RVA = "0x442170", Offset = "0x441570", VA = "0x10442170")]
			set
			{
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000621")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x60015F0")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x60015F1")]
			[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000622")]
		[XmlIgnore]
		internal override string NameString
		{
			[Token(Token = "0x60015F2")]
			[Address(RVA = "0x4A7290", Offset = "0x4A6690", VA = "0x104A7290", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F3")]
		[Address(RVA = "0x4A70D0", Offset = "0x4A64D0", VA = "0x104A70D0", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F4")]
		[Address(RVA = "0x4A6F30", Offset = "0x4A6330", VA = "0x104A6F30")]
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaElement" /> class.</summary>
		// Token: 0x060015F5 RID: 5621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015F5")]
		[Address(RVA = "0x4A7110", Offset = "0x4A6510", VA = "0x104A7110")]
		public XmlSchemaElement()
		{
		}

		// Token: 0x04000BF3 RID: 3059
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BF3")]
		private bool isAbstract;

		// Token: 0x04000BF4 RID: 3060
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x4000BF4")]
		private bool hasAbstractAttribute;

		// Token: 0x04000BF5 RID: 3061
		[FieldOffset(Offset = "0x52")]
		[Token(Token = "0x4000BF5")]
		private bool isNillable;

		// Token: 0x04000BF6 RID: 3062
		[FieldOffset(Offset = "0x53")]
		[Token(Token = "0x4000BF6")]
		private bool hasNillableAttribute;

		// Token: 0x04000BF7 RID: 3063
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000BF7")]
		private bool isLocalTypeDerivationChecked;

		// Token: 0x04000BF8 RID: 3064
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000BF8")]
		private XmlSchemaDerivationMethod block;

		// Token: 0x04000BF9 RID: 3065
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000BF9")]
		private XmlSchemaDerivationMethod final;

		// Token: 0x04000BFA RID: 3066
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000BFA")]
		private XmlSchemaForm form;

		// Token: 0x04000BFB RID: 3067
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000BFB")]
		private string defaultValue;

		// Token: 0x04000BFC RID: 3068
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000BFC")]
		private string fixedValue;

		// Token: 0x04000BFD RID: 3069
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000BFD")]
		private string name;

		// Token: 0x04000BFE RID: 3070
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000BFE")]
		private XmlQualifiedName refName;

		// Token: 0x04000BFF RID: 3071
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000BFF")]
		private XmlQualifiedName substitutionGroup;

		// Token: 0x04000C00 RID: 3072
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000C00")]
		private XmlQualifiedName typeName;

		// Token: 0x04000C01 RID: 3073
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000C01")]
		private XmlSchemaType type;

		// Token: 0x04000C02 RID: 3074
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000C02")]
		private XmlQualifiedName qualifiedName;

		// Token: 0x04000C03 RID: 3075
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000C03")]
		private XmlSchemaType elementType;

		// Token: 0x04000C04 RID: 3076
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000C04")]
		private XmlSchemaDerivationMethod blockResolved;

		// Token: 0x04000C05 RID: 3077
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000C05")]
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x04000C06 RID: 3078
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000C06")]
		private XmlSchemaObjectCollection constraints;

		// Token: 0x04000C07 RID: 3079
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000C07")]
		private SchemaElementDecl elementDecl;
	}
}
