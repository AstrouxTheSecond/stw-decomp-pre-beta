using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x2000008")]
	public class MagnificentReceivePipe
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1044710", Offset = "0x1043B10", VA = "0x11044710")]
		public MagnificentReceivePipe(int MaxMessageSize)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x10440F0", Offset = "0x10434F0", VA = "0x110440F0")]
		public int Count(int connectionId)
		{
			return 0;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x17000005")]
		public int TotalCount
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x10448E0", Offset = "0x1043CE0", VA = "0x110448E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002110 File Offset: 0x00000310
		[Token(Token = "0x17000006")]
		public int PoolCount
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x10447F0", Offset = "0x1043BF0", VA = "0x110447F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x1044200", Offset = "0x1043600", VA = "0x11044200")]
		public void Enqueue(int connectionId, EventType eventType, ArraySegment<byte> message)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002128 File Offset: 0x00000328
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x10445B0", Offset = "0x10439B0", VA = "0x110445B0")]
		public bool TryPeek(out int connectionId, out EventType eventType, out ArraySegment<byte> data)
		{
			return default(bool);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002140 File Offset: 0x00000340
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x10443D0", Offset = "0x10437D0", VA = "0x110443D0")]
		public bool TryDequeue()
		{
			return default(bool);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1043F80", Offset = "0x1043380", VA = "0x11043F80")]
		public void Clear()
		{
		}

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000018")]
		private readonly Queue<MagnificentReceivePipe.Entry> queue;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000019")]
		private Pool<byte[]> pool;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001A")]
		private Dictionary<int, int> queueCounter;

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x2000011")]
		private struct Entry
		{
			// Token: 0x0600001C RID: 28 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x1043E20", Offset = "0x1043220", VA = "0x11043E20")]
			public Entry(int connectionId, EventType eventType, ArraySegment<byte> data)
			{
			}

			// Token: 0x0400001F RID: 31
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002D")]
			public int connectionId;

			// Token: 0x04000020 RID: 32
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400002E")]
			public EventType eventType;

			// Token: 0x04000021 RID: 33
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400002F")]
			public ArraySegment<byte> data;
		}

		// Token: 0x0200000C RID: 12
		[Token(Token = "0x2000012")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x0600001D RID: 29 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x0600001E RID: 30 RVA: 0x00002156 File Offset: 0x00000356
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x10473C0", Offset = "0x10467C0", VA = "0x110473C0")]
			internal byte[] <.ctor>b__0()
			{
				return null;
			}

			// Token: 0x04000022 RID: 34
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000030")]
			public int MaxMessageSize;
		}
	}
}
