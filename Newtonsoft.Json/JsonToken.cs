using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200002A")]
	public enum JsonToken
	{
		// Token: 0x040000B6 RID: 182
		[Token(Token = "0x40000B6")]
		None,
		// Token: 0x040000B7 RID: 183
		[Token(Token = "0x40000B7")]
		StartObject,
		// Token: 0x040000B8 RID: 184
		[Token(Token = "0x40000B8")]
		StartArray,
		// Token: 0x040000B9 RID: 185
		[Token(Token = "0x40000B9")]
		StartConstructor,
		// Token: 0x040000BA RID: 186
		[Token(Token = "0x40000BA")]
		PropertyName,
		// Token: 0x040000BB RID: 187
		[Token(Token = "0x40000BB")]
		Comment,
		// Token: 0x040000BC RID: 188
		[Token(Token = "0x40000BC")]
		Raw,
		// Token: 0x040000BD RID: 189
		[Token(Token = "0x40000BD")]
		Integer,
		// Token: 0x040000BE RID: 190
		[Token(Token = "0x40000BE")]
		Float,
		// Token: 0x040000BF RID: 191
		[Token(Token = "0x40000BF")]
		String,
		// Token: 0x040000C0 RID: 192
		[Token(Token = "0x40000C0")]
		Boolean,
		// Token: 0x040000C1 RID: 193
		[Token(Token = "0x40000C1")]
		Null,
		// Token: 0x040000C2 RID: 194
		[Token(Token = "0x40000C2")]
		Undefined,
		// Token: 0x040000C3 RID: 195
		[Token(Token = "0x40000C3")]
		EndObject,
		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x40000C4")]
		EndArray,
		// Token: 0x040000C5 RID: 197
		[Token(Token = "0x40000C5")]
		EndConstructor,
		// Token: 0x040000C6 RID: 198
		[Token(Token = "0x40000C6")]
		Date,
		// Token: 0x040000C7 RID: 199
		[Token(Token = "0x40000C7")]
		Bytes
	}
}
