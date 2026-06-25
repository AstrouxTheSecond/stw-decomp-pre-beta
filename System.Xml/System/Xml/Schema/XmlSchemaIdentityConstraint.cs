using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Class for the identity constraints: <see langword="key" />, <see langword="keyref" />, and <see langword="unique" /> elements.</summary>
	// Token: 0x0200023C RID: 572
	[Token(Token = "0x200023C")]
	public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the identity constraint.</summary>
		/// <returns>The name of the identity constraint.</returns>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700063E")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x600164D")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600164E")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the XPath expression <see langword="selector" /> element.</summary>
		/// <returns>The XPath expression <see langword="selector" /> element.</returns>
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001650 RID: 5712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700063F")]
		public XmlSchemaXPath Selector
		{
			[Token(Token = "0x600164F")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001650")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of fields that apply as children for the XML Path Language (XPath) expression selector.</summary>
		/// <returns>The collection of fields.</returns>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001651 RID: 5713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000640")]
		public XmlSchemaObjectCollection Fields
		{
			[Token(Token = "0x6001651")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the qualified name of the identity constraint, which holds the post-compilation value of the <see langword="QualifiedName" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="QualifiedName" /> property.</returns>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001652 RID: 5714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000641")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x6001652")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001653")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001654 RID: 5716 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001655 RID: 5717 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000642")]
		[XmlIgnore]
		internal CompiledIdentityConstraint CompiledConstraint
		{
			[Token(Token = "0x6001654")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001655")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001657 RID: 5719 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000643")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x6001656")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001657")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaIdentityConstraint" /> class.</summary>
		// Token: 0x06001658 RID: 5720 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001658")]
		[Address(RVA = "0x4A86D0", Offset = "0x4A7AD0", VA = "0x104A86D0")]
		public XmlSchemaIdentityConstraint()
		{
		}

		// Token: 0x04000C33 RID: 3123
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C33")]
		private string name;

		// Token: 0x04000C34 RID: 3124
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C34")]
		private XmlSchemaXPath selector;

		// Token: 0x04000C35 RID: 3125
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C35")]
		private XmlSchemaObjectCollection fields;

		// Token: 0x04000C36 RID: 3126
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C36")]
		private XmlQualifiedName qualifiedName;

		// Token: 0x04000C37 RID: 3127
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C37")]
		private CompiledIdentityConstraint compiledConstraint;
	}
}
