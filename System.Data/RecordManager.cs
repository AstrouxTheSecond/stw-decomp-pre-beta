using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000076")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal sealed class RecordManager
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000667")]
		[Address(RVA = "0x4D6E10", Offset = "0x4D6210", VA = "0x104D6E10")]
		internal RecordManager(DataTable table)
		{
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000668")]
		[Address(RVA = "0x4D6B20", Offset = "0x4D5F20", VA = "0x104D6B20")]
		private void GrowRecordCapacity()
		{
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000401C File Offset: 0x0000221C
		[Token(Token = "0x170000F2")]
		internal int LastFreeRecord
		{
			[Token(Token = "0x6000669")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00004034 File Offset: 0x00002234
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000F3")]
		internal int MinimumCapacity
		{
			[Token(Token = "0x600066A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600066B")]
			[Address(RVA = "0x4D6F20", Offset = "0x4D6320", VA = "0x104D6F20")]
			set
			{
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0000404C File Offset: 0x0000224C
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000F4")]
		internal int RecordCapacity
		{
			[Token(Token = "0x600066C")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600066D")]
			[Address(RVA = "0x4D6F70", Offset = "0x4D6370", VA = "0x104D6F70")]
			set
			{
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00004064 File Offset: 0x00002264
		[Token(Token = "0x600066E")]
		[Address(RVA = "0x4D6CF0", Offset = "0x4D60F0", VA = "0x104D6CF0")]
		internal static int NewCapacity(int capacity)
		{
			return 0;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0000407C File Offset: 0x0000227C
		[Token(Token = "0x600066F")]
		[Address(RVA = "0x4D6DB0", Offset = "0x4D61B0", VA = "0x104D6DB0")]
		private int NormalizedMinimumCapacity(int capacity)
		{
			return 0;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00004094 File Offset: 0x00002294
		[Token(Token = "0x6000670")]
		[Address(RVA = "0x4D6D10", Offset = "0x4D6110", VA = "0x104D6D10")]
		internal int NewRecordBase()
		{
			return 0;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000671")]
		[Address(RVA = "0x4D6A10", Offset = "0x4D5E10", VA = "0x104D6A10")]
		internal void FreeRecord(ref int record)
		{
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000672")]
		[Address(RVA = "0x4D6600", Offset = "0x4D5A00", VA = "0x104D6600")]
		internal void Clear(bool clearAll)
		{
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000F5")]
		internal DataRow Item
		{
			[Token(Token = "0x6000673")]
			[Address(RVA = "0x4D6E90", Offset = "0x4D6290", VA = "0x104D6E90")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000674")]
			[Address(RVA = "0x4D6EC0", Offset = "0x4D62C0", VA = "0x104D6EC0")]
			set
			{
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000040AC File Offset: 0x000022AC
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x4D6CD0", Offset = "0x4D60D0", VA = "0x104D6CD0")]
		internal int ImportRecord(DataTable src, int record)
		{
			return 0;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x000040C4 File Offset: 0x000022C4
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x4D67C0", Offset = "0x4D5BC0", VA = "0x104D67C0")]
		internal int CopyRecord(DataTable src, int record, int copy)
		{
			return 0;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x4D6DF0", Offset = "0x4D61F0", VA = "0x104D6DF0")]
		internal void SetRowCache(DataRow[] newRows)
		{
		}

		// Token: 0x04000270 RID: 624
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000270")]
		private readonly DataTable _table;

		// Token: 0x04000271 RID: 625
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000271")]
		private int _lastFreeRecord;

		// Token: 0x04000272 RID: 626
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000272")]
		private int _minimumCapacity;

		// Token: 0x04000273 RID: 627
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000273")]
		private int _recordCapacity;

		// Token: 0x04000274 RID: 628
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000274")]
		private readonly List<int> _freeRecordList;

		// Token: 0x04000275 RID: 629
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000275")]
		private DataRow[] _rows;
	}
}
