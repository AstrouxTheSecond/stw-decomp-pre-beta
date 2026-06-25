using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200006E RID: 110
	[Token(Token = "0x200006E")]
	internal enum RBTreeError
	{
		// Token: 0x0400023B RID: 571
		[Token(Token = "0x400023B")]
		InvalidPageSize = 1,
		// Token: 0x0400023C RID: 572
		[Token(Token = "0x400023C")]
		PagePositionInSlotInUse = 3,
		// Token: 0x0400023D RID: 573
		[Token(Token = "0x400023D")]
		NoFreeSlots,
		// Token: 0x0400023E RID: 574
		[Token(Token = "0x400023E")]
		InvalidStateinInsert,
		// Token: 0x0400023F RID: 575
		[Token(Token = "0x400023F")]
		InvalidNextSizeInDelete = 7,
		// Token: 0x04000240 RID: 576
		[Token(Token = "0x4000240")]
		InvalidStateinDelete,
		// Token: 0x04000241 RID: 577
		[Token(Token = "0x4000241")]
		InvalidNodeSizeinDelete,
		// Token: 0x04000242 RID: 578
		[Token(Token = "0x4000242")]
		InvalidStateinEndDelete,
		// Token: 0x04000243 RID: 579
		[Token(Token = "0x4000243")]
		CannotRotateInvalidsuccessorNodeinDelete,
		// Token: 0x04000244 RID: 580
		[Token(Token = "0x4000244")]
		IndexOutOFRangeinGetNodeByIndex = 13,
		// Token: 0x04000245 RID: 581
		[Token(Token = "0x4000245")]
		RBDeleteFixup,
		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		UnsupportedAccessMethod1,
		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		UnsupportedAccessMethod2,
		// Token: 0x04000248 RID: 584
		[Token(Token = "0x4000248")]
		UnsupportedAccessMethodInNonNillRootSubtree,
		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		AttachedNodeWithZerorbTreeNodeId,
		// Token: 0x0400024A RID: 586
		[Token(Token = "0x400024A")]
		CompareNodeInDataRowTree,
		// Token: 0x0400024B RID: 587
		[Token(Token = "0x400024B")]
		CompareSateliteTreeNodeInDataRowTree,
		// Token: 0x0400024C RID: 588
		[Token(Token = "0x400024C")]
		NestedSatelliteTreeEnumerator
	}
}
