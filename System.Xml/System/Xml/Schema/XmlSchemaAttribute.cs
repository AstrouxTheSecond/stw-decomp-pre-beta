using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attribute" /> element from the XML Schema as specified by the World Wide Web Consortium (W3C). Attributes provide additional information for other document elements. The attribute tag is nested between the tags of a document's element for the schema. The XML document displays attributes as named items in the opening tag of an element.</summary>
	// Token: 0x02000213 RID: 531
	[Token(Token = "0x2000213")]
	public class XmlSchemaAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the default value for the attribute.</summary>
		/// <returns>The default value for the attribute. The default is a null reference.Optional.</returns>
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600150D RID: 5389 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B8")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4BD70", Offset = "0x4B170")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4BD70", Offset = "0x4B170")]
		public string DefaultValue
		{
			[Token(Token = "0x600150C")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600150D")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the fixed value for the attribute.</summary>
		/// <returns>The fixed value for the attribute. The default is null.Optional.</returns>
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600150F RID: 5391 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B9")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4BEC0", Offset = "0x4B2C0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4BEC0", Offset = "0x4B2C0")]
		public string FixedValue
		{
			[Token(Token = "0x600150E")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x600150F")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the form for the attribute.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaForm" /> values. The default is the value of the <see cref="P:System.Xml.Schema.XmlSchema.AttributeFormDefault" /> of the schema element containing the attribute.Optional.</returns>
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x00009630 File Offset: 0x00007830
		// (set) Token: 0x06001511 RID: 5393 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BA")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4BFB0", Offset = "0x4B3B0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4BFB0", Offset = "0x4B3B0")]
		public XmlSchemaForm Form
		{
			[Token(Token = "0x6001510")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return XmlSchemaForm.None;
			}
			[Token(Token = "0x6001511")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the attribute.</summary>
		/// <returns>The name of the attribute.</returns>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001513 RID: 5395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BB")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x6001512")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001513")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of an attribute declared in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the attribute declared.</returns>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001515 RID: 5397 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BC")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C0C0", Offset = "0x4B4C0")]
		public XmlQualifiedName RefName
		{
			[Token(Token = "0x6001514")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001515")]
			[Address(RVA = "0x4A3790", Offset = "0x4A2B90", VA = "0x104A3790")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the simple type defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of the simple type.</returns>
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001517 RID: 5399 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BD")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C120", Offset = "0x4B520")]
		public XmlQualifiedName SchemaTypeName
		{
			[Token(Token = "0x6001516")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001517")]
			[Address(RVA = "0x4A3820", Offset = "0x4A2C20", VA = "0x104A3820")]
			set
			{
			}
		}

		/// <summary>Gets or sets the attribute type to a simple type.</summary>
		/// <returns>The simple type defined in this schema.</returns>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001519 RID: 5401 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BE")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C230", Offset = "0x4B630")]
		public XmlSchemaSimpleType SchemaType
		{
			[Token(Token = "0x6001518")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001519")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets information about how the attribute is used.</summary>
		/// <returns>One of the following values: None, Prohibited, Optional, or Required. The default is Optional.Optional.</returns>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x00009648 File Offset: 0x00007848
		// (set) Token: 0x0600151B RID: 5403 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005BF")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C260", Offset = "0x4B660")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4C260", Offset = "0x4B660")]
		public XmlSchemaUse Use
		{
			[Token(Token = "0x600151A")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return XmlSchemaUse.None;
			}
			[Token(Token = "0x600151B")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		/// <summary>Gets the qualified name for the attribute.</summary>
		/// <returns>The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C0")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x600151C")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object representing the type of the attribute based on the <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaType" /> or <see cref="P:System.Xml.Schema.XmlSchemaAttribute.SchemaTypeName" /> of the attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object.</returns>
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C1")]
		[XmlIgnore]
		public XmlSchemaSimpleType AttributeSchemaType
		{
			[Token(Token = "0x600151D")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C2")]
		[XmlIgnore]
		internal XmlSchemaDatatype Datatype
		{
			[Token(Token = "0x600151E")]
			[Address(RVA = "0x4A3770", Offset = "0x4A2B70", VA = "0x104A3770")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600151F")]
		[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001520")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0")]
		internal void SetAttributeType(XmlSchemaSimpleType value)
		{
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005C3")]
		internal SchemaAttDef AttDef
		{
			[Token(Token = "0x6001521")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001522")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005C4")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x6001523")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001524")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001525")]
		[Address(RVA = "0x4A3630", Offset = "0x4A2A30", VA = "0x104A3630", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> class.</summary>
		// Token: 0x06001526 RID: 5414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001526")]
		[Address(RVA = "0x4A36F0", Offset = "0x4A2AF0", VA = "0x104A36F0")]
		public XmlSchemaAttribute()
		{
		}

		// Token: 0x04000BA1 RID: 2977
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BA1")]
		private string defaultValue;

		// Token: 0x04000BA2 RID: 2978
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BA2")]
		private string fixedValue;

		// Token: 0x04000BA3 RID: 2979
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BA3")]
		private string name;

		// Token: 0x04000BA4 RID: 2980
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BA4")]
		private XmlSchemaForm form;

		// Token: 0x04000BA5 RID: 2981
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000BA5")]
		private XmlSchemaUse use;

		// Token: 0x04000BA6 RID: 2982
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BA6")]
		private XmlQualifiedName refName;

		// Token: 0x04000BA7 RID: 2983
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000BA7")]
		private XmlQualifiedName typeName;

		// Token: 0x04000BA8 RID: 2984
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BA8")]
		private XmlQualifiedName qualifiedName;

		// Token: 0x04000BA9 RID: 2985
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000BA9")]
		private XmlSchemaSimpleType type;

		// Token: 0x04000BAA RID: 2986
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BAA")]
		private XmlSchemaSimpleType attributeType;

		// Token: 0x04000BAB RID: 2987
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000BAB")]
		private SchemaAttDef attDef;
	}
}
