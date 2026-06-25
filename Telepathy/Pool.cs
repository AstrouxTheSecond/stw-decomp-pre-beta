using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x200000B")]
	public class Pool<T>
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x950480", Offset = "0x94F880", VA = "0x10950480")]
		public Pool(Func<T> objectGenerator)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x950410", Offset = "0x94F810", VA = "0x10950410")]
		public T Take()
		{
			return null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x9503E0", Offset = "0x94F7E0", VA = "0x109503E0")]
		public void Return(T item)
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x9503B0", Offset = "0x94F7B0", VA = "0x109503B0")]
		public void Clear()
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x6F7780", Offset = "0x6F6B80", VA = "0x106F7780")]
		public int Count()
		{
			return 0;
		}

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001D")]
		private readonly Stack<T> objects;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001E")]
		private readonly Func<T> objectGenerator;
	}
}
