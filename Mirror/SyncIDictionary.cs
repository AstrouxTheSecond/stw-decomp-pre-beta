using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x2000051")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class SyncIDictionary<TKey, TValue> : SyncObject, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x17000053")]
		public int Count
		{
			[Token(Token = "0x60002E1")]
			[Address(RVA = "0x875130", Offset = "0x874530", VA = "0x10875130", Slot = "32")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x17000054")]
		public bool IsReadOnly
		{
			[Token(Token = "0x60002E2")]
			[Address(RVA = "0x875180", Offset = "0x874580", VA = "0x10875180", Slot = "19")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000313 RID: 787 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000314 RID: 788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000004")]
		public event SyncIDictionary<TKey, TValue>.SyncDictionaryChanged Callback
		{
			[Token(Token = "0x60002E3")]
			[Address(RVA = "0x8750B0", Offset = "0x8744B0", VA = "0x108750B0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60002E4")]
			[Address(RVA = "0x875220", Offset = "0x874620", VA = "0x10875220")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x874EF0", Offset = "0x8742F0", VA = "0x10874EF0", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000316 RID: 790 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000055")]
		public ICollection<TKey> Keys
		{
			[Token(Token = "0x60002E6")]
			[Address(RVA = "0x874F60", Offset = "0x874360", VA = "0x10874F60", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000317 RID: 791 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000056")]
		public ICollection<TValue> Values
		{
			[Token(Token = "0x60002E7")]
			[Address(RVA = "0x874FB0", Offset = "0x8743B0", VA = "0x10874FB0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000318 RID: 792 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000057")]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x60002E8")]
			[Address(RVA = "0x874F60", Offset = "0x874360", VA = "0x10874F60", Slot = "30")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000319 RID: 793 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000058")]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[Token(Token = "0x60002E9")]
			[Address(RVA = "0x874FB0", Offset = "0x8743B0", VA = "0x10874FB0", Slot = "31")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0x874290", Offset = "0x873690", VA = "0x10874290", Slot = "4")]
		public override void ClearChanges()
		{
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0x875050", Offset = "0x874450", VA = "0x10875050")]
		public SyncIDictionary(IDictionary<TKey, TValue> objects)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x8740C0", Offset = "0x8734C0", VA = "0x108740C0")]
		private void AddOperation(SyncIDictionary<TKey, TValue>.Operation op, TKey key, TValue item, bool checkAccess)
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x874A40", Offset = "0x873E40", VA = "0x10874A40", Slot = "5")]
		public override void OnSerializeAll(NetworkWriter writer)
		{
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x874C90", Offset = "0x874090", VA = "0x10874C90", Slot = "6")]
		public override void OnSerializeDelta(NetworkWriter writer)
		{
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x874650", Offset = "0x873A50", VA = "0x10874650", Slot = "7")]
		public override void OnDeserializeAll(NetworkReader reader)
		{
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x8747C0", Offset = "0x873BC0", VA = "0x108747C0", Slot = "8")]
		public override void OnDeserializeDelta(NetworkReader reader)
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x8742C0", Offset = "0x8736C0", VA = "0x108742C0", Slot = "21")]
		public void Clear()
		{
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x874320", Offset = "0x873720", VA = "0x10874320", Slot = "27")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x874DB0", Offset = "0x8741B0", VA = "0x10874DB0", Slot = "16")]
		public bool Remove(TKey key)
		{
			return default(bool);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000324 RID: 804 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public TValue Item
		{
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0x8751D0", Offset = "0x8745D0", VA = "0x108751D0", Slot = "29")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x8752A0", Offset = "0x8746A0", VA = "0x108752A0", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x875000", Offset = "0x874400", VA = "0x10875000", Slot = "28")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x874220", Offset = "0x873620", VA = "0x10874220", Slot = "15")]
		public void Add(TKey key, TValue value)
		{
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x8741F0", Offset = "0x8735F0", VA = "0x108741F0", Slot = "20")]
		public void Add(KeyValuePair<TKey, TValue> item)
		{
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0x874370", Offset = "0x873770", VA = "0x10874370", Slot = "22")]
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return default(bool);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x8743F0", Offset = "0x8737F0", VA = "0x108743F0", Slot = "23")]
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x874E70", Offset = "0x874270", VA = "0x10874E70", Slot = "24")]
		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			return default(bool);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x874600", Offset = "0x873A00", VA = "0x10874600", Slot = "25")]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x874600", Offset = "0x873A00", VA = "0x10874600", Slot = "26")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F8")]
		protected readonly IDictionary<TKey, TValue> objects;

		// Token: 0x04000120 RID: 288
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F9")]
		[CompilerGenerated]
		private SyncIDictionary<TKey, TValue>.SyncDictionaryChanged Callback;

		// Token: 0x04000121 RID: 289
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FA")]
		private readonly List<SyncIDictionary<TKey, TValue>.Change> changes;

		// Token: 0x04000122 RID: 290
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FB")]
		private int changesAhead;

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x0600032F RID: 815
		[Token(Token = "0x2000081")]
		public delegate void SyncDictionaryChanged(SyncIDictionary<TKey, TValue>.Operation op, TKey key, TValue item);

		// Token: 0x02000067 RID: 103
		[Token(Token = "0x2000082")]
		public enum Operation : byte
		{
			// Token: 0x04000124 RID: 292
			[Token(Token = "0x4000168")]
			OP_ADD,
			// Token: 0x04000125 RID: 293
			[Token(Token = "0x4000169")]
			OP_CLEAR,
			// Token: 0x04000126 RID: 294
			[Token(Token = "0x400016A")]
			OP_REMOVE,
			// Token: 0x04000127 RID: 295
			[Token(Token = "0x400016B")]
			OP_SET
		}

		// Token: 0x02000068 RID: 104
		[Token(Token = "0x2000083")]
		private struct Change
		{
			// Token: 0x04000128 RID: 296
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400016C")]
			internal SyncIDictionary<TKey, TValue>.Operation operation;

			// Token: 0x04000129 RID: 297
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400016D")]
			internal TKey key;

			// Token: 0x0400012A RID: 298
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400016E")]
			internal TValue item;
		}
	}
}
