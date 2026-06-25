using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	internal interface IDtdInfo
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001CE RID: 462
		[Token(Token = "0x17000062")]
		XmlQualifiedName Name { [Token(Token = "0x60001CE")] [Address(Slot = "0")] get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001CF RID: 463
		[Token(Token = "0x17000063")]
		string InternalDtdSubset { [Token(Token = "0x60001CF")] [Address(Slot = "1")] get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001D0 RID: 464
		[Token(Token = "0x17000064")]
		bool HasDefaultAttributes { [Token(Token = "0x60001D0")] [Address(Slot = "2")] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001D1 RID: 465
		[Token(Token = "0x17000065")]
		bool HasNonCDataAttributes { [Token(Token = "0x60001D1")] [Address(Slot = "3")] get; }

		// Token: 0x060001D2 RID: 466
		[Token(Token = "0x60001D2")]
		[Address(Slot = "4")]
		IDtdAttributeListInfo LookupAttributeList(string prefix, string localName);

		// Token: 0x060001D3 RID: 467
		[Token(Token = "0x60001D3")]
		[Address(Slot = "5")]
		IDtdEntityInfo LookupEntity(string name);
	}
}
