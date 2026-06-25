using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000077 RID: 119
	[Token(Token = "0x2000077")]
	internal sealed class RelatedView : DataView, IFilter
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000678")]
		[Address(RVA = "0x4D7340", Offset = "0x4D6740", VA = "0x104D7340")]
		public RelatedView(DataColumn[] columns, object[] values)
		{
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x4D7250", Offset = "0x4D6650", VA = "0x104D7250")]
		public RelatedView(DataRowView parentRowView, DataKey parentKey, DataColumn[] childKeyColumns)
		{
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x4D7060", Offset = "0x4D6460", VA = "0x104D7060")]
		private object[] GetParentValues()
		{
			return null;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000040DC File Offset: 0x000022DC
		[Token(Token = "0x600067B")]
		[Address(RVA = "0x4D7100", Offset = "0x4D6500", VA = "0x104D7100", Slot = "32")]
		public bool Invoke(DataRow row, DataRowVersion version)
		{
			return default(bool);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067C")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "26")]
		internal override IFilter GetFilter()
		{
			return null;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067D")]
		[Address(RVA = "0x4D7000", Offset = "0x4D6400", VA = "0x104D7000", Slot = "25")]
		public override DataRowView AddNew()
		{
			return null;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600067E")]
		[Address(RVA = "0x4D7220", Offset = "0x4D6620", VA = "0x104D7220", Slot = "29")]
		internal override void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter)
		{
		}

		// Token: 0x04000276 RID: 630
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000276")]
		private readonly DataKey? _parentKey;

		// Token: 0x04000277 RID: 631
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000277")]
		private readonly DataKey _childKey;

		// Token: 0x04000278 RID: 632
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000278")]
		private readonly DataRowView _parentRowView;

		// Token: 0x04000279 RID: 633
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000279")]
		private readonly object[] _filterValues;
	}
}
