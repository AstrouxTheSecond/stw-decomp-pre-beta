using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000064 RID: 100
	[Token(Token = "0x2000064")]
	internal sealed class ZeroOpNode : ExpressionNode
	{
		// Token: 0x060005D0 RID: 1488 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0xCDF980", Offset = "0xCDED80", VA = "0x10CDF980")]
		internal ZeroOpNode(int op)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0xCDF900", Offset = "0xCDED00", VA = "0x10CDF900", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00003A94 File Offset: 0x00001C94
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00003AAC File Offset: 0x00001CAC
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00003AC4 File Offset: 0x00001CC4
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00003ADC File Offset: 0x00001CDC
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x0400021F RID: 543
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400021F")]
		internal readonly int _op;
	}
}
