using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal abstract class RBTree<K> : IEnumerable
	{
		// Token: 0x0600061A RID: 1562
		[Token(Token = "0x600061A")]
		[Address(Slot = "5")]
		protected abstract int CompareNode(K record1, K record2);

		// Token: 0x0600061B RID: 1563
		[Token(Token = "0x600061B")]
		[Address(Slot = "6")]
		protected abstract int CompareSateliteTreeNode(K record1, K record2);

		// Token: 0x0600061C RID: 1564 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600061C")]
		[Address(RVA = "0xF8F5C0", Offset = "0xF8E9C0", VA = "0x10F8F5C0")]
		protected RBTree(TreeAccessMethod accessMethod)
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600061D")]
		[Address(RVA = "0xF8AB70", Offset = "0xF89F70", VA = "0x10F8AB70")]
		private void InitTree()
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600061E")]
		[Address(RVA = "0xF89A60", Offset = "0xF88E60", VA = "0x10F89A60")]
		private void FreePage(RBTree<K>.TreePage page)
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061F")]
		[Address(RVA = "0xF88BA0", Offset = "0xF87FA0", VA = "0x10F88BA0")]
		private RBTree<K>.TreePage AllocPage(int size)
		{
			return null;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000620")]
		[Address(RVA = "0xF8B210", Offset = "0xF8A610", VA = "0x10F8B210")]
		private void MarkPageFull(RBTree<K>.TreePage page)
		{
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000621")]
		[Address(RVA = "0xF8B180", Offset = "0xF8A580", VA = "0x10F8B180")]
		private void MarkPageFree(RBTree<K>.TreePage page)
		{
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00003C74 File Offset: 0x00001E74
		[Token(Token = "0x6000622")]
		[Address(RVA = "0xF8A000", Offset = "0xF89400", VA = "0x10F8A000")]
		private static int GetIntValueFromBitMap(uint bitMap)
		{
			return 0;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000623")]
		[Address(RVA = "0xF89920", Offset = "0xF88D20", VA = "0x10F89920")]
		private void FreeNode(int nodeId)
		{
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00003C8C File Offset: 0x00001E8C
		[Token(Token = "0x6000624")]
		[Address(RVA = "0xF89E70", Offset = "0xF89270", VA = "0x10F89E70")]
		private int GetIndexOfPageWithFreeSlot(bool allocatedPage)
		{
			return 0;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00003CA4 File Offset: 0x00001EA4
		[Token(Token = "0x170000EB")]
		public int Count
		{
			[Token(Token = "0x6000625")]
			[Address(RVA = "0xF8F660", Offset = "0xF8EA60", VA = "0x10F8F660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00003CBC File Offset: 0x00001EBC
		[Token(Token = "0x170000EC")]
		public bool HasDuplicates
		{
			[Token(Token = "0x6000626")]
			[Address(RVA = "0xF8F670", Offset = "0xF8EA70", VA = "0x10F8F670")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00003CD4 File Offset: 0x00001ED4
		[Token(Token = "0x6000627")]
		[Address(RVA = "0xF8A280", Offset = "0xF89680", VA = "0x10F8A280")]
		private int GetNewNode(K key)
		{
			return 0;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00003CEC File Offset: 0x00001EEC
		[Token(Token = "0x6000628")]
		[Address(RVA = "0xF8F240", Offset = "0xF8E640", VA = "0x10F8F240")]
		private int Successor(int x_id)
		{
			return 0;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00003D04 File Offset: 0x00001F04
		[Token(Token = "0x6000629")]
		[Address(RVA = "0xF8F410", Offset = "0xF8E810", VA = "0x10F8F410")]
		private bool Successor(ref int nodeId, ref int mainTreeNodeId)
		{
			return default(bool);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00003D1C File Offset: 0x00001F1C
		[Token(Token = "0x600062A")]
		[Address(RVA = "0xF8B2A0", Offset = "0xF8A6A0", VA = "0x10F8B2A0")]
		private int Minimum(int x_id)
		{
			return 0;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00003D34 File Offset: 0x00001F34
		[Token(Token = "0x600062B")]
		[Address(RVA = "0xF8ADF0", Offset = "0xF8A1F0", VA = "0x10F8ADF0")]
		private int LeftRotate(int root_id, int x_id, int mainTreeNode)
		{
			return 0;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00003D4C File Offset: 0x00001F4C
		[Token(Token = "0x600062C")]
		[Address(RVA = "0xF8EA30", Offset = "0xF8DE30", VA = "0x10F8EA30")]
		private int RightRotate(int root_id, int x_id, int mainTreeNode)
		{
			return 0;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00003D64 File Offset: 0x00001F64
		[Token(Token = "0x600062D")]
		[Address(RVA = "0xF8DE50", Offset = "0xF8D250", VA = "0x10F8DE50")]
		private int RBInsert(int root_id, int x_id, int mainTreeNodeID, int position, bool append)
		{
			return 0;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600062E")]
		[Address(RVA = "0xF8F530", Offset = "0xF8E930", VA = "0x10F8F530")]
		public void UpdateNodeKey(K currentKey, K newKey)
		{
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600062F")]
		[Address(RVA = "0xF898B0", Offset = "0xF88CB0", VA = "0x10F898B0")]
		public K DeleteByIndex(int i)
		{
			return null;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00003D7C File Offset: 0x00001F7C
		[Token(Token = "0x6000630")]
		[Address(RVA = "0xF8D370", Offset = "0xF8C770", VA = "0x10F8D370")]
		public int RBDelete(int z_id)
		{
			return 0;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00003D94 File Offset: 0x00001F94
		[Token(Token = "0x6000631")]
		[Address(RVA = "0xF8C110", Offset = "0xF8B510", VA = "0x10F8C110")]
		private int RBDeleteX(int root_id, int z_id, int mainTreeNodeID)
		{
			return 0;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00003DAC File Offset: 0x00001FAC
		[Token(Token = "0x6000632")]
		[Address(RVA = "0xF8BA60", Offset = "0xF8AE60", VA = "0x10F8BA60")]
		private int RBDeleteFixup(int root_id, int x_id, int px_id, int mainTreeNodeID)
		{
			return 0;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00003DC4 File Offset: 0x00001FC4
		[Token(Token = "0x6000633")]
		[Address(RVA = "0xF8EDC0", Offset = "0xF8E1C0", VA = "0x10F8EDC0")]
		private int SearchSubTree(int root_id, K key)
		{
			return 0;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000ED")]
		public K Item
		{
			[Token(Token = "0x6000634")]
			[Address(RVA = "0xF8F680", Offset = "0xF8EA80", VA = "0x10F8F680")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00003DDC File Offset: 0x00001FDC
		[Token(Token = "0x6000635")]
		[Address(RVA = "0xF8A6B0", Offset = "0xF89AB0", VA = "0x10F8A6B0")]
		private RBTree<K>.NodePath GetNodeByKey(K key)
		{
			return default(RBTree<K>.NodePath);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00003DF4 File Offset: 0x00001FF4
		[Token(Token = "0x6000636")]
		[Address(RVA = "0xF89B50", Offset = "0xF88F50", VA = "0x10F89B50")]
		public int GetIndexByKey(K key)
		{
			return 0;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00003E0C File Offset: 0x0000200C
		[Token(Token = "0x6000637")]
		[Address(RVA = "0xF89C20", Offset = "0xF89020", VA = "0x10F89C20")]
		public int GetIndexByNode(int node)
		{
			return 0;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00003E24 File Offset: 0x00002024
		[Token(Token = "0x6000638")]
		[Address(RVA = "0xF89BB0", Offset = "0xF88FB0", VA = "0x10F89BB0")]
		private int GetIndexByNodePath(RBTree<K>.NodePath path)
		{
			return 0;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00003E3C File Offset: 0x0000203C
		[Token(Token = "0x6000639")]
		[Address(RVA = "0xF88E90", Offset = "0xF88290", VA = "0x10F88E90")]
		private int ComputeIndexByNode(int nodeId)
		{
			return 0;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00003E54 File Offset: 0x00002054
		[Token(Token = "0x600063A")]
		[Address(RVA = "0xF88F50", Offset = "0xF88350", VA = "0x10F88F50")]
		private int ComputeIndexWithSatelliteByNode(int nodeId)
		{
			return 0;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00003E6C File Offset: 0x0000206C
		[Token(Token = "0x600063B")]
		[Address(RVA = "0xF8A540", Offset = "0xF89940", VA = "0x10F8A540")]
		private RBTree<K>.NodePath GetNodeByIndex(int userIndex)
		{
			return default(RBTree<K>.NodePath);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00003E84 File Offset: 0x00002084
		[Token(Token = "0x600063C")]
		[Address(RVA = "0xF89070", Offset = "0xF88470", VA = "0x10F89070")]
		private int ComputeNodeByIndex(int index, out int satelliteRootId)
		{
			return 0;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00003E9C File Offset: 0x0000209C
		[Token(Token = "0x600063D")]
		[Address(RVA = "0xF89210", Offset = "0xF88610", VA = "0x10F89210")]
		private int ComputeNodeByIndex(int x_id, int index)
		{
			return 0;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00003EB4 File Offset: 0x000020B4
		[Token(Token = "0x600063E")]
		[Address(RVA = "0xF88880", Offset = "0xF87C80", VA = "0x10F88880")]
		public int Insert(K item)
		{
			return 0;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00003ECC File Offset: 0x000020CC
		[Token(Token = "0x600063F")]
		[Address(RVA = "0xF88880", Offset = "0xF87C80", VA = "0x10F88880")]
		public int Add(K item)
		{
			return 0;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000640")]
		[Address(RVA = "0xF89AD0", Offset = "0xF88ED0", VA = "0x10F89AD0", Slot = "4")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00003EE4 File Offset: 0x000020E4
		[Token(Token = "0x6000641")]
		[Address(RVA = "0xF8A800", Offset = "0xF89C00", VA = "0x10F8A800")]
		public int IndexOf(int nodeId, K item)
		{
			return 0;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00003EFC File Offset: 0x000020FC
		[Token(Token = "0x6000642")]
		[Address(RVA = "0xF8AD50", Offset = "0xF8A150", VA = "0x10F8AD50")]
		public int Insert(int position, K item)
		{
			return 0;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00003F14 File Offset: 0x00002114
		[Token(Token = "0x6000643")]
		[Address(RVA = "0xF8ACF0", Offset = "0xF8A0F0", VA = "0x10F8ACF0")]
		public int InsertAt(int position, K item, bool append)
		{
			return 0;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000644")]
		[Address(RVA = "0xF8EA00", Offset = "0xF8DE00", VA = "0x10F8EA00")]
		public void RemoveAt(int position)
		{
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000645")]
		[Address(RVA = "0xF88E60", Offset = "0xF88260", VA = "0x10F88E60")]
		public void Clear()
		{
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000646")]
		[Address(RVA = "0xF892A0", Offset = "0xF886A0", VA = "0x10F892A0")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000647")]
		[Address(RVA = "0xF896E0", Offset = "0xF88AE0", VA = "0x10F896E0")]
		public void CopyTo(K[] array, int index)
		{
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000648")]
		[Address(RVA = "0xF8F120", Offset = "0xF8E520", VA = "0x10F8F120")]
		private void SetRight(int nodeId, int rightNodeId)
		{
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000649")]
		[Address(RVA = "0xF8F000", Offset = "0xF8E400", VA = "0x10F8F000")]
		private void SetLeft(int nodeId, int leftNodeId)
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064A")]
		[Address(RVA = "0xF8F0C0", Offset = "0xF8E4C0", VA = "0x10F8F0C0")]
		private void SetParent(int nodeId, int parentNodeId)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064B")]
		[Address(RVA = "0xF8EF40", Offset = "0xF8E340", VA = "0x10F8EF40")]
		private void SetColor(int nodeId, RBTree<K>.NodeColor color)
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064C")]
		[Address(RVA = "0xF8EFA0", Offset = "0xF8E3A0", VA = "0x10F8EFA0")]
		private void SetKey(int nodeId, K key)
		{
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064D")]
		[Address(RVA = "0xF8F060", Offset = "0xF8E460", VA = "0x10F8F060")]
		private void SetNext(int nodeId, int nextNodeId)
		{
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064E")]
		[Address(RVA = "0xF8F180", Offset = "0xF8E580", VA = "0x10F8F180")]
		private void SetSubTreeSize(int nodeId, int size)
		{
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600064F")]
		[Address(RVA = "0xF8A7A0", Offset = "0xF89BA0", VA = "0x10F8A7A0")]
		private void IncreaseSize(int nodeId)
		{
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000650")]
		[Address(RVA = "0xF8E900", Offset = "0xF8DD00", VA = "0x10F8E900")]
		private void RecomputeSize(int nodeId)
		{
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000651")]
		[Address(RVA = "0xF89850", Offset = "0xF88C50", VA = "0x10F89850")]
		private void DecreaseSize(int nodeId)
		{
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00003F2C File Offset: 0x0000212C
		[Token(Token = "0x6000652")]
		[Address(RVA = "0xF8ED60", Offset = "0xF8E160", VA = "0x10F8ED60")]
		public int Right(int nodeId)
		{
			return 0;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00003F44 File Offset: 0x00002144
		[Token(Token = "0x6000653")]
		[Address(RVA = "0xF8B120", Offset = "0xF8A520", VA = "0x10F8B120")]
		public int Left(int nodeId)
		{
			return 0;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00003F5C File Offset: 0x0000215C
		[Token(Token = "0x6000654")]
		[Address(RVA = "0xF8B350", Offset = "0xF8A750", VA = "0x10F8B350")]
		public int Parent(int nodeId)
		{
			return 0;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00003F74 File Offset: 0x00002174
		[Token(Token = "0x6000655")]
		[Address(RVA = "0xF8F600", Offset = "0xF8EA00", VA = "0x10F8F600")]
		private RBTree<K>.NodeColor color(int nodeId)
		{
			return RBTree.NodeColor.red;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00003F8C File Offset: 0x0000218C
		[Token(Token = "0x6000656")]
		[Address(RVA = "0xF8B2F0", Offset = "0xF8A6F0", VA = "0x10F8B2F0")]
		public int Next(int nodeId)
		{
			return 0;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00003FA4 File Offset: 0x000021A4
		[Token(Token = "0x6000657")]
		[Address(RVA = "0xF8F1E0", Offset = "0xF8E5E0", VA = "0x10F8F1E0")]
		public int SubTreeSize(int nodeId)
		{
			return 0;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000658")]
		[Address(RVA = "0xF8AD90", Offset = "0xF8A190", VA = "0x10F8AD90")]
		public K Key(int nodeId)
		{
			return null;
		}

		// Token: 0x04000250 RID: 592
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000250")]
		private RBTree<K>.TreePage[] _pageTable;

		// Token: 0x04000251 RID: 593
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000251")]
		private int[] _pageTableMap;

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000252")]
		private int _inUsePageCount;

		// Token: 0x04000253 RID: 595
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000253")]
		private int _nextFreePageLine;

		// Token: 0x04000254 RID: 596
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000254")]
		public int root;

		// Token: 0x04000255 RID: 597
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000255")]
		private int _version;

		// Token: 0x04000256 RID: 598
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000256")]
		private int _inUseNodeCount;

		// Token: 0x04000257 RID: 599
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000257")]
		private int _inUseSatelliteTreeCount;

		// Token: 0x04000258 RID: 600
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000258")]
		private readonly TreeAccessMethod _accessMethod;

		// Token: 0x02000071 RID: 113
		[Token(Token = "0x2000071")]
		private enum NodeColor
		{
			// Token: 0x0400025A RID: 602
			[Token(Token = "0x400025A")]
			red,
			// Token: 0x0400025B RID: 603
			[Token(Token = "0x400025B")]
			black
		}

		// Token: 0x02000072 RID: 114
		[Token(Token = "0x2000072")]
		private struct Node
		{
			// Token: 0x0400025C RID: 604
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400025C")]
			internal int _selfId;

			// Token: 0x0400025D RID: 605
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400025D")]
			internal int _leftId;

			// Token: 0x0400025E RID: 606
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400025E")]
			internal int _rightId;

			// Token: 0x0400025F RID: 607
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400025F")]
			internal int _parentId;

			// Token: 0x04000260 RID: 608
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000260")]
			internal int _nextId;

			// Token: 0x04000261 RID: 609
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000261")]
			internal int _subTreeSize;

			// Token: 0x04000262 RID: 610
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000262")]
			internal K _keyOfNode;

			// Token: 0x04000263 RID: 611
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000263")]
			internal RBTree<K>.NodeColor _nodeColor;
		}

		// Token: 0x02000073 RID: 115
		[Token(Token = "0x2000073")]
		private struct NodePath
		{
			// Token: 0x06000659 RID: 1625 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000659")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			internal NodePath(int nodeID, int mainTreeNodeID)
			{
			}

			// Token: 0x04000264 RID: 612
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000264")]
			internal readonly int _nodeID;

			// Token: 0x04000265 RID: 613
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000265")]
			internal readonly int _mainTreeNodeID;
		}

		// Token: 0x02000074 RID: 116
		[Token(Token = "0x2000074")]
		private sealed class TreePage
		{
			// Token: 0x0600065A RID: 1626 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600065A")]
			[Address(RVA = "0xF8F8B0", Offset = "0xF8ECB0", VA = "0x10F8F8B0")]
			internal TreePage(int size)
			{
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x00003FBC File Offset: 0x000021BC
			[Token(Token = "0x600065B")]
			[Address(RVA = "0xF8F6D0", Offset = "0xF8EAD0", VA = "0x10F8F6D0")]
			internal int AllocSlot(RBTree<K> tree)
			{
				return 0;
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x00003FD4 File Offset: 0x000021D4
			// (set) Token: 0x0600065D RID: 1629 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x170000EE")]
			internal int InUseCount
			{
				[Token(Token = "0x600065C")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return 0;
				}
				[Token(Token = "0x600065D")]
				[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
				set
				{
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x0600065E RID: 1630 RVA: 0x00003FEC File Offset: 0x000021EC
			// (set) Token: 0x0600065F RID: 1631 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x170000EF")]
			internal int PageId
			{
				[Token(Token = "0x600065E")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
				get
				{
					return 0;
				}
				[Token(Token = "0x600065F")]
				[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
				set
				{
				}
			}

			// Token: 0x04000266 RID: 614
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000266")]
			internal readonly RBTree<K>.Node[] _slots;

			// Token: 0x04000267 RID: 615
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000267")]
			internal readonly int[] _slotMap;

			// Token: 0x04000268 RID: 616
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000268")]
			private int _inUseCount;

			// Token: 0x04000269 RID: 617
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000269")]
			private int _pageId;

			// Token: 0x0400026A RID: 618
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026A")]
			private int _nextFreeSlotLine;
		}

		// Token: 0x02000075 RID: 117
		[Token(Token = "0x2000075")]
		internal struct RBTreeEnumerator : IEnumerator<K>, IDisposable, IEnumerator
		{
			// Token: 0x06000660 RID: 1632 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000660")]
			[Address(RVA = "0xF88690", Offset = "0xF87A90", VA = "0x10F88690")]
			internal RBTreeEnumerator(RBTree<K> tree)
			{
			}

			// Token: 0x06000661 RID: 1633 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000661")]
			[Address(RVA = "0xF886C0", Offset = "0xF87AC0", VA = "0x10F886C0")]
			internal RBTreeEnumerator(RBTree<K> tree, int position)
			{
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000662")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x00004004 File Offset: 0x00002204
			[Token(Token = "0x6000663")]
			[Address(RVA = "0xF882D0", Offset = "0xF876D0", VA = "0x10F882D0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000664 RID: 1636 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000F0")]
			public K Current
			{
				[Token(Token = "0x6000664")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000665 RID: 1637 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000F1")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000665")]
				[Address(RVA = "0xF885F0", Offset = "0xF879F0", VA = "0x10F885F0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000666 RID: 1638 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000666")]
			[Address(RVA = "0xF88580", Offset = "0xF87980", VA = "0x10F88580", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x0400026B RID: 619
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026B")]
			private readonly RBTree<K> _tree;

			// Token: 0x0400026C RID: 620
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026C")]
			private readonly int _version;

			// Token: 0x0400026D RID: 621
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026D")]
			private int _index;

			// Token: 0x0400026E RID: 622
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026E")]
			private int _mainTreeNodeId;

			// Token: 0x0400026F RID: 623
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400026F")]
			private K _current;
		}
	}
}
