using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000DB RID: 219
	[Token(Token = "0x20000DB")]
	internal enum BsonType : sbyte
	{
		// Token: 0x040002B0 RID: 688
		[Token(Token = "0x40002B0")]
		Number = 1,
		// Token: 0x040002B1 RID: 689
		[Token(Token = "0x40002B1")]
		String,
		// Token: 0x040002B2 RID: 690
		[Token(Token = "0x40002B2")]
		Object,
		// Token: 0x040002B3 RID: 691
		[Token(Token = "0x40002B3")]
		Array,
		// Token: 0x040002B4 RID: 692
		[Token(Token = "0x40002B4")]
		Binary,
		// Token: 0x040002B5 RID: 693
		[Token(Token = "0x40002B5")]
		Undefined,
		// Token: 0x040002B6 RID: 694
		[Token(Token = "0x40002B6")]
		Oid,
		// Token: 0x040002B7 RID: 695
		[Token(Token = "0x40002B7")]
		Boolean,
		// Token: 0x040002B8 RID: 696
		[Token(Token = "0x40002B8")]
		Date,
		// Token: 0x040002B9 RID: 697
		[Token(Token = "0x40002B9")]
		Null,
		// Token: 0x040002BA RID: 698
		[Token(Token = "0x40002BA")]
		Regex,
		// Token: 0x040002BB RID: 699
		[Token(Token = "0x40002BB")]
		Reference,
		// Token: 0x040002BC RID: 700
		[Token(Token = "0x40002BC")]
		Code,
		// Token: 0x040002BD RID: 701
		[Token(Token = "0x40002BD")]
		Symbol,
		// Token: 0x040002BE RID: 702
		[Token(Token = "0x40002BE")]
		CodeWScope,
		// Token: 0x040002BF RID: 703
		[Token(Token = "0x40002BF")]
		Integer,
		// Token: 0x040002C0 RID: 704
		[Token(Token = "0x40002C0")]
		TimeStamp,
		// Token: 0x040002C1 RID: 705
		[Token(Token = "0x40002C1")]
		Long,
		// Token: 0x040002C2 RID: 706
		[Token(Token = "0x40002C2")]
		MinKey = -1,
		// Token: 0x040002C3 RID: 707
		[Token(Token = "0x40002C3")]
		MaxKey = 127
	}
}
