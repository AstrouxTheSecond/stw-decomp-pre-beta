using System;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x0200025C RID: 604
	[Token(Token = "0x200025C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal sealed class CacheDict<TKey, TValue>
	{
		// Token: 0x06000B82 RID: 2946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0xC0CCB0", Offset = "0xC0C0B0", VA = "0x10C0CCB0")]
		internal CacheDict(int size)
		{
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00006210 File Offset: 0x00004410
		[Token(Token = "0x6000B83")]
		[Address(RVA = "0xC0CBE0", Offset = "0xC0BFE0", VA = "0x10C0CBE0")]
		private static int AlignSize(int size)
		{
			return 0;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00006228 File Offset: 0x00004428
		[Token(Token = "0x6000B84")]
		[Address(RVA = "0xC0CC10", Offset = "0xC0C010", VA = "0x10C0CC10")]
		internal bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B85")]
		[Address(RVA = "0xC0CAD0", Offset = "0xC0BED0", VA = "0x10C0CAD0")]
		internal void Add(TKey key, TValue value)
		{
		}

		// Token: 0x17000266 RID: 614
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000266")]
		internal TKey Item
		{
			[Token(Token = "0x6000B86")]
			[Address(RVA = "0xC0CD20", Offset = "0xC0C120", VA = "0x10C0CD20")]
			set
			{
			}
		}

		// Token: 0x04000424 RID: 1060
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000424")]
		private readonly int _mask;

		// Token: 0x04000425 RID: 1061
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000425")]
		private readonly CacheDict<TKey, TValue>.Entry[] _entries;

		// Token: 0x0200025D RID: 605
		[Token(Token = "0x200025D")]
		private sealed class Entry
		{
			// Token: 0x06000B87 RID: 2951 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B87")]
			[Address(RVA = "0x958540", Offset = "0x957940", VA = "0x10958540")]
			internal Entry(int hash, TKey key, TValue value)
			{
			}

			// Token: 0x04000426 RID: 1062
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000426")]
			internal readonly int _hash;

			// Token: 0x04000427 RID: 1063
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000427")]
			internal readonly TKey _key;

			// Token: 0x04000428 RID: 1064
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000428")]
			internal readonly TValue _value;
		}
	}
}
