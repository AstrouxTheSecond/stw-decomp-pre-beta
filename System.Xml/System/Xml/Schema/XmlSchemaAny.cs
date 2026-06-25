using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="any" /> element.</summary>
	// Token: 0x02000210 RID: 528
	[Token(Token = "0x2000210")]
	public class XmlSchemaAny : XmlSchemaParticle
	{
		/// <summary>Gets or sets the namespaces containing the elements that can be used.</summary>
		/// <returns>Namespaces for elements that are available for use. The default is <see langword="##any" />.Optional.</returns>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014F2 RID: 5362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005AC")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4A280", Offset = "0x49680")]
		public string Namespace
		{
			[Token(Token = "0x60014F1")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014F2")]
			[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0")]
			set
			{
			}
		}

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the elements specified by the <see langword="any" /> element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no <see langword="processContents" /> attribute is specified, the default is <see langword="Strict" />.</returns>
		// Token: 0x170005AD RID: 1453
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005AD")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4A320", Offset = "0x49720")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4A320", Offset = "0x49720")]
		public XmlSchemaContentProcessing ProcessContents
		{
			[Token(Token = "0x60014F3")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005AE")]
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			[Token(Token = "0x60014F4")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005AF")]
		[XmlIgnore]
		internal string ResolvedNamespace
		{
			[Token(Token = "0x60014F5")]
			[Address(RVA = "0x4A3340", Offset = "0x4A2740", VA = "0x104A3340")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x000095A0 File Offset: 0x000077A0
		[Token(Token = "0x170005B0")]
		[XmlIgnore]
		internal XmlSchemaContentProcessing ProcessContentsCorrect
		{
			[Token(Token = "0x60014F6")]
			[Address(RVA = "0x4A3320", Offset = "0x4A2720", VA = "0x104A3320")]
			get
			{
				return XmlSchemaContentProcessing.None;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005B1")]
		internal override string NameString
		{
			[Token(Token = "0x60014F7")]
			[Address(RVA = "0x4A3000", Offset = "0x4A2400", VA = "0x104A3000", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014F8")]
		[Address(RVA = "0x4A2F40", Offset = "0x4A2340", VA = "0x104A2F40")]
		internal void BuildNamespaceList(string targetNamespace)
		{
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014F9")]
		[Address(RVA = "0x4A2EC0", Offset = "0x4A22C0", VA = "0x104A2EC0")]
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000095B8 File Offset: 0x000077B8
		[Token(Token = "0x60014FA")]
		[Address(RVA = "0x4A2E80", Offset = "0x4A2280", VA = "0x104A2E80")]
		internal bool Allows(XmlQualifiedName qname)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAny" /> class.</summary>
		// Token: 0x060014FB RID: 5371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014FB")]
		[Address(RVA = "0x4A2FB0", Offset = "0x4A23B0", VA = "0x104A2FB0")]
		public XmlSchemaAny()
		{
		}

		// Token: 0x04000B99 RID: 2969
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B99")]
		private string ns;

		// Token: 0x04000B9A RID: 2970
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000B9A")]
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000B9B RID: 2971
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B9B")]
		private NamespaceList namespaceList;
	}
}
