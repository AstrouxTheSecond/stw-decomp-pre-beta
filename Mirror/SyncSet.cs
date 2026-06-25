using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000071 RID: 113
	[Token(Token = "0x2000055")]
	public class SyncSet<T> : SyncObject, ISet<T>, ICollection<T>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x1700005F")]
		public int Count
		{
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x875130", Offset = "0x874530", VA = "0x10875130", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x17000060")]
		public bool IsReadOnly
		{
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x878CE0", Offset = "0x8780E0", VA = "0x10878CE0", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000371 RID: 881 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000372 RID: 882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000006")]
		public event SyncSet<T>.SyncSetChanged Callback
		{
			[Token(Token = "0x600032E")]
			[Address(RVA = "0x8750B0", Offset = "0x8744B0", VA = "0x108750B0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600032F")]
			[Address(RVA = "0x875220", Offset = "0x874620", VA = "0x10875220")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x878C80", Offset = "0x878080", VA = "0x10878C80")]
		public SyncSet(ISet<T> objects)
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x878760", Offset = "0x877B60", VA = "0x10878760", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x877930", Offset = "0x876D30", VA = "0x10877930", Slot = "4")]
		public override void ClearChanges()
		{
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x8777B0", Offset = "0x876BB0", VA = "0x108777B0")]
		private void AddOperation(SyncSet<T>.Operation op, T item, bool checkAccess)
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x877780", Offset = "0x876B80", VA = "0x10877780")]
		private void AddOperation(SyncSet<T>.Operation op, bool checkAccess)
		{
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x878390", Offset = "0x877790", VA = "0x10878390", Slot = "5")]
		public override void OnSerializeAll(NetworkWriter writer)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x8785B0", Offset = "0x8779B0", VA = "0x108785B0", Slot = "6")]
		public override void OnSerializeDelta(NetworkWriter writer)
		{
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x878080", Offset = "0x877480", VA = "0x10878080", Slot = "7")]
		public override void OnDeserializeAll(NetworkReader reader)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x8781D0", Offset = "0x8775D0", VA = "0x108781D0", Slot = "8")]
		public override void OnDeserializeDelta(NetworkReader reader)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x8778C0", Offset = "0x876CC0", VA = "0x108778C0", Slot = "10")]
		public bool Add(T item)
		{
			return default(bool);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x878A20", Offset = "0x877E20", VA = "0x10878A20", Slot = "19")]
		void ICollection<!0>.Add(T item)
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x877960", Offset = "0x876D60", VA = "0x10877960", Slot = "20")]
		public void Clear()
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x8779C0", Offset = "0x876DC0", VA = "0x108779C0", Slot = "21")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x875B10", Offset = "0x874F10", VA = "0x10875B10", Slot = "22")]
		public void CopyTo(T[] array, int index)
		{
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x8786F0", Offset = "0x877AF0", VA = "0x108786F0", Slot = "23")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x874600", Offset = "0x873A00", VA = "0x10874600", Slot = "24")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x878A90", Offset = "0x877E90", VA = "0x10878A90", Slot = "25")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x877A10", Offset = "0x876E10", VA = "0x10877A10", Slot = "26")]
		public void ExceptWith(IEnumerable<T> other)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x877E80", Offset = "0x877280", VA = "0x10877E80", Slot = "27")]
		public void IntersectWith(IEnumerable<T> other)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x877BF0", Offset = "0x876FF0", VA = "0x10877BF0")]
		private void IntersectWithSet(ISet<T> otherSet)
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x877F40", Offset = "0x877340", VA = "0x10877F40", Slot = "14")]
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x877F90", Offset = "0x877390", VA = "0x10877F90", Slot = "13")]
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x877FE0", Offset = "0x8773E0", VA = "0x10877FE0", Slot = "11")]
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x878030", Offset = "0x877430", VA = "0x10878030", Slot = "12")]
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x8786A0", Offset = "0x877AA0", VA = "0x108786A0", Slot = "15")]
		public bool Overlaps(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x8787D0", Offset = "0x877BD0", VA = "0x108787D0", Slot = "16")]
		public bool SetEquals(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x878820", Offset = "0x877C20", VA = "0x10878820", Slot = "28")]
		public void SymmetricExceptWith(IEnumerable<T> other)
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x878AC0", Offset = "0x877EC0", VA = "0x10878AC0", Slot = "29")]
		public void UnionWith(IEnumerable<T> other)
		{
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000104")]
		protected readonly ISet<T> objects;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000105")]
		[CompilerGenerated]
		private SyncSet<T>.SyncSetChanged Callback;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000106")]
		private readonly List<SyncSet<T>.Change> changes;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000107")]
		private int changesAhead;

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x06000390 RID: 912
		[Token(Token = "0x2000089")]
		public delegate void SyncSetChanged(SyncSet<T>.Operation op, T item);

		// Token: 0x02000073 RID: 115
		[Token(Token = "0x200008A")]
		public enum Operation : byte
		{
			// Token: 0x04000147 RID: 327
			[Token(Token = "0x400017F")]
			OP_ADD,
			// Token: 0x04000148 RID: 328
			[Token(Token = "0x4000180")]
			OP_CLEAR,
			// Token: 0x04000149 RID: 329
			[Token(Token = "0x4000181")]
			OP_REMOVE
		}

		// Token: 0x02000074 RID: 116
		[Token(Token = "0x200008B")]
		private struct Change
		{
			// Token: 0x0400014A RID: 330
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000182")]
			internal SyncSet<T>.Operation operation;

			// Token: 0x0400014B RID: 331
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000183")]
			internal T item;
		}
	}
}
