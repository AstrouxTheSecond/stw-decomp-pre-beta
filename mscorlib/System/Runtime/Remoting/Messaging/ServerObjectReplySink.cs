using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D9 RID: 1241
	[Token(Token = "0x20004D9")]
	internal class ServerObjectReplySink : IMessageSink
	{
		// Token: 0x0600263C RID: 9788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600263C")]
		[Address(RVA = "0x5E7BE0", Offset = "0x5E6FE0", VA = "0x105E7BE0")]
		public ServerObjectReplySink(ServerIdentity identity, IMessageSink replySink)
		{
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600263D")]
		[Address(RVA = "0x5FD630", Offset = "0x5FCA30", VA = "0x105FD630", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600263E")]
		[Address(RVA = "0x5FD5E0", Offset = "0x5FC9E0", VA = "0x105FD5E0", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x0400164C RID: 5708
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400164C")]
		private IMessageSink _replySink;

		// Token: 0x0400164D RID: 5709
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400164D")]
		private ServerIdentity _identity;
	}
}
