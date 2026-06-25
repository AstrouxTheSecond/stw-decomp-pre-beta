using System;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x0200005A RID: 90
	[Token(Token = "0x200005A")]
	internal class AsyncWriteRequest : AsyncReadOrWriteRequest
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x5D1FB0", Offset = "0x5D13B0", VA = "0x105D1FB0")]
		public AsyncWriteRequest(MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x5D1FC0", Offset = "0x5D13C0", VA = "0x105D1FC0", Slot = "4")]
		protected override AsyncOperationStatus Run(AsyncOperationStatus status)
		{
			return AsyncOperationStatus.Initialize;
		}
	}
}
