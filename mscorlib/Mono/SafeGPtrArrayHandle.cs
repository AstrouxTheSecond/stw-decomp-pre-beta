using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct SafeGPtrArrayHandle : IDisposable
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x692E20", Offset = "0x692220", VA = "0x10692E20")]
		internal SafeGPtrArrayHandle(IntPtr ptr)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x8A6170", Offset = "0x8A5570", VA = "0x108A6170", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x17000009")]
		internal int Length
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x8A6220", Offset = "0x8A5620", VA = "0x108A6220")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x1700000A")]
		internal IntPtr Item
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x8A6210", Offset = "0x8A5610", VA = "0x108A6210")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000037")]
		private RuntimeGPtrArrayHandle handle;
	}
}
