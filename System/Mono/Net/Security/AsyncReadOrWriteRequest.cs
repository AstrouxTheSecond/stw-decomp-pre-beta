using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000058")]
	internal abstract class AsyncReadOrWriteRequest : AsyncProtocolRequest
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		protected BufferOffsetSize UserBuffer
		{
			[Token(Token = "0x6000146")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000023")]
		protected int CurrentSize
		{
			[Token(Token = "0x6000147")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000148")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x5D1EA0", Offset = "0x5D12A0", VA = "0x105D1EA0")]
		public AsyncReadOrWriteRequest(MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x5D1E30", Offset = "0x5D1230", VA = "0x105D1E30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000C6")]
		[CompilerGenerated]
		private readonly BufferOffsetSize <UserBuffer>k__BackingField;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C7")]
		[CompilerGenerated]
		private int <CurrentSize>k__BackingField;
	}
}
