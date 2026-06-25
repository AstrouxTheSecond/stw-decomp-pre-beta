using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000052")]
	internal class AsyncProtocolResult
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x1700001C")]
		public int UserResult
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public ExceptionDispatchInfo Error
		{
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public AsyncProtocolResult(int result)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
		public AsyncProtocolResult(ExceptionDispatchInfo error)
		{
		}

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A9")]
		[CompilerGenerated]
		private readonly int <UserResult>k__BackingField;

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AA")]
		[CompilerGenerated]
		private readonly ExceptionDispatchInfo <Error>k__BackingField;
	}
}
