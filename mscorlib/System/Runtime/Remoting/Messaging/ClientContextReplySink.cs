using System;
using System.Runtime.Remoting.Contexts;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004BB RID: 1211
	[Token(Token = "0x20004BB")]
	internal class ClientContextReplySink : IMessageSink
	{
		// Token: 0x06002567 RID: 9575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002567")]
		[Address(RVA = "0x5E7BE0", Offset = "0x5E6FE0", VA = "0x105E7BE0")]
		public ClientContextReplySink(Context ctx, IMessageSink replySink)
		{
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002568")]
		[Address(RVA = "0x5E7B10", Offset = "0x5E6F10", VA = "0x105E7B10", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002569")]
		[Address(RVA = "0x5E7AC0", Offset = "0x5E6EC0", VA = "0x105E7AC0", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x040015F2 RID: 5618
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015F2")]
		private IMessageSink _replySink;

		// Token: 0x040015F3 RID: 5619
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015F3")]
		private Context _context;
	}
}
