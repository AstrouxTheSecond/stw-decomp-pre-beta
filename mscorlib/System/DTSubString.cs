using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000EE RID: 238
	[Token(Token = "0x20000EE")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct DTSubString
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x000080A0 File Offset: 0x000062A0
		[Token(Token = "0x170000BA")]
		internal char Item
		{
			[Token(Token = "0x60008B9")]
			[Address(RVA = "0x72D9A0", Offset = "0x72CDA0", VA = "0x1072D9A0")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x040003AF RID: 943
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003AF")]
		internal string s;

		// Token: 0x040003B0 RID: 944
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003B0")]
		internal int index;

		// Token: 0x040003B1 RID: 945
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B1")]
		internal int length;

		// Token: 0x040003B2 RID: 946
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003B2")]
		internal DTSubStringType type;

		// Token: 0x040003B3 RID: 947
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003B3")]
		internal int value;
	}
}
