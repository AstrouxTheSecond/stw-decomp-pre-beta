using System;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000059")]
	internal class AsyncReadRequest : AsyncReadOrWriteRequest
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x5D1FB0", Offset = "0x5D13B0", VA = "0x105D1FB0")]
		public AsyncReadRequest(MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x5D1F40", Offset = "0x5D1340", VA = "0x105D1F40", Slot = "4")]
		protected override AsyncOperationStatus Run(AsyncOperationStatus status)
		{
			return AsyncOperationStatus.Initialize;
		}
	}
}
