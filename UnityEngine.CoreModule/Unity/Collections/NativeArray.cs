using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[NativeContainerSupportsDeferredConvertListToArray]
	[NativeContainer]
	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainerSupportsDeallocateOnJobCompletion]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x3DDF0", Offset = "0x3D1F0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3DDF0", Offset = "0x3D1F0")]
	[DebuggerTypeProxy(typeof(NativeArrayDebugView<>))]
	public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> where T : struct
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x17000001")]
		public int Length
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		public T Item
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x9500D0", Offset = "0x94F4D0", VA = "0x109500D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x950350", Offset = "0x94F750", VA = "0x10950350")]
			[WriteAccessRequired]
			set
			{
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x94FDB0", Offset = "0x94F1B0", VA = "0x1094FDB0")]
		private void Deallocate()
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x94FDE0", Offset = "0x94F1E0", VA = "0x1094FDE0", Slot = "4")]
		[WriteAccessRequired]
		public void Dispose()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x94FF30", Offset = "0x94F330", VA = "0x1094FF30")]
		public NativeArray<T>.Enumerator GetEnumerator()
		{
			return default(NativeArray<T>.Enumerator);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x94FFA0", Offset = "0x94F3A0", VA = "0x1094FFA0", Slot = "5")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x950030", Offset = "0x94F430", VA = "0x10950030", Slot = "6")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x94FF10", Offset = "0x94F310", VA = "0x1094FF10", Slot = "7")]
		public bool Equals(NativeArray<T> other)
		{
			return default(bool);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x94FE20", Offset = "0x94F220", VA = "0x1094FE20", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x94FF80", Offset = "0x94F380", VA = "0x1094FF80", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000016")]
		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000017")]
		internal int m_Length;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000018")]
		internal Allocator m_AllocatorLabel;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		[ExcludeFromDocs]
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600001C")]
			[Address(RVA = "0x94F9C0", Offset = "0x94EDC0", VA = "0x1094F9C0")]
			public Enumerator(ref NativeArray<T> array)
			{
			}

			// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600001D")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x0600001E RID: 30 RVA: 0x00002100 File Offset: 0x00000300
			[Token(Token = "0x600001E")]
			[Address(RVA = "0x94F720", Offset = "0x94EB20", VA = "0x1094F720", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600001F")]
			[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "8")]
			public void Reset()
			{
			}

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000020 RID: 32 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000003")]
			public T Current
			{
				[Token(Token = "0x6000020")]
				[Address(RVA = "0x94FA90", Offset = "0x94EE90", VA = "0x1094FA90", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000021 RID: 33 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000004")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000021")]
				[Address(RVA = "0x94F7C0", Offset = "0x94EBC0", VA = "0x1094F7C0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x04000019 RID: 25
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000019")]
			private NativeArray<T> m_Array;

			// Token: 0x0400001A RID: 26
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400001A")]
			private int m_Index;
		}
	}
}
