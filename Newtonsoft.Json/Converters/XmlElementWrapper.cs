using System;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x2ACCF0", Offset = "0x2AC0F0", VA = "0x102ACCF0")]
		public XmlElementWrapper(XmlElement element)
		{
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x170000DE")]
		public bool IsEmpty
		{
			[Token(Token = "0x6000472")]
			[Address(RVA = "0x2ACDF0", Offset = "0x2AC1F0", VA = "0x102ACDF0", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000297 RID: 663
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000297")]
		private readonly XmlElement _element;
	}
}
