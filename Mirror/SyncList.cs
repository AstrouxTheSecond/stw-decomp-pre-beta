using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x2000053")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class SyncList<T> : SyncObject, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x1700005C")]
		public int Count
		{
			[Token(Token = "0x6000304")]
			[Address(RVA = "0x875130", Offset = "0x874530", VA = "0x10875130", Slot = "25")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x1700005D")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000305")]
			[Address(RVA = "0x877240", Offset = "0x876640", VA = "0x10877240", Slot = "16")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600033A RID: 826 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000005")]
		public event SyncList<T>.SyncListChanged Callback
		{
			[Token(Token = "0x6000306")]
			[Address(RVA = "0x8771C0", Offset = "0x8765C0", VA = "0x108771C0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000307")]
			[Address(RVA = "0x8772E0", Offset = "0x8766E0", VA = "0x108772E0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000308")]
		[Address(RVA = "0x877180", Offset = "0x876580", VA = "0x10877180")]
		public SyncList()
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x877050", Offset = "0x876450", VA = "0x10877050")]
		public SyncList(IEqualityComparer<T> comparer)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x877100", Offset = "0x876500", VA = "0x10877100")]
		public SyncList(IList<T> objects, [Optional] IEqualityComparer<T> comparer)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x875A50", Offset = "0x874E50", VA = "0x10875A50", Slot = "4")]
		public override void ClearChanges()
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x876F70", Offset = "0x876370", VA = "0x10876F70", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x8756D0", Offset = "0x874AD0", VA = "0x108756D0")]
		private void AddOperation(SyncList<T>.Operation op, int itemIndex, T oldItem, T newItem, bool checkAccess)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x876720", Offset = "0x875B20", VA = "0x10876720", Slot = "5")]
		public override void OnSerializeAll(NetworkWriter writer)
		{
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x876990", Offset = "0x875D90", VA = "0x10876990", Slot = "6")]
		public override void OnSerializeDelta(NetworkWriter writer)
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x876220", Offset = "0x875620", VA = "0x10876220", Slot = "7")]
		public override void OnDeserializeAll(NetworkReader reader)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x876370", Offset = "0x875770", VA = "0x10876370", Slot = "8")]
		public override void OnDeserializeDelta(NetworkReader reader)
		{
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x8759B0", Offset = "0x874DB0", VA = "0x108759B0", Slot = "17")]
		public void Add(T item)
		{
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x875800", Offset = "0x874C00", VA = "0x10875800")]
		public void AddRange(IEnumerable<T> range)
		{
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x875A80", Offset = "0x874E80", VA = "0x10875A80", Slot = "18")]
		public void Clear()
		{
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x6000315")]
		[Address(RVA = "0x875AE0", Offset = "0x874EE0", VA = "0x10875AE0", Slot = "19")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x875B10", Offset = "0x874F10", VA = "0x10875B10", Slot = "20")]
		public void CopyTo(T[] array, int index)
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x875EF0", Offset = "0x8752F0", VA = "0x10875EF0", Slot = "12")]
		public int IndexOf(T item)
		{
			return 0;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x875D50", Offset = "0x875150", VA = "0x10875D50")]
		public int FindIndex(Predicate<T> match)
		{
			return 0;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x875E30", Offset = "0x875230", VA = "0x10875E30")]
		public T Find(Predicate<T> match)
		{
			return null;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600031A")]
		[Address(RVA = "0x875B60", Offset = "0x874F60", VA = "0x10875B60")]
		public List<T> FindAll(Predicate<T> match)
		{
			return null;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031B")]
		[Address(RVA = "0x8761B0", Offset = "0x8755B0", VA = "0x108761B0", Slot = "13")]
		public void Insert(int index, T item)
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031C")]
		[Address(RVA = "0x875FF0", Offset = "0x8753F0", VA = "0x10875FF0")]
		public void InsertRange(int index, IEnumerable<T> range)
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x600031D")]
		[Address(RVA = "0x876F20", Offset = "0x876320", VA = "0x10876F20", Slot = "21")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031E")]
		[Address(RVA = "0x876E70", Offset = "0x876270", VA = "0x10876E70", Slot = "14")]
		public void RemoveAt(int index)
		{
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x876AE0", Offset = "0x875EE0", VA = "0x10876AE0")]
		public int RemoveAll(Predicate<T> match)
		{
			return 0;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000354 RID: 852 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		public T Item
		{
			[Token(Token = "0x6000320")]
			[Address(RVA = "0x877290", Offset = "0x876690", VA = "0x10877290", Slot = "24")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000321")]
			[Address(RVA = "0x877360", Offset = "0x876760", VA = "0x10877360", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x6000322")]
		[Address(RVA = "0x875EA0", Offset = "0x8752A0", VA = "0x10875EA0")]
		public SyncList<T>.Enumerator GetEnumerator()
		{
			return default(SyncList<T>.Enumerator);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000323")]
		[Address(RVA = "0x876FE0", Offset = "0x8763E0", VA = "0x10876FE0", Slot = "22")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x876FE0", Offset = "0x8763E0", VA = "0x10876FE0", Slot = "23")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0400012B RID: 299
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		private readonly IList<T> objects;

		// Token: 0x0400012C RID: 300
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FD")]
		private readonly IEqualityComparer<T> comparer;

		// Token: 0x0400012D RID: 301
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FE")]
		[CompilerGenerated]
		private SyncList<T>.SyncListChanged Callback;

		// Token: 0x0400012E RID: 302
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FF")]
		private readonly List<SyncList<T>.Change> changes;

		// Token: 0x0400012F RID: 303
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000100")]
		private int changesAhead;

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x0600035A RID: 858
		[Token(Token = "0x2000084")]
		public delegate void SyncListChanged(SyncList<T>.Operation op, int itemIndex, T oldItem, T newItem);

		// Token: 0x0200006C RID: 108
		[Token(Token = "0x2000085")]
		public enum Operation : byte
		{
			// Token: 0x04000131 RID: 305
			[Token(Token = "0x4000170")]
			OP_ADD,
			// Token: 0x04000132 RID: 306
			[Token(Token = "0x4000171")]
			OP_CLEAR,
			// Token: 0x04000133 RID: 307
			[Token(Token = "0x4000172")]
			OP_INSERT,
			// Token: 0x04000134 RID: 308
			[Token(Token = "0x4000173")]
			OP_REMOVEAT,
			// Token: 0x04000135 RID: 309
			[Token(Token = "0x4000174")]
			OP_SET
		}

		// Token: 0x0200006D RID: 109
		[Token(Token = "0x2000086")]
		private struct Change
		{
			// Token: 0x04000136 RID: 310
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000175")]
			internal SyncList<T>.Operation operation;

			// Token: 0x04000137 RID: 311
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000176")]
			internal int index;

			// Token: 0x04000138 RID: 312
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000177")]
			internal T item;
		}

		// Token: 0x0200006E RID: 110
		[Token(Token = "0x2000087")]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600035D RID: 861 RVA: 0x000020B2 File Offset: 0x000002B2
			// (set) Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000064")]
			public T Current
			{
				[Token(Token = "0x6000404")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000405")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				[CompilerGenerated]
				private set
				{
				}
			}

			// Token: 0x0600035F RID: 863 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000406")]
			[Address(RVA = "0x870A60", Offset = "0x86FE60", VA = "0x10870A60")]
			public Enumerator(SyncList<T> list)
			{
			}

			// Token: 0x06000360 RID: 864 RVA: 0x00003300 File Offset: 0x00001500
			[Token(Token = "0x6000407")]
			[Address(RVA = "0x870910", Offset = "0x86FD10", VA = "0x10870910", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000361 RID: 865 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000408")]
			[Address(RVA = "0x870A20", Offset = "0x86FE20", VA = "0x10870A20", Slot = "8")]
			public void Reset()
			{
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000362 RID: 866 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000065")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000409")]
				[Address(RVA = "0x870A30", Offset = "0x86FE30", VA = "0x10870A30", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000363 RID: 867 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600040A")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x04000139 RID: 313
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000178")]
			private readonly SyncList<T> list;

			// Token: 0x0400013A RID: 314
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000179")]
			private int index;

			// Token: 0x0400013B RID: 315
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400017A")]
			[CompilerGenerated]
			private T <Current>k__BackingField;
		}
	}
}
