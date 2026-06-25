using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public class BiDictionary<TFirst, TSecond>
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x86DA90", Offset = "0x86CE90", VA = "0x1086DA90")]
		public void Add(TFirst first, TSecond second)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x86DEE0", Offset = "0x86D2E0", VA = "0x1086DEE0")]
		public bool TryGetByFirst(TFirst first, out TSecond second)
		{
			return default(bool);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x86DE20", Offset = "0x86D220", VA = "0x1086DE20")]
		public void Remove(TFirst first)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x86DD30", Offset = "0x86D130", VA = "0x1086DD30")]
		public ICollection<TFirst> GetAllKeys()
		{
			return null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x86DF30", Offset = "0x86D330", VA = "0x1086DF30")]
		public bool TryGetBySecond(TSecond second, out TFirst first)
		{
			return default(bool);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x86DD80", Offset = "0x86D180", VA = "0x1086DD80")]
		public TSecond GetByFirst(TFirst first)
		{
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x86DDD0", Offset = "0x86D1D0", VA = "0x1086DDD0")]
		public TFirst GetBySecond(TSecond second)
		{
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x86DF80", Offset = "0x86D380", VA = "0x1086DF80")]
		public BiDictionary()
		{
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000B")]
		private IDictionary<TFirst, TSecond> firstToSecond;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000C")]
		private IDictionary<TSecond, TFirst> secondToFirst;
	}
}
