using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI.Collections
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000047")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class IndexedSet<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0xF9C350", Offset = "0xF9B750", VA = "0x10F9C350", Slot = "11")]
		public void Add(T item)
		{
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0xF9C2B0", Offset = "0xF9B6B0", VA = "0x10F9C2B0")]
		public bool AddUnique(T item)
		{
			return default(bool);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0xF9C750", Offset = "0xF9BB50", VA = "0x10F9C750", Slot = "15")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0xF9C470", Offset = "0xF9B870", VA = "0x10F9C470", Slot = "16")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AA")]
		[Address(RVA = "0xF9C870", Offset = "0xF9BC70", VA = "0x10F9C870", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0xF9C3C0", Offset = "0xF9B7C0", VA = "0x10F9C3C0", Slot = "12")]
		public void Clear()
		{
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00003F30 File Offset: 0x00002130
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0xF9C410", Offset = "0xF9B810", VA = "0x10F9C410", Slot = "13")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0xF9C440", Offset = "0xF9B840", VA = "0x10F9C440", Slot = "14")]
		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00003F48 File Offset: 0x00002148
		[Token(Token = "0x17000144")]
		public int Count
		{
			[Token(Token = "0x60004AE")]
			[Address(RVA = "0xF9C930", Offset = "0xF9BD30", VA = "0x10F9C930", Slot = "9")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00003F60 File Offset: 0x00002160
		[Token(Token = "0x17000145")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60004AF")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00003F78 File Offset: 0x00002178
		[Token(Token = "0x60004B0")]
		[Address(RVA = "0xF9C4C0", Offset = "0xF9B8C0", VA = "0x10F9C4C0", Slot = "6")]
		public int IndexOf(T item)
		{
			return 0;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0xF9C510", Offset = "0xF9B910", VA = "0x10F9C510", Slot = "7")]
		public void Insert(int index, T item)
		{
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0xF9C610", Offset = "0xF9BA10", VA = "0x10F9C610", Slot = "8")]
		public void RemoveAt(int index)
		{
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000146")]
		public T Item
		{
			[Token(Token = "0x60004B3")]
			[Address(RVA = "0xF9C960", Offset = "0xF9BD60", VA = "0x10F9C960", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60004B4")]
			[Address(RVA = "0xF9C990", Offset = "0xF9BD90", VA = "0x10F9C990", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0xF9C560", Offset = "0xF9B960", VA = "0x10F9C560")]
		public void RemoveAll(Predicate<T> match)
		{
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0xF9C7C0", Offset = "0xF9BBC0", VA = "0x10F9C7C0")]
		public void Sort(Comparison<T> sortLayoutFunction)
		{
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B7")]
		[Address(RVA = "0xF9C8A0", Offset = "0xF9BCA0", VA = "0x10F9C8A0")]
		public IndexedSet()
		{
		}

		// Token: 0x04000269 RID: 617
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000190")]
		private readonly List<T> m_List;

		// Token: 0x0400026A RID: 618
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000191")]
		private Dictionary<T, int> m_Dictionary;
	}
}
