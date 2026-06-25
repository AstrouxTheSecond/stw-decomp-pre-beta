using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000092 RID: 146
	[Token(Token = "0x2000092")]
	internal interface IPlayerEditorConnectionNative
	{
		// Token: 0x0600048F RID: 1167
		[Token(Token = "0x600048F")]
		[Address(Slot = "0")]
		void Initialize();

		// Token: 0x06000490 RID: 1168
		[Token(Token = "0x6000490")]
		[Address(Slot = "1")]
		void DisconnectAll();

		// Token: 0x06000491 RID: 1169
		[Token(Token = "0x6000491")]
		[Address(Slot = "2")]
		void SendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06000492 RID: 1170
		[Token(Token = "0x6000492")]
		[Address(Slot = "3")]
		bool TrySendMessage(Guid messageId, byte[] data, int playerId);

		// Token: 0x06000493 RID: 1171
		[Token(Token = "0x6000493")]
		[Address(Slot = "4")]
		void Poll();

		// Token: 0x06000494 RID: 1172
		[Token(Token = "0x6000494")]
		[Address(Slot = "5")]
		void RegisterInternal(Guid messageId);

		// Token: 0x06000495 RID: 1173
		[Token(Token = "0x6000495")]
		[Address(Slot = "6")]
		void UnregisterInternal(Guid messageId);

		// Token: 0x06000496 RID: 1174
		[Token(Token = "0x6000496")]
		[Address(Slot = "7")]
		bool IsConnected();
	}
}
