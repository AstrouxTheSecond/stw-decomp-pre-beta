using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000069")]
	internal sealed class Merger
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x4D2C90", Offset = "0x4D2090", VA = "0x104D2C90")]
		internal Merger(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x4D2C50", Offset = "0x4D2050", VA = "0x104D2C50")]
		internal Merger(DataTable dataTable, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x4D0920", Offset = "0x4CFD20", VA = "0x104D0920")]
		internal void MergeDataSet(DataSet source)
		{
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x4D2510", Offset = "0x4D1910", VA = "0x104D2510")]
		internal void MergeTable(DataTable src)
		{
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x4D27D0", Offset = "0x4D1BD0", VA = "0x104D27D0")]
		private void MergeTable(DataTable src, DataTable dst)
		{
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x4D1D00", Offset = "0x4D1100", VA = "0x104D1D00")]
		private DataTable MergeSchema(DataTable table)
		{
			return null;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x4D2450", Offset = "0x4D1850", VA = "0x104D2450")]
		private void MergeTableData(DataTable src)
		{
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x4D08C0", Offset = "0x4CFCC0", VA = "0x104D08C0")]
		private void MergeConstraints(DataSet source)
		{
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x4D0630", Offset = "0x4CFA30", VA = "0x104D0630")]
		private void MergeConstraints(DataTable table)
		{
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x4D14E0", Offset = "0x4D08E0", VA = "0x104D14E0")]
		private void MergeRelation(DataRelation relation)
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x4D13B0", Offset = "0x4D07B0", VA = "0x104D13B0")]
		private void MergeExtendedProperties(PropertyCollection src, PropertyCollection dst)
		{
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00003C14 File Offset: 0x00001E14
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x4D04F0", Offset = "0x4CF8F0", VA = "0x104D04F0")]
		private DataKey GetSrcKey(DataTable src, DataTable dst)
		{
			return default(DataKey);
		}

		// Token: 0x0400022C RID: 556
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400022C")]
		private DataSet _dataSet;

		// Token: 0x0400022D RID: 557
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400022D")]
		private DataTable _dataTable;

		// Token: 0x0400022E RID: 558
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400022E")]
		private bool _preserveChanges;

		// Token: 0x0400022F RID: 559
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400022F")]
		private MissingSchemaAction _missingSchemaAction;

		// Token: 0x04000230 RID: 560
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000230")]
		private bool _isStandAlonetable;

		// Token: 0x04000231 RID: 561
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000231")]
		private bool _IgnoreNSforTableLookup;
	}
}
