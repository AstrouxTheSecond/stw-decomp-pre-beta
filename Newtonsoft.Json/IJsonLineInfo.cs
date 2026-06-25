using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	public interface IJsonLineInfo
	{
		// Token: 0x06000010 RID: 16
		[Token(Token = "0x6000010")]
		[Address(Slot = "0")]
		bool HasLineInfo();

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17
		[Token(Token = "0x17000001")]
		int LineNumber { [Token(Token = "0x6000011")] [Address(Slot = "1")] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18
		[Token(Token = "0x17000002")]
		int LinePosition { [Token(Token = "0x6000012")] [Address(Slot = "2")] get; }
	}
}
