using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	public enum WriteState
	{
		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		Error,
		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		Closed,
		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		Object,
		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		Array,
		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		Constructor,
		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		Property,
		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		Start
	}
}
