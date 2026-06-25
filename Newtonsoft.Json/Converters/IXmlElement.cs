using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C6 RID: 198
	[Token(Token = "0x20000C6")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	internal interface IXmlElement : IXmlNode
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600048E RID: 1166
		[Token(Token = "0x170000F6")]
		bool IsEmpty { [Token(Token = "0x600048E")] [Address(Slot = "0")] get; }
	}
}
