using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	internal sealed class ParentForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x4D61E0", Offset = "0x4D55E0", VA = "0x104D61E0")]
		public ParentForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x4D6140", Offset = "0x4D5540", VA = "0x104D6140", Slot = "4")]
		protected override bool IsValidCandidate(Constraint constraint)
		{
			return default(bool);
		}

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000021")]
		private readonly DataTable _table;
	}
}
