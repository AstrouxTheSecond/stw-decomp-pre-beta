using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="notation" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). An XML Schema <see langword="notation" /> declaration is a reconstruction of <see langword="XML 1.0 NOTATION" /> declarations. The purpose of notations is to describe the format of non-XML data within an XML document.</summary>
	// Token: 0x02000244 RID: 580
	[Token(Token = "0x2000244")]
	public class XmlSchemaNotation : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the notation.</summary>
		/// <returns>The name of the notation.</returns>
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000652")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x600167C")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600167D")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="public" /> identifier.</summary>
		/// <returns>The <see langword="public" /> identifier. The value must be a valid Uniform Resource Identifier (URI).</returns>
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600167F RID: 5759 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000653")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x527D0", Offset = "0x51BD0")]
		public string Public
		{
			[Token(Token = "0x600167E")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x600167F")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="system" /> identifier.</summary>
		/// <returns>The <see langword="system" /> identifier. The value must be a valid URI.</returns>
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001681 RID: 5761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000654")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x528F0", Offset = "0x51CF0")]
		public string System
		{
			[Token(Token = "0x6001680")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001681")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001683 RID: 5763 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000655")]
		[XmlIgnore]
		internal XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x6001682")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001683")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001685 RID: 5765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000656")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x6001684")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001685")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaNotation" /> class.</summary>
		// Token: 0x06001686 RID: 5766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001686")]
		[Address(RVA = "0x4B14A0", Offset = "0x4B08A0", VA = "0x104B14A0")]
		public XmlSchemaNotation()
		{
		}

		// Token: 0x04000C45 RID: 3141
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C45")]
		private string name;

		// Token: 0x04000C46 RID: 3142
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C46")]
		private string publicId;

		// Token: 0x04000C47 RID: 3143
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C47")]
		private string systemId;

		// Token: 0x04000C48 RID: 3144
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C48")]
		private XmlQualifiedName qname;
	}
}
