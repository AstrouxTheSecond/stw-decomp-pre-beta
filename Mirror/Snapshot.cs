using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x200004D")]
	public interface Snapshot
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002FF RID: 767
		// (set) Token: 0x06000300 RID: 768
		[Token(Token = "0x1700004F")]
		double remoteTime { [Token(Token = "0x60002CF")] [Address(Slot = "0")] get; [Token(Token = "0x60002D0")] [Address(Slot = "1")] set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000301 RID: 769
		// (set) Token: 0x06000302 RID: 770
		[Token(Token = "0x17000050")]
		double localTime { [Token(Token = "0x60002D1")] [Address(Slot = "2")] get; [Token(Token = "0x60002D2")] [Address(Slot = "3")] set; }
	}
}
