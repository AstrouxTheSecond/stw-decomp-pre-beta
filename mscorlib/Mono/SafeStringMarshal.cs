using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	internal struct SafeStringMarshal : IDisposable
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x8A6960", Offset = "0x8A5D60", VA = "0x108A6960")]
		public static IntPtr StringToUtf8(string str)
		{
			return 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x8A6950", Offset = "0x8A5D50", VA = "0x108A6950")]
		public static void GFree(IntPtr ptr)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x8A6970", Offset = "0x8A5D70", VA = "0x108A6970")]
		public SafeStringMarshal(string str)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x1700000B")]
		public IntPtr Value
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x8A69B0", Offset = "0x8A5DB0", VA = "0x108A69B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x8A6900", Offset = "0x8A5D00", VA = "0x108A6900", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000038")]
		private readonly string str;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000039")]
		private IntPtr marshaled_string;
	}
}
