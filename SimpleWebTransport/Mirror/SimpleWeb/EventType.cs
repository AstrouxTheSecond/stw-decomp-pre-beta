using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000010")]
	public enum EventType
	{
		// Token: 0x0400003B RID: 59
		[Token(Token = "0x4000039")]
		Connected,
		// Token: 0x0400003C RID: 60
		[Token(Token = "0x400003A")]
		Data,
		// Token: 0x0400003D RID: 61
		[Token(Token = "0x400003B")]
		Disconnected,
		// Token: 0x0400003E RID: 62
		[Token(Token = "0x400003C")]
		Error
	}
}
