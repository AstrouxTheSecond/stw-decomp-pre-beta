using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="choice" /> element (compositor) from the XML Schema as specified by the World Wide Web Consortium (W3C). The <see langword="choice" /> allows only one of its children to appear in an instance. </summary>
	// Token: 0x02000216 RID: 534
	[Token(Token = "0x2000216")]
	public class XmlSchemaChoice : XmlSchemaGroupBase
	{
		/// <summary>Gets the collection of the elements contained with the compositor (<see langword="choice" />): <see langword="XmlSchemaElement" />, <see langword="XmlSchemaGroupRef" />, <see langword="XmlSchemaChoice" />, <see langword="XmlSchemaSequence" />, or <see langword="XmlSchemaAny" />.</summary>
		/// <returns>The collection of elements contained within <see langword="XmlSchemaChoice" />.</returns>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005D0")]
		public override XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x600153D")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x00009678 File Offset: 0x00007878
		[Token(Token = "0x170005D1")]
		internal override bool IsEmpty
		{
			[Token(Token = "0x600153E")]
			[Address(RVA = "0x4A3940", Offset = "0x4A2D40", VA = "0x104A3940", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600153F")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0", Slot = "17")]
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" /> class.</summary>
		// Token: 0x06001540 RID: 5440 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001540")]
		[Address(RVA = "0x4A38B0", Offset = "0x4A2CB0", VA = "0x104A38B0")]
		public XmlSchemaChoice()
		{
		}

		// Token: 0x04000BB5 RID: 2997
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BB5")]
		private XmlSchemaObjectCollection items;
	}
}
