using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000495 RID: 1173
	[Token(Token = "0x2000495")]
	internal class AsyncRequest
	{
		// Token: 0x060024D3 RID: 9427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024D3")]
		[Address(RVA = "0x5E7BE0", Offset = "0x5E6FE0", VA = "0x105E7BE0")]
		public AsyncRequest(IMessage msgRequest, IMessageSink replySink)
		{
		}

		// Token: 0x0400159F RID: 5535
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400159F")]
		internal IMessageSink ReplySink;

		// Token: 0x040015A0 RID: 5536
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015A0")]
		internal IMessage MsgRequest;
	}
}
