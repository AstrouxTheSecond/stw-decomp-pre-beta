using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="redefine" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to allow simple and complex types, groups and attribute groups from external schema files to be redefined in the current schema. This class can also be used to provide versioning for the schema elements.</summary>
	// Token: 0x02000251 RID: 593
	[Token(Token = "0x2000251")]
	public class XmlSchemaRedefine : XmlSchemaExternal
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaRedefine" /> class.</summary>
		// Token: 0x060016DA RID: 5850 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016DA")]
		[Address(RVA = "0x4B2D00", Offset = "0x4B2100", VA = "0x104B2D00")]
		public XmlSchemaRedefine()
		{
		}

		/// <summary>Gets the collection of the following classes: <see cref="T:System.Xml.Schema.XmlSchemaAnnotation" />, <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroup" />, <see cref="T:System.Xml.Schema.XmlSchemaComplexType" />, <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" />, and <see cref="T:System.Xml.Schema.XmlSchemaGroup" />.</summary>
		/// <returns>The elements contained within the redefine element.</returns>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000672")]
		public XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x60016DB")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> , for all attributes in the schema, which holds the post-compilation value of the <see langword="AttributeGroups" /> property.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> for all attributes in the schema. The post-compilation value of the <see langword="AttributeGroups" /> property.</returns>
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000673")]
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			[Token(Token = "0x60016DC")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />, for all simple and complex types in the schema, which holds the post-compilation value of the <see langword="SchemaTypes" /> property.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> for all schema types in the schema. The post-compilation value of the <see langword="SchemaTypes" /> property.</returns>
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000674")]
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			[Token(Token = "0x60016DD")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />, for all groups in the schema, which holds the post-compilation value of the <see langword="Groups" /> property.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> for all groups in the schema. The post-compilation value of the <see langword="Groups" /> property.</returns>
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000675")]
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			[Token(Token = "0x60016DE")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016DF")]
		[Address(RVA = "0x4B2CD0", Offset = "0x4B20D0", VA = "0x104B2CD0", Slot = "10")]
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x04000C69 RID: 3177
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C69")]
		private XmlSchemaObjectCollection items;

		// Token: 0x04000C6A RID: 3178
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C6A")]
		private XmlSchemaObjectTable attributeGroups;

		// Token: 0x04000C6B RID: 3179
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C6B")]
		private XmlSchemaObjectTable types;

		// Token: 0x04000C6C RID: 3180
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C6C")]
		private XmlSchemaObjectTable groups;
	}
}
