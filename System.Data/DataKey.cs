using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	internal struct DataKey
	{
		// Token: 0x06000255 RID: 597 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x96A690", Offset = "0x969A90", VA = "0x1096A690")]
		internal DataKey(DataColumn[] columns, bool copyColumns)
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000053")]
		internal DataColumn[] ColumnsReference
		{
			[Token(Token = "0x6000256")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000257 RID: 599 RVA: 0x000026FC File Offset: 0x000008FC
		[Token(Token = "0x17000054")]
		internal bool HasValue
		{
			[Token(Token = "0x6000257")]
			[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000055")]
		internal DataTable Table
		{
			[Token(Token = "0x6000258")]
			[Address(RVA = "0x96A890", Offset = "0x969C90", VA = "0x1096A890")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x969ED0", Offset = "0x9692D0", VA = "0x10969ED0")]
		internal void CheckState()
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00002714 File Offset: 0x00000914
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x96A030", Offset = "0x969430", VA = "0x1096A030")]
		internal bool ColumnsEqual(DataKey key)
		{
			return default(bool);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000272C File Offset: 0x0000092C
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x969FB0", Offset = "0x9693B0", VA = "0x10969FB0")]
		internal static bool ColumnsEqual(DataColumn[] column1, DataColumn[] column2)
		{
			return default(bool);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002744 File Offset: 0x00000944
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x96A0C0", Offset = "0x9694C0", VA = "0x1096A0C0")]
		internal bool ContainsColumn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000275C File Offset: 0x0000095C
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x96A220", Offset = "0x969620", VA = "0x1096A220", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002774 File Offset: 0x00000974
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x96A1C0", Offset = "0x9695C0", VA = "0x1096A1C0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000278C File Offset: 0x0000098C
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x96A120", Offset = "0x969520", VA = "0x1096A120")]
		internal bool Equals(DataKey value)
		{
			return default(bool);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x96A280", Offset = "0x969680", VA = "0x1096A280")]
		internal IndexField[] GetIndexDesc()
		{
			return null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x96A360", Offset = "0x969760", VA = "0x1096A360")]
		internal object[] GetKeyValues(int record)
		{
			return null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x96A4C0", Offset = "0x9698C0", VA = "0x1096A4C0")]
		internal Index GetSortIndex()
		{
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x96A460", Offset = "0x969860", VA = "0x1096A460")]
		internal Index GetSortIndex(DataViewRowState recordStates)
		{
			return null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000027A4 File Offset: 0x000009A4
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x96A520", Offset = "0x969920", VA = "0x1096A520")]
		internal bool RecordsEqual(int record1, int record2)
		{
			return default(bool);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x96A5B0", Offset = "0x9699B0", VA = "0x1096A5B0")]
		internal DataColumn[] ToArray()
		{
			return null;
		}

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000061")]
		private readonly DataColumn[] _columns;
	}
}
