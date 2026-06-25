using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x0200047C RID: 1148
	[Token(Token = "0x200047C")]
	internal class LeaseSink : IMessageSink
	{
		// Token: 0x0600245B RID: 9307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600245B")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public LeaseSink(IMessageSink nextSink)
		{
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600245C")]
		[Address(RVA = "0x5F11F0", Offset = "0x5F05F0", VA = "0x105F11F0", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600245D")]
		[Address(RVA = "0x5F1020", Offset = "0x5F0420", VA = "0x105F1020", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600245E")]
		[Address(RVA = "0x5F1080", Offset = "0x5F0480", VA = "0x105F1080")]
		private void RenewLease(IMessage msg)
		{
		}

		// Token: 0x04001570 RID: 5488
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001570")]
		private IMessageSink _nextSink;
	}
}
