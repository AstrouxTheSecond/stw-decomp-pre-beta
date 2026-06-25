using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000042")]
	[Obsolete]
	public sealed class PooledNetworkReader : NetworkReaderPooled
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x61DF10", Offset = "0x61D310", VA = "0x1061DF10")]
		internal PooledNetworkReader(byte[] bytes)
		{
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x61DF20", Offset = "0x61D320", VA = "0x1061DF20")]
		internal PooledNetworkReader(ArraySegment<byte> segment)
		{
		}
	}
}
