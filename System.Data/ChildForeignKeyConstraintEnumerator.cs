using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	internal sealed class ChildForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
	{
		// Token: 0x0600005B RID: 91 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x4D61E0", Offset = "0x4D55E0", VA = "0x104D61E0")]
		public ChildForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x7C1D60", Offset = "0x7C1160", VA = "0x107C1D60", Slot = "4")]
		protected override bool IsValidCandidate(Constraint constraint)
		{
			return default(bool);
		}

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000020")]
		private readonly DataTable _table;
	}
}
