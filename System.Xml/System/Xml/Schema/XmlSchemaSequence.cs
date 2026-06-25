using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="sequence" /> element (compositor) from the XML Schema as specified by the World Wide Web Consortium (W3C). The <see langword="sequence" /> requires the elements in the group to appear in the specified sequence within the containing element.</summary>
	// Token: 0x02000252 RID: 594
	[Token(Token = "0x2000252")]
	public class XmlSchemaSequence : XmlSchemaGroupBase
	{
		/// <summary>The elements contained within the compositor. Collection of <see cref="T:System.Xml.Schema.XmlSchemaElement" />, <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" />, <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaSequence" />, or <see cref="T:System.Xml.Schema.XmlSchemaAny" />.</summary>
		/// <returns>The elements contained within the compositor.</returns>
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000676")]
		public override XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x60016E0")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00009C00 File Offset: 0x00007E00
		[Token(Token = "0x17000677")]
		internal override bool IsEmpty
		{
			[Token(Token = "0x60016E1")]
			[Address(RVA = "0x4A2B40", Offset = "0x4A1F40", VA = "0x104A2B40", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016E2")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0", Slot = "17")]
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> class.</summary>
		// Token: 0x060016E3 RID: 5859 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016E3")]
		[Address(RVA = "0x4B2DA0", Offset = "0x4B21A0", VA = "0x104B2DA0")]
		public XmlSchemaSequence()
		{
		}

		// Token: 0x04000C6D RID: 3181
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C6D")]
		private XmlSchemaObjectCollection items;
	}
}
