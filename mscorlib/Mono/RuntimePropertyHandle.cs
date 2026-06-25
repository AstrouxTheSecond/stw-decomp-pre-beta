using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	internal struct RuntimePropertyHandle
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal RuntimePropertyHandle(IntPtr v)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x17000006")]
		public IntPtr Value
		{
			[Token(Token = "0x6000022")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x8A6600", Offset = "0x8A5A00", VA = "0x108A6600", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000006")]
		private IntPtr value;
	}
}
