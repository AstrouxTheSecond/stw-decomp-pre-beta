using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200005C RID: 92
	[Token(Token = "0x200005C")]
	internal sealed class FunctionNode : ExpressionNode
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x786120", Offset = "0x785520", VA = "0x10786120")]
		internal FunctionNode(DataTable table, string name)
		{
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x7828F0", Offset = "0x781CF0", VA = "0x107828F0")]
		internal void AddArgument(ExpressionNode argument)
		{
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000592")]
		[Address(RVA = "0x782A90", Offset = "0x781E90", VA = "0x10782A90", Slot = "5")]
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000593")]
		[Address(RVA = "0x251AE0", Offset = "0x250EE0", VA = "0x10251AE0", Slot = "6")]
		internal override object Eval()
		{
			return null;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x784940", Offset = "0x783D40", VA = "0x10784940", Slot = "7")]
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x7848F0", Offset = "0x783CF0", VA = "0x107848F0", Slot = "8")]
		internal override object Eval(int[] recordNos)
		{
			return null;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000380C File Offset: 0x00001A0C
		[Token(Token = "0x6000596")]
		[Address(RVA = "0x785590", Offset = "0x784990", VA = "0x10785590", Slot = "9")]
		internal override bool IsConstant()
		{
			return default(bool);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00003824 File Offset: 0x00001A24
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x7855E0", Offset = "0x7849E0", VA = "0x107855E0", Slot = "10")]
		internal override bool IsTableConstant()
		{
			return default(bool);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0000383C File Offset: 0x00001A3C
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x7854B0", Offset = "0x7848B0", VA = "0x107854B0", Slot = "11")]
		internal override bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00003854 File Offset: 0x00001A54
		[Token(Token = "0x6000599")]
		[Address(RVA = "0x785520", Offset = "0x784920", VA = "0x10785520", Slot = "12")]
		internal override bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000386C File Offset: 0x00001A6C
		[Token(Token = "0x600059A")]
		[Address(RVA = "0x782F70", Offset = "0x782370", VA = "0x10782F70", Slot = "14")]
		internal override bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059B")]
		[Address(RVA = "0x785650", Offset = "0x784A50", VA = "0x10785650", Slot = "13")]
		internal override ExpressionNode Optimize()
		{
			return null;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059C")]
		[Address(RVA = "0x785270", Offset = "0x784670", VA = "0x10785270")]
		private Type GetDataType(ExpressionNode node)
		{
			return null;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059D")]
		[Address(RVA = "0x782FF0", Offset = "0x7823F0", VA = "0x10782FF0")]
		private object EvalFunction(FunctionId id, object[] argumentValues, DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00003884 File Offset: 0x00001A84
		[Token(Token = "0x170000DA")]
		internal FunctionId Aggregate
		{
			[Token(Token = "0x600059E")]
			[Address(RVA = "0x786220", Offset = "0x785620", VA = "0x10786220")]
			get
			{
				return FunctionId.Ascii;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000389C File Offset: 0x00001A9C
		[Token(Token = "0x170000DB")]
		internal bool IsAggregate
		{
			[Token(Token = "0x600059F")]
			[Address(RVA = "0x7862B0", Offset = "0x7856B0", VA = "0x107862B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005A0")]
		[Address(RVA = "0x782D50", Offset = "0x782150", VA = "0x10782D50")]
		internal void Check()
		{
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x7857F0", Offset = "0x784BF0", VA = "0x107857F0")]
		static FunctionNode()
		{
		}

		// Token: 0x040001DF RID: 479
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001DF")]
		internal readonly string _name;

		// Token: 0x040001E0 RID: 480
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001E0")]
		internal readonly int _info;

		// Token: 0x040001E1 RID: 481
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001E1")]
		internal int _argumentCount;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001E2")]
		internal ExpressionNode[] _arguments;

		// Token: 0x040001E3 RID: 483
		[Token(Token = "0x40001E3")]
		private static readonly Function[] s_funcs;
	}
}
