using System;
using System.Runtime.Remoting.Contexts;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004BA RID: 1210
	[Token(Token = "0x20004BA")]
	internal class ClientContextTerminatorSink : IMessageSink
	{
		// Token: 0x06002564 RID: 9572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002564")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ClientContextTerminatorSink(Context ctx)
		{
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002565")]
		[Address(RVA = "0x5E7EA0", Offset = "0x5E72A0", VA = "0x105E7EA0", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002566")]
		[Address(RVA = "0x5E7C10", Offset = "0x5E7010", VA = "0x105E7C10", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x040015F1 RID: 5617
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015F1")]
		private Context _context;
	}
}
