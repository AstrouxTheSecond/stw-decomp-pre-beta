using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000483 RID: 1155
	[Token(Token = "0x2000483")]
	internal class CrossContextChannel : IMessageSink
	{
		// Token: 0x06002496 RID: 9366 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002496")]
		[Address(RVA = "0x5EE810", Offset = "0x5EDC10", VA = "0x105EE810", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002497")]
		[Address(RVA = "0x5EE440", Offset = "0x5ED840", VA = "0x105EE440", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002498")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CrossContextChannel()
		{
		}

		// Token: 0x02000484 RID: 1156
		[Token(Token = "0x2000484")]
		private class ContextRestoreSink : IMessageSink
		{
			// Token: 0x06002499 RID: 9369 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002499")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			public ContextRestoreSink(IMessageSink next, Context context, IMessage call)
			{
			}

			// Token: 0x0600249A RID: 9370 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600249A")]
			[Address(RVA = "0x5EC110", Offset = "0x5EB510", VA = "0x105EC110", Slot = "4")]
			public IMessage SyncProcessMessage(IMessage msg)
			{
				return null;
			}

			// Token: 0x0600249B RID: 9371 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600249B")]
			[Address(RVA = "0x5EC0C0", Offset = "0x5EB4C0", VA = "0x105EC0C0", Slot = "5")]
			public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
			{
				return null;
			}

			// Token: 0x0400158E RID: 5518
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400158E")]
			private IMessageSink _next;

			// Token: 0x0400158F RID: 5519
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400158F")]
			private Context _context;

			// Token: 0x04001590 RID: 5520
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001590")]
			private IMessage _call;
		}
	}
}
