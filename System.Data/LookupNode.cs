using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000060 RID: 96
	[Token(Token = "0x2000060")]
	internal sealed class LookupNode : ExpressionNode
	{
		// Token: 0x060005A5 RID: 1445 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x4D0460", Offset = "0x4CF860", VA = "0x104D0460")]
		internal LookupNode(DataTable table, string columnName, string relationName)
		{
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005A6")]
		[Address(RVA = "0x4D00F0", Offset = "0x4CF4F0", VA = "0x104D00F0", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x4D0300", Offset = "0x4CF700", VA = "0x104D0300", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x4D0390", Offset = "0x4CF790", VA = "0x104D0390", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x4D0340", Offset = "0x4CF740", VA = "0x104D0340", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000038B4 File Offset: 0x00001AB4
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000038CC File Offset: 0x00001ACC
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000038E4 File Offset: 0x00001AE4
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000038FC File Offset: 0x00001AFC
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00003914 File Offset: 0x00001B14
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0x4D02E0", Offset = "0x4CF6E0", VA = "0x104D02E0", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x04000214 RID: 532
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000214")]
		private readonly string _relationName;

		// Token: 0x04000215 RID: 533
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000215")]
		private readonly string _columnName;

		// Token: 0x04000216 RID: 534
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000216")]
		private DataColumn _column;

		// Token: 0x04000217 RID: 535
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000217")]
		private DataRelation _relation;
	}
}
