using System;
using System.Collections.Generic;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C7 RID: 199
	[Token(Token = "0x20000C7")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
	internal interface IXmlNode
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600048F RID: 1167
		[Token(Token = "0x170000F7")]
		XmlNodeType NodeType { [Token(Token = "0x600048F")] [Address(Slot = "0")] get; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000490 RID: 1168
		[Token(Token = "0x170000F8")]
		string LocalName { [Token(Token = "0x6000490")] [Address(Slot = "1")] get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000491 RID: 1169
		[Token(Token = "0x170000F9")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		List<IXmlNode> ChildNodes { [Token(Token = "0x6000491")] [Address(Slot = "2")] [Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")] get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000492 RID: 1170
		[Token(Token = "0x170000FA")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		List<IXmlNode> Attributes { [Token(Token = "0x6000492")] [Address(Slot = "3")] [Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")] get; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000493 RID: 1171
		[Token(Token = "0x170000FB")]
		IXmlNode ParentNode { [Token(Token = "0x6000493")] [Address(Slot = "4")] get; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000494 RID: 1172
		[Token(Token = "0x170000FC")]
		string Value { [Token(Token = "0x6000494")] [Address(Slot = "5")] get; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000495 RID: 1173
		[Token(Token = "0x170000FD")]
		string NamespaceUri { [Token(Token = "0x6000495")] [Address(Slot = "6")] get; }
	}
}
