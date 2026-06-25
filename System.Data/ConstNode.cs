using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200004F RID: 79
	[Token(Token = "0x200004F")]
	internal sealed class ConstNode : ExpressionNode
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000502")]
		[Address(RVA = "0xB0C6E0", Offset = "0xB0BAE0", VA = "0x10B0C6E0")]
		internal ConstNode(DataTable table, ValueType type, object constant)
		{
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000503")]
		[Address(RVA = "0xB0C440", Offset = "0xB0B840", VA = "0x10B0C440")]
		internal ConstNode(DataTable table, ValueType type, object constant, bool fParseQuotes)
		{
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000504")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000507")]
		[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00003554 File Offset: 0x00001754
		[Token(Token = "0x6000508")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000356C File Offset: 0x0000176C
		[Token(Token = "0x6000509")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00003584 File Offset: 0x00001784
		[Token(Token = "0x600050A")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000359C File Offset: 0x0000179C
		[Token(Token = "0x600050B")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050D")]
		[Address(RVA = "0xB0BC80", Offset = "0xB0B080", VA = "0x10B0BC80")]
		private object SmallestDecimal(object constant)
		{
			return null;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050E")]
		[Address(RVA = "0xB0BFF0", Offset = "0xB0B3F0", VA = "0x10B0BFF0")]
		private object SmallestNumeric(object constant)
		{
			return null;
		}

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000193")]
		internal readonly object _val;
	}
}
