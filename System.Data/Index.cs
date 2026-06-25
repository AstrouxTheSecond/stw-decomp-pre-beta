using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200007C RID: 124
	[Token(Token = "0x200007C")]
	internal sealed class Index
	{
		// Token: 0x06000683 RID: 1667 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000683")]
		[Address(RVA = "0x4CEF80", Offset = "0x4CE380", VA = "0x104CEF80")]
		public Index(DataTable table, IndexField[] indexFields, DataViewRowState recordStates, IFilter rowFilter)
		{
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000684")]
		[Address(RVA = "0x4CEFA0", Offset = "0x4CE3A0", VA = "0x104CEFA0")]
		public Index(DataTable table, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter)
		{
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000685")]
		[Address(RVA = "0x4CD570", Offset = "0x4CC970", VA = "0x104CD570")]
		private static IndexField[] GetAllFields(DataColumnCollection columns)
		{
			return null;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000686")]
		[Address(RVA = "0x4CF080", Offset = "0x4CE480", VA = "0x104CF080")]
		private Index(DataTable table, IndexField[] indexFields, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter)
		{
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0000413C File Offset: 0x0000233C
		[Token(Token = "0x6000687")]
		[Address(RVA = "0x4CCEA0", Offset = "0x4CC2A0", VA = "0x104CCEA0")]
		public bool Equal(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter)
		{
			return default(bool);
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00004154 File Offset: 0x00002354
		[Token(Token = "0x170000F6")]
		internal bool HasRemoteAggregate
		{
			[Token(Token = "0x6000688")]
			[Address(RVA = "0x31F660", Offset = "0x31EA60", VA = "0x1031F660")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0000416C File Offset: 0x0000236C
		[Token(Token = "0x170000F7")]
		internal int ObjectID
		{
			[Token(Token = "0x6000689")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00004184 File Offset: 0x00002384
		[Token(Token = "0x170000F8")]
		public DataViewRowState RecordStates
		{
			[Token(Token = "0x600068A")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return DataViewRowState.None;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F9")]
		public IFilter RowFilter
		{
			[Token(Token = "0x600068B")]
			[Address(RVA = "0x4CF340", Offset = "0x4CE740", VA = "0x104CF340")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0000419C File Offset: 0x0000239C
		[Token(Token = "0x600068C")]
		[Address(RVA = "0x4CD950", Offset = "0x4CCD50", VA = "0x104CD950")]
		public int GetRecord(int recordIndex)
		{
			return 0;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x000041B4 File Offset: 0x000023B4
		[Token(Token = "0x170000FA")]
		public bool HasDuplicates
		{
			[Token(Token = "0x600068D")]
			[Address(RVA = "0x4CF2F0", Offset = "0x4CE6F0", VA = "0x104CF2F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000041CC File Offset: 0x000023CC
		[Token(Token = "0x170000FB")]
		public int RecordCount
		{
			[Token(Token = "0x600068E")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000041E4 File Offset: 0x000023E4
		[Token(Token = "0x600068F")]
		[Address(RVA = "0x4CC550", Offset = "0x4CB950", VA = "0x104CC550")]
		private bool AcceptRecord(int record)
		{
			return default(bool);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000041FC File Offset: 0x000023FC
		[Token(Token = "0x6000690")]
		[Address(RVA = "0x4CC570", Offset = "0x4CB970", VA = "0x104CC570")]
		private bool AcceptRecord(int record, IFilter filter)
		{
			return default(bool);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000691")]
		[Address(RVA = "0x4CE440", Offset = "0x4CD840", VA = "0x104CE440")]
		internal void ListChangedAdd(DataViewListener listener)
		{
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000692")]
		[Address(RVA = "0x4CE490", Offset = "0x4CD890", VA = "0x104CE490")]
		internal void ListChangedRemove(DataViewListener listener)
		{
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00004214 File Offset: 0x00002414
		[Token(Token = "0x170000FC")]
		public int RefCount
		{
			[Token(Token = "0x6000693")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x4CC670", Offset = "0x4CBA70", VA = "0x104CC670")]
		public void AddRef()
		{
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0000422C File Offset: 0x0000242C
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x4CECC0", Offset = "0x4CE0C0", VA = "0x104CECC0")]
		public int RemoveRef()
		{
			return 0;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x4CC7E0", Offset = "0x4CBBE0", VA = "0x104CC7E0")]
		private void ApplyChangeAction(int record, int action, int changeRecord)
		{
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00004244 File Offset: 0x00002444
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x4CC870", Offset = "0x4CBC70", VA = "0x104CC870")]
		public bool CheckUnique()
		{
			return default(bool);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0000425C File Offset: 0x0000245C
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x4CCB90", Offset = "0x4CBF90", VA = "0x104CCB90")]
		private int CompareRecords(int record1, int record2)
		{
			return 0;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00004274 File Offset: 0x00002474
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x4CC8C0", Offset = "0x4CBCC0", VA = "0x104CC8C0")]
		private int CompareDataRows(int record1, int record2)
		{
			return 0;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0000428C File Offset: 0x0000248C
		[Token(Token = "0x600069A")]
		[Address(RVA = "0x4CC950", Offset = "0x4CBD50", VA = "0x104CC950")]
		private int CompareDuplicateRecords(int record1, int record2)
		{
			return 0;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000042A4 File Offset: 0x000024A4
		[Token(Token = "0x600069B")]
		[Address(RVA = "0x4CCAD0", Offset = "0x4CBED0", VA = "0x104CCAD0")]
		private int CompareRecordToKey(int record1, object[] vals)
		{
			return 0;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600069C")]
		[Address(RVA = "0x4CCD90", Offset = "0x4CC190", VA = "0x104CCD90")]
		public void DeleteRecordFromIndex(int recordIndex)
		{
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600069D")]
		[Address(RVA = "0x4CCE80", Offset = "0x4CC280", VA = "0x104CCE80")]
		private void DeleteRecord(int recordIndex)
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600069E")]
		[Address(RVA = "0x4CCDB0", Offset = "0x4CC1B0", VA = "0x104CCDB0")]
		private void DeleteRecord(int recordIndex, bool fireEvent)
		{
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000042BC File Offset: 0x000024BC
		[Token(Token = "0x600069F")]
		[Address(RVA = "0x4CD650", Offset = "0x4CCA50", VA = "0x104CD650")]
		public RBTree<int>.RBTreeEnumerator GetEnumerator(int startIndex)
		{
			return default(RBTree<int>.RBTreeEnumerator);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000042D4 File Offset: 0x000024D4
		[Token(Token = "0x60006A0")]
		[Address(RVA = "0x4CD7F0", Offset = "0x4CCBF0", VA = "0x104CD7F0")]
		public int GetIndex(int record)
		{
			return 0;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000042EC File Offset: 0x000024EC
		[Token(Token = "0x60006A1")]
		[Address(RVA = "0x4CD6A0", Offset = "0x4CCAA0", VA = "0x104CD6A0")]
		private int GetIndex(int record, int changeRecord)
		{
			return 0;
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A2")]
		[Address(RVA = "0x4CDDB0", Offset = "0x4CD1B0", VA = "0x104CDDB0")]
		public object[] GetUniqueKeyValues()
		{
			return null;
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00004304 File Offset: 0x00002504
		[Token(Token = "0x60006A3")]
		[Address(RVA = "0x4CD000", Offset = "0x4CC400", VA = "0x104CD000")]
		private int FindNodeByKey(object originalKey)
		{
			return 0;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0000431C File Offset: 0x0000251C
		[Token(Token = "0x60006A4")]
		[Address(RVA = "0x4CD1B0", Offset = "0x4CC5B0", VA = "0x104CD1B0")]
		private int FindNodeByKeys(object[] originalKey)
		{
			return 0;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00004334 File Offset: 0x00002534
		[Token(Token = "0x60006A5")]
		[Address(RVA = "0x4CCF50", Offset = "0x4CC350", VA = "0x104CCF50")]
		private int FindNodeByKeyRecord(int record)
		{
			return 0;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0000434C File Offset: 0x0000254C
		[Token(Token = "0x60006A6")]
		[Address(RVA = "0x4CD840", Offset = "0x4CCC40", VA = "0x104CD840")]
		private Range GetRangeFromNode(int nodeId)
		{
			return default(Range);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00004364 File Offset: 0x00002564
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x4CD480", Offset = "0x4CC880", VA = "0x104CD480")]
		public Range FindRecords(object key)
		{
			return default(Range);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0000437C File Offset: 0x0000257C
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x4CD440", Offset = "0x4CC840", VA = "0x104CD440")]
		public Range FindRecords(object[] key)
		{
			return default(Range);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x4CD4C0", Offset = "0x4CC8C0", VA = "0x104CD4C0")]
		internal void FireResetEvent()
		{
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00004394 File Offset: 0x00002594
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x4CD620", Offset = "0x4CCA20", VA = "0x104CD620")]
		private int GetChangeAction(DataViewRowState oldState, DataViewRowState newState)
		{
			return 0;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x000043AC File Offset: 0x000025AC
		[Token(Token = "0x60006AB")]
		[Address(RVA = "0x4CD9A0", Offset = "0x4CCDA0", VA = "0x104CD9A0")]
		private static int GetReplaceAction(DataViewRowState oldState)
		{
			return 0;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006AC")]
		[Address(RVA = "0x4CD9C0", Offset = "0x4CCDC0", VA = "0x104CD9C0")]
		public DataRow GetRow(int i)
		{
			return null;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006AD")]
		[Address(RVA = "0x4CDA40", Offset = "0x4CCE40", VA = "0x104CDA40")]
		public DataRow[] GetRows(object[] values)
		{
			return null;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006AE")]
		[Address(RVA = "0x4CDA90", Offset = "0x4CCE90", VA = "0x104CDA90")]
		public DataRow[] GetRows(Range range)
		{
			return null;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006AF")]
		[Address(RVA = "0x4CDEC0", Offset = "0x4CD2C0", VA = "0x104CDEC0")]
		private void InitRecords(IFilter filter)
		{
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000043C4 File Offset: 0x000025C4
		[Token(Token = "0x60006B0")]
		[Address(RVA = "0x4CE170", Offset = "0x4CD570", VA = "0x104CE170")]
		public int InsertRecordToIndex(int record)
		{
			return 0;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000043DC File Offset: 0x000025DC
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x4CE1B0", Offset = "0x4CD5B0", VA = "0x104CE1B0")]
		private int InsertRecord(int record, bool fireEvent)
		{
			return 0;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000043F4 File Offset: 0x000025F4
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x4CE380", Offset = "0x4CD780", VA = "0x104CE380")]
		public bool IsKeyInIndex(object key)
		{
			return default(bool);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000440C File Offset: 0x0000260C
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x4CE360", Offset = "0x4CD760", VA = "0x104CE360")]
		public bool IsKeyInIndex(object[] key)
		{
			return default(bool);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00004424 File Offset: 0x00002624
		[Token(Token = "0x60006B4")]
		[Address(RVA = "0x4CE3A0", Offset = "0x4CD7A0", VA = "0x104CE3A0")]
		public bool IsKeyRecordInIndex(int record)
		{
			return default(bool);
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0000443C File Offset: 0x0000263C
		[Token(Token = "0x170000FD")]
		private bool DoListChanged
		{
			[Token(Token = "0x60006B5")]
			[Address(RVA = "0x4CF280", Offset = "0x4CE680", VA = "0x104CF280")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006B6")]
		[Address(RVA = "0x4CE5C0", Offset = "0x4CD9C0", VA = "0x104CE5C0")]
		private void OnListChanged(ListChangedType changedType, int newIndex, int oldIndex)
		{
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006B7")]
		[Address(RVA = "0x4CE630", Offset = "0x4CDA30", VA = "0x104CE630")]
		private void OnListChanged(ListChangedType changedType, int index)
		{
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006B8")]
		[Address(RVA = "0x4CE690", Offset = "0x4CDA90", VA = "0x104CE690")]
		private void OnListChanged(ListChangedEventArgs e)
		{
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006B9")]
		[Address(RVA = "0x4CE4E0", Offset = "0x4CD8E0", VA = "0x104CE4E0")]
		private void MaintainDataView(ListChangedType changedType, int record, bool trackAddRemove)
		{
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006BA")]
		[Address(RVA = "0x4CEE40", Offset = "0x4CE240", VA = "0x104CEE40")]
		public void Reset()
		{
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006BB")]
		[Address(RVA = "0x4CE890", Offset = "0x4CDC90", VA = "0x104CE890")]
		public void RecordChanged(int record)
		{
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006BC")]
		[Address(RVA = "0x4CE7B0", Offset = "0x4CDBB0", VA = "0x104CE7B0")]
		public void RecordChanged(int oldIndex, int newIndex)
		{
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006BD")]
		[Address(RVA = "0x4CE960", Offset = "0x4CDD60", VA = "0x104CE960")]
		public void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState)
		{
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006BE")]
		[Address(RVA = "0x4CEA30", Offset = "0x4CDE30", VA = "0x104CEA30")]
		public void RecordStateChanged(int oldRecord, DataViewRowState oldOldState, DataViewRowState oldNewState, int newRecord, DataViewRowState newOldState, DataViewRowState newNewState)
		{
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FE")]
		internal DataTable Table
		{
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006C0")]
		[Address(RVA = "0x4CDC30", Offset = "0x4CD030", VA = "0x104CDC30")]
		private void GetUniqueKeyValues(List<object[]> list, int curNodeId)
		{
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00004454 File Offset: 0x00002654
		[Token(Token = "0x60006C1")]
		[Address(RVA = "0x5A1DD0", Offset = "0x5A11D0", VA = "0x105A1DD0")]
		internal static int IndexOfReference<T>(List<T> list, T item) where T : class
		{
			return 0;
		}

		// Token: 0x04000284 RID: 644
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000284")]
		private readonly DataTable _table;

		// Token: 0x04000285 RID: 645
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000285")]
		internal readonly IndexField[] _indexFields;

		// Token: 0x04000286 RID: 646
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000286")]
		private readonly Comparison<DataRow> _comparison;

		// Token: 0x04000287 RID: 647
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000287")]
		private readonly DataViewRowState _recordStates;

		// Token: 0x04000288 RID: 648
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000288")]
		private WeakReference _rowFilter;

		// Token: 0x04000289 RID: 649
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000289")]
		private Index.IndexTree _records;

		// Token: 0x0400028A RID: 650
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400028A")]
		private int _recordCount;

		// Token: 0x0400028B RID: 651
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400028B")]
		private int _refCount;

		// Token: 0x0400028C RID: 652
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400028C")]
		private Listeners<DataViewListener> _listeners;

		// Token: 0x0400028D RID: 653
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400028D")]
		private bool _suspendEvents;

		// Token: 0x0400028E RID: 654
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x400028E")]
		private readonly bool _isSharable;

		// Token: 0x0400028F RID: 655
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x400028F")]
		private readonly bool _hasRemoteAggregate;

		// Token: 0x04000290 RID: 656
		[Token(Token = "0x4000290")]
		private static int s_objectTypeCount;

		// Token: 0x04000291 RID: 657
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000291")]
		private readonly int _objectID;

		// Token: 0x0200007D RID: 125
		[Token(Token = "0x200007D")]
		private sealed class IndexTree : RBTree<int>
		{
			// Token: 0x060006C2 RID: 1730 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60006C2")]
			[Address(RVA = "0x4CC510", Offset = "0x4CB910", VA = "0x104CC510")]
			internal IndexTree(Index index)
			{
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x0000446C File Offset: 0x0000266C
			[Token(Token = "0x60006C3")]
			[Address(RVA = "0x4CC4B0", Offset = "0x4CB8B0", VA = "0x104CC4B0", Slot = "5")]
			protected override int CompareNode(int record1, int record2)
			{
				return 0;
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x00004484 File Offset: 0x00002684
			[Token(Token = "0x60006C4")]
			[Address(RVA = "0x4CC4E0", Offset = "0x4CB8E0", VA = "0x104CC4E0", Slot = "6")]
			protected override int CompareSateliteTreeNode(int record1, int record2)
			{
				return 0;
			}

			// Token: 0x04000292 RID: 658
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000292")]
			private readonly Index _index;
		}

		// Token: 0x0200007E RID: 126
		[Token(Token = "0x200007E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060006C5 RID: 1733 RVA: 0x0000206A File Offset: 0x0000026A
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60006C5")]
			[Address(RVA = "0x4E47A0", Offset = "0x4E3BA0", VA = "0x104E47A0")]
			static <>c()
			{
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60006C6")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060006C7 RID: 1735 RVA: 0x0000449C File Offset: 0x0000269C
			[Token(Token = "0x60006C7")]
			[Address(RVA = "0x4E4760", Offset = "0x4E3B60", VA = "0x104E4760")]
			internal bool <.ctor>b__22_0(DataViewListener listener)
			{
				return default(bool);
			}

			// Token: 0x060006C8 RID: 1736 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60006C8")]
			[Address(RVA = "0x4E4740", Offset = "0x4E3B40", VA = "0x104E4740")]
			internal void <OnListChanged>b__85_0(DataViewListener listener, ListChangedEventArgs args, bool arg2, bool arg3)
			{
			}

			// Token: 0x04000293 RID: 659
			[Token(Token = "0x4000293")]
			public static readonly Index.<>c <>9;

			// Token: 0x04000294 RID: 660
			[Token(Token = "0x4000294")]
			public static Listeners<DataViewListener>.Func<DataViewListener, bool> <>9__22_0;

			// Token: 0x04000295 RID: 661
			[Token(Token = "0x4000295")]
			public static Listeners<DataViewListener>.Action<DataViewListener, ListChangedEventArgs, bool, bool> <>9__85_0;
		}

		// Token: 0x0200007F RID: 127
		[Token(Token = "0x200007F")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass86_0
		{
			// Token: 0x060006C9 RID: 1737 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60006C9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass86_0()
			{
			}

			// Token: 0x060006CA RID: 1738 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60006CA")]
			[Address(RVA = "0x4E4770", Offset = "0x4E3B70", VA = "0x104E4770")]
			internal void <MaintainDataView>b__0(DataViewListener listener, ListChangedType type, DataRow row, bool track)
			{
			}

			// Token: 0x04000296 RID: 662
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000296")]
			public ListChangedType changedType;
		}
	}
}
