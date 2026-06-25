using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000043")]
	public class NetworkReaderPooled : NetworkReader, IDisposable
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x61DF10", Offset = "0x61D310", VA = "0x1061DF10")]
		internal NetworkReaderPooled(byte[] bytes)
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x61DF20", Offset = "0x61D320", VA = "0x1061DF20")]
		internal NetworkReaderPooled(ArraySegment<byte> segment)
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x61DEC0", Offset = "0x61D2C0", VA = "0x1061DEC0", Slot = "4")]
		public void Dispose()
		{
		}
	}
}
