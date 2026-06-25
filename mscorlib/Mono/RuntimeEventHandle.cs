using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal struct RuntimeEventHandle
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal RuntimeEventHandle(IntPtr v)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x17000005")]
		public IntPtr Value
		{
			[Token(Token = "0x600001E")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x8A6090", Offset = "0x8A5490", VA = "0x108A6090", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000005")]
		private IntPtr value;
	}
}
