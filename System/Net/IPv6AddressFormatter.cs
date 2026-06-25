using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001CF RID: 463
	[Token(Token = "0x20001CF")]
	internal struct IPv6AddressFormatter
	{
		// Token: 0x06000A91 RID: 2705 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A91")]
		[Address(RVA = "0x73D5C0", Offset = "0x73C9C0", VA = "0x1073D5C0")]
		public IPv6AddressFormatter(ushort[] addr, long scopeId)
		{
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00005AC0 File Offset: 0x00003CC0
		[Token(Token = "0x6000A92")]
		[Address(RVA = "0x73D2F0", Offset = "0x73C6F0", VA = "0x1073D2F0")]
		private static ushort SwapUShort(ushort number)
		{
			return 0;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00005AD8 File Offset: 0x00003CD8
		[Token(Token = "0x6000A93")]
		[Address(RVA = "0x73D1C0", Offset = "0x73C5C0", VA = "0x1073D1C0")]
		private uint AsIPv4Int()
		{
			return 0U;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0x73D220", Offset = "0x73C620", VA = "0x1073D220")]
		private bool IsIPv4Compatible()
		{
			return default(bool);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00005B08 File Offset: 0x00003D08
		[Token(Token = "0x6000A95")]
		[Address(RVA = "0x73D290", Offset = "0x73C690", VA = "0x1073D290")]
		private bool IsIPv4Mapped()
		{
			return default(bool);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A96")]
		[Address(RVA = "0x73D310", Offset = "0x73C710", VA = "0x1073D310", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000739 RID: 1849
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000739")]
		private ushort[] address;

		// Token: 0x0400073A RID: 1850
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400073A")]
		private long scopeId;
	}
}
