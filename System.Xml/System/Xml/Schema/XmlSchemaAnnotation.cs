using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="annotation" /> element.</summary>
	// Token: 0x0200020F RID: 527
	[Token(Token = "0x200020F")]
	public class XmlSchemaAnnotation : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A9")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x48710", Offset = "0x47B10")]
		public string Id
		{
			[Token(Token = "0x60014EA")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014EB")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets the <see langword="Items" /> collection that is used to store the <see langword="appinfo" /> and <see langword="documentation" /> child elements.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of <see langword="appinfo" /> and <see langword="documentation" /> child elements.</returns>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005AA")]
		public XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x60014EC")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005AB")]
		[XmlIgnore]
		internal override string IdAttribute
		{
			[Token(Token = "0x60014ED")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014EE")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014EF")]
		[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10", Slot = "9")]
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAnnotation" /> class.</summary>
		// Token: 0x060014F0 RID: 5360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014F0")]
		[Address(RVA = "0x4A2B80", Offset = "0x4A1F80", VA = "0x104A2B80")]
		public XmlSchemaAnnotation()
		{
		}

		// Token: 0x04000B96 RID: 2966
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B96")]
		private string id;

		// Token: 0x04000B97 RID: 2967
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B97")]
		private XmlSchemaObjectCollection items;

		// Token: 0x04000B98 RID: 2968
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B98")]
		private XmlAttribute[] moreAttributes;
	}
}
