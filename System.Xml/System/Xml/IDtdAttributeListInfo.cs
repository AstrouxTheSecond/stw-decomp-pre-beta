using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	internal interface IDtdAttributeListInfo
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001D4 RID: 468
		[Token(Token = "0x17000066")]
		bool HasNonCDataAttributes { [Token(Token = "0x60001D4")] [Address(Slot = "0")] get; }

		// Token: 0x060001D5 RID: 469
		[Token(Token = "0x60001D5")]
		[Address(Slot = "1")]
		IDtdAttributeInfo LookupAttribute(string prefix, string localName);

		// Token: 0x060001D6 RID: 470
		[Token(Token = "0x60001D6")]
		[Address(Slot = "2")]
		IEnumerable<IDtdDefaultAttributeInfo> LookupDefaultAttributes();
	}
}
