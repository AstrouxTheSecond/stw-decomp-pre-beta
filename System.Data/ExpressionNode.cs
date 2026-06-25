using System;
using System.Collections.Generic;
using System.Data.Common;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000051 RID: 81
	[Token(Token = "0x2000051")]
	internal abstract class ExpressionNode
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600051E")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		protected ExpressionNode(DataTable table)
		{
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D7")]
		internal IFormatProvider FormatProvider
		{
			[Token(Token = "0x600051F")]
			[Address(RVA = "0x77D100", Offset = "0x77C500", VA = "0x1077D100")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00003674 File Offset: 0x00001874
		[Token(Token = "0x170000D8")]
		internal virtual bool IsSqlColumn
		{
			[Token(Token = "0x6000520")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D9")]
		protected DataTable table
		{
			[Token(Token = "0x6000521")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000522")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		protected void BindTable(DataTable table)
		{
		}

		// Token: 0x06000523 RID: 1315
		[Token(Token = "0x6000523")]
		[Address(Slot = "5")]
		internal abstract void Bind(DataTable table, List<DataColumn> list);

		// Token: 0x06000524 RID: 1316
		[Token(Token = "0x6000524")]
		[Address(Slot = "6")]
		internal abstract object Eval();

		// Token: 0x06000525 RID: 1317
		[Token(Token = "0x6000525")]
		[Address(Slot = "7")]
		internal abstract object Eval(DataRow row, DataRowVersion version);

		// Token: 0x06000526 RID: 1318
		[Token(Token = "0x6000526")]
		[Address(Slot = "8")]
		internal abstract object Eval(int[] recordNos);

		// Token: 0x06000527 RID: 1319
		[Token(Token = "0x6000527")]
		[Address(Slot = "9")]
		internal abstract bool IsConstant();

		// Token: 0x06000528 RID: 1320
		[Token(Token = "0x6000528")]
		[Address(Slot = "10")]
		internal abstract bool IsTableConstant();

		// Token: 0x06000529 RID: 1321
		[Token(Token = "0x6000529")]
		[Address(Slot = "11")]
		internal abstract bool HasLocalAggregate();

		// Token: 0x0600052A RID: 1322
		[Token(Token = "0x600052A")]
		[Address(Slot = "12")]
		internal abstract bool HasRemoteAggregate();

		// Token: 0x0600052B RID: 1323
		[Token(Token = "0x600052B")]
		[Address(Slot = "13")]
		internal abstract ExpressionNode Optimize();

		// Token: 0x0600052C RID: 1324 RVA: 0x0000368C File Offset: 0x0000188C
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "14")]
		internal virtual bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000036A4 File Offset: 0x000018A4
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x77CF30", Offset = "0x77C330", VA = "0x1077CF30")]
		internal static bool IsInteger(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000036BC File Offset: 0x000018BC
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x77CEE0", Offset = "0x77C2E0", VA = "0x1077CEE0")]
		internal static bool IsIntegerSql(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000036D4 File Offset: 0x000018D4
		[Token(Token = "0x600052F")]
		[Address(RVA = "0x77D070", Offset = "0x77C470", VA = "0x1077D070")]
		internal static bool IsSigned(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000036EC File Offset: 0x000018EC
		[Token(Token = "0x6000530")]
		[Address(RVA = "0x77D030", Offset = "0x77C430", VA = "0x1077D030")]
		internal static bool IsSignedSql(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00003704 File Offset: 0x00001904
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x77D0D0", Offset = "0x77C4D0", VA = "0x1077D0D0")]
		internal static bool IsUnsigned(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0000371C File Offset: 0x0000191C
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x77D0A0", Offset = "0x77C4A0", VA = "0x1077D0A0")]
		internal static bool IsUnsignedSql(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00003734 File Offset: 0x00001934
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x77CFE0", Offset = "0x77C3E0", VA = "0x1077CFE0")]
		internal static bool IsNumeric(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0000374C File Offset: 0x0000194C
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x77CF70", Offset = "0x77C370", VA = "0x1077CF70")]
		internal static bool IsNumericSql(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00003764 File Offset: 0x00001964
		[Token(Token = "0x6000535")]
		[Address(RVA = "0x77CEC0", Offset = "0x77C2C0", VA = "0x1077CEC0")]
		internal static bool IsFloat(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0000377C File Offset: 0x0000197C
		[Token(Token = "0x6000536")]
		[Address(RVA = "0x77CE90", Offset = "0x77C290", VA = "0x1077CE90")]
		internal static bool IsFloatSql(StorageType type)
		{
			return default(bool);
		}

		// Token: 0x0400019C RID: 412
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019C")]
		private DataTable _table;
	}
}
