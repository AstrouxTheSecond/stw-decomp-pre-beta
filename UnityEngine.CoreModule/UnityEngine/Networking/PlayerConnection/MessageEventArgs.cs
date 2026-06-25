using System;
using Cpp2IlInjected;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x020001C1 RID: 449
	[Token(Token = "0x20001C1")]
	[Serializable]
	public class MessageEventArgs
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MessageEventArgs()
		{
		}

		// Token: 0x04000487 RID: 1159
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000487")]
		public int playerId;

		// Token: 0x04000488 RID: 1160
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000488")]
		public byte[] data;
	}
}
