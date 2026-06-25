using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C4 RID: 196
	[Token(Token = "0x20000C4")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
	internal interface IXmlDeclaration : IXmlNode
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000487 RID: 1159
		[Token(Token = "0x170000EF")]
		string Version { [Token(Token = "0x6000487")] [Address(Slot = "0")] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000488 RID: 1160
		[Token(Token = "0x170000F0")]
		string Encoding { [Token(Token = "0x6000488")] [Address(Slot = "1")] get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000489 RID: 1161
		[Token(Token = "0x170000F1")]
		string Standalone { [Token(Token = "0x6000489")] [Address(Slot = "2")] get; }
	}
}
