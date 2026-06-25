using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="all" /> element (compositor).</summary>
	// Token: 0x0200020D RID: 525
	[Token(Token = "0x200020D")]
	public class XmlSchemaAll : XmlSchemaGroupBase
	{
		/// <summary>Gets the collection of <see langword="XmlSchemaElement" /> elements contained within the <see langword="all" /> compositor.</summary>
		/// <returns>The collection of elements contained in <see langword="XmlSchemaAll" />.</returns>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005A3")]
		public override XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x60014DB")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x00009588 File Offset: 0x00007788
		[Token(Token = "0x170005A4")]
		internal override bool IsEmpty
		{
			[Token(Token = "0x60014DC")]
			[Address(RVA = "0x4A2B40", Offset = "0x4A1F40", VA = "0x104A2B40", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014DD")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0", Slot = "17")]
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAll" /> class.</summary>
		// Token: 0x060014DE RID: 5342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014DE")]
		[Address(RVA = "0x4A2AB0", Offset = "0x4A1EB0", VA = "0x104A2AB0")]
		public XmlSchemaAll()
		{
		}

		// Token: 0x04000B92 RID: 2962
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B92")]
		private XmlSchemaObjectCollection items;
	}
}
