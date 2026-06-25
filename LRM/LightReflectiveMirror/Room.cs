using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	[Serializable]
	public struct Room
	{
		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007A")]
		public string serverName;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400007B")]
		public int maxPlayers;

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400007C")]
		public string serverId;

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400007D")]
		public string serverData;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007E")]
		public int hostId;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400007F")]
		public List<int> clients;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000080")]
		public int currentPlayers;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000081")]
		public RelayAddress relayInfo;
	}
}
