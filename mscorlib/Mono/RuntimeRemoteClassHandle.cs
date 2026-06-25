using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	internal struct RuntimeRemoteClassHandle
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x17000002")]
		internal RuntimeClassHandle ProxyClass
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x659F00", Offset = "0x659300", VA = "0x10659F00")]
			get
			{
				return default(RuntimeClassHandle);
			}
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000003")]
		private unsafe RuntimeStructs.RemoteClass* value;
	}
}
