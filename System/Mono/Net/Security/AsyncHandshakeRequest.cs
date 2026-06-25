using System;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	internal class AsyncHandshakeRequest : AsyncProtocolRequest
	{
		// Token: 0x06000144 RID: 324 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x5D1A20", Offset = "0x5D0E20", VA = "0x105D1A20")]
		public AsyncHandshakeRequest(MobileAuthenticatedStream parent, bool sync)
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x5D19F0", Offset = "0x5D0DF0", VA = "0x105D19F0", Slot = "4")]
		protected override AsyncOperationStatus Run(AsyncOperationStatus status)
		{
			return AsyncOperationStatus.Initialize;
		}
	}
}
