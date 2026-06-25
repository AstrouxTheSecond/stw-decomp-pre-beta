using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004BF RID: 1215
	[Token(Token = "0x20004BF")]
	[Serializable]
	internal class EnvoyTerminatorSink : IMessageSink
	{
		// Token: 0x06002583 RID: 9603 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002583")]
		[Address(RVA = "0x5EFB80", Offset = "0x5EEF80", VA = "0x105EFB80", Slot = "4")]
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002584")]
		[Address(RVA = "0x5EFB20", Offset = "0x5EEF20", VA = "0x105EFB20", Slot = "5")]
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002585")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EnvoyTerminatorSink()
		{
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002586")]
		[Address(RVA = "0x5EFBE0", Offset = "0x5EEFE0", VA = "0x105EFBE0")]
		static EnvoyTerminatorSink()
		{
		}

		// Token: 0x040015FC RID: 5628
		[Token(Token = "0x40015FC")]
		public static EnvoyTerminatorSink Instance;
	}
}
