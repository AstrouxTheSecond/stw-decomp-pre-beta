using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	internal interface IDtdAttributeInfo
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001D7 RID: 471
		[Token(Token = "0x17000067")]
		string Prefix { [Token(Token = "0x60001D7")] [Address(Slot = "0")] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D8 RID: 472
		[Token(Token = "0x17000068")]
		string LocalName { [Token(Token = "0x60001D8")] [Address(Slot = "1")] get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D9 RID: 473
		[Token(Token = "0x17000069")]
		int LineNumber { [Token(Token = "0x60001D9")] [Address(Slot = "2")] get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001DA RID: 474
		[Token(Token = "0x1700006A")]
		int LinePosition { [Token(Token = "0x60001DA")] [Address(Slot = "3")] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001DB RID: 475
		[Token(Token = "0x1700006B")]
		bool IsNonCDataType { [Token(Token = "0x60001DB")] [Address(Slot = "4")] get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001DC RID: 476
		[Token(Token = "0x1700006C")]
		bool IsDeclaredInExternal { [Token(Token = "0x60001DC")] [Address(Slot = "5")] get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001DD RID: 477
		[Token(Token = "0x1700006D")]
		bool IsXmlAttribute { [Token(Token = "0x60001DD")] [Address(Slot = "6")] get; }
	}
}
