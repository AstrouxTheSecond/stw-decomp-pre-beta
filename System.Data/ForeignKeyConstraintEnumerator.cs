using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	internal class ForeignKeyConstraintEnumerator : ConstraintEnumerator
	{
		// Token: 0x06000058 RID: 88 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x77FA70", Offset = "0x77EE70", VA = "0x1077FA70")]
		public ForeignKeyConstraintEnumerator(DataSet dataSet)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x77F9F0", Offset = "0x77EDF0", VA = "0x1077F9F0", Slot = "4")]
		protected override bool IsValidCandidate(Constraint constraint)
		{
			return default(bool);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x77F990", Offset = "0x77ED90", VA = "0x1077F990")]
		public ForeignKeyConstraint GetForeignKeyConstraint()
		{
			return null;
		}
	}
}
