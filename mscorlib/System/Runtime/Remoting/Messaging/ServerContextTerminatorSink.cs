using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D7 RID: 1239
	[Token(Token = "0x20004D7")]
	internal class ServerContextTerminatorSink : IMessageSink
	{
		// Token: 0x06002636 RID: 9782 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002636")]
		[Address(RVA = "0x5FD4E0", Offset = "0x5FC8E0", VA = "0x105FD4E0", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002637")]
		[Address(RVA = "0x5FD430", Offset = "0x5FC830", VA = "0x105FD430", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002638")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ServerContextTerminatorSink()
		{
		}
	}
}
