using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000063 RID: 99
	[Token(Token = "0x2000063")]
	internal sealed class UnaryNode : ExpressionNode
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005C4")]
		[Address(RVA = "0x251CA0", Offset = "0x2510A0", VA = "0x10251CA0")]
		internal UnaryNode(DataTable table, int op, ExpressionNode right)
		{
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x250EE0", Offset = "0x2502E0", VA = "0x10250EE0", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x251AE0", Offset = "0x250EE0", VA = "0x10251AE0", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x251AA0", Offset = "0x250EA0", VA = "0x10251AA0", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x251B10", Offset = "0x250F10", VA = "0x10251B10", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x250F50", Offset = "0x250350", VA = "0x10250F50")]
		private object EvalUnaryOp(int op, object vl)
		{
			return null;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00003A1C File Offset: 0x00001C1C
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x251BA0", Offset = "0x250FA0", VA = "0x10251BA0", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00003A34 File Offset: 0x00001C34
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0x251BD0", Offset = "0x250FD0", VA = "0x10251BD0", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00003A4C File Offset: 0x00001C4C
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0x251B40", Offset = "0x250F40", VA = "0x10251B40", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00003A64 File Offset: 0x00001C64
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x251B70", Offset = "0x250F70", VA = "0x10251B70", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00003A7C File Offset: 0x00001C7C
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x250F20", Offset = "0x250320", VA = "0x10250F20", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x251C00", Offset = "0x251000", VA = "0x10251C00", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400021D")]
		internal readonly int _op;

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400021E")]
		internal ExpressionNode _right;
	}
}
