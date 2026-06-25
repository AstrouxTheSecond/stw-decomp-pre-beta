using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000469 RID: 1129
	[Token(Token = "0x2000469")]
	internal class DisposerReplySink : IMessageSink
	{
		// Token: 0x060023F2 RID: 9202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023F2")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public DisposerReplySink(IMessageSink next, IDisposable disposable)
		{
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F3")]
		[Address(RVA = "0x5EF230", Offset = "0x5EE630", VA = "0x105EF230", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60023F4")]
		[Address(RVA = "0x5EF1E0", Offset = "0x5EE5E0", VA = "0x105EF1E0", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x0400153E RID: 5438
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400153E")]
		private IMessageSink _next;

		// Token: 0x0400153F RID: 5439
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400153F")]
		private IDisposable _disposable;
	}
}
