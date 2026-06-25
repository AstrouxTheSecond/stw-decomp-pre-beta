using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D8 RID: 1240
	[Token(Token = "0x20004D8")]
	internal class ServerObjectTerminatorSink : IMessageSink
	{
		// Token: 0x06002639 RID: 9785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002639")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ServerObjectTerminatorSink(IMessageSink nextSink)
		{
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600263A")]
		[Address(RVA = "0x5FD880", Offset = "0x5FCC80", VA = "0x105FD880", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600263B")]
		[Address(RVA = "0x5FD6D0", Offset = "0x5FCAD0", VA = "0x105FD6D0", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x0400164B RID: 5707
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400164B")]
		private IMessageSink _nextSink;
	}
}
