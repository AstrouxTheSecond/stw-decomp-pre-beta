using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C5 RID: 197
	[Token(Token = "0x20000C5")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
	internal interface IXmlDocumentType : IXmlNode
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600048A RID: 1162
		[Token(Token = "0x170000F2")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		string Name { [Token(Token = "0x600048A")] [Address(Slot = "0")] [Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")] get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600048B RID: 1163
		[Token(Token = "0x170000F3")]
		string System { [Token(Token = "0x600048B")] [Address(Slot = "1")] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600048C RID: 1164
		[Token(Token = "0x170000F4")]
		string Public { [Token(Token = "0x600048C")] [Address(Slot = "2")] get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600048D RID: 1165
		[Token(Token = "0x170000F5")]
		string InternalSubset { [Token(Token = "0x600048D")] [Address(Slot = "3")] get; }
	}
}
