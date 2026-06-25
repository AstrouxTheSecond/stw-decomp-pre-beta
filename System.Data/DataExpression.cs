using System;
using System.Data.Common;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	internal sealed class DataExpression : IFilter
	{
		// Token: 0x0600050F RID: 1295 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600050F")]
		[Address(RVA = "0x969E70", Offset = "0x969270", VA = "0x10969E70")]
		internal DataExpression(DataTable table, string expression)
		{
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000510")]
		[Address(RVA = "0x969D60", Offset = "0x969160", VA = "0x10969D60")]
		internal DataExpression(DataTable table, string expression, Type type)
		{
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		internal string Expression
		{
			[Token(Token = "0x6000511")]
			[Address(RVA = "0x969E90", Offset = "0x969290", VA = "0x10969E90")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x000035B4 File Offset: 0x000017B4
		[Token(Token = "0x170000D6")]
		internal bool HasValue
		{
			[Token(Token = "0x6000512")]
			[Address(RVA = "0x609360", Offset = "0x608760", VA = "0x10609360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x969570", Offset = "0x968970", VA = "0x10969570")]
		internal void Bind(DataTable table)
		{
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000035CC File Offset: 0x000017CC
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x969630", Offset = "0x968A30", VA = "0x10969630")]
		internal bool DependsOn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x969840", Offset = "0x968C40", VA = "0x10969840")]
		internal object Evaluate()
		{
			return null;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x969660", Offset = "0x968A60", VA = "0x10969660")]
		internal object Evaluate(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000035E4 File Offset: 0x000017E4
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x9698C0", Offset = "0x968CC0", VA = "0x109698C0", Slot = "4")]
		public bool Invoke(DataRow row, DataRowVersion version)
		{
			return default(bool);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000518")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
		internal DataColumn[] GetDependency()
		{
			return null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000035FC File Offset: 0x000017FC
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x9699F0", Offset = "0x968DF0", VA = "0x109699F0")]
		internal bool IsTableAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00003614 File Offset: 0x00001814
		[Token(Token = "0x600051A")]
		[Address(RVA = "0x969A20", Offset = "0x968E20", VA = "0x10969A20")]
		internal static bool IsUnknown(object value)
		{
			return default(bool);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000362C File Offset: 0x0000182C
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x969860", Offset = "0x968C60", VA = "0x10969860")]
		internal bool HasLocalAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00003644 File Offset: 0x00001844
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x969890", Offset = "0x968C90", VA = "0x10969890")]
		internal bool HasRemoteAggregate()
		{
			return default(bool);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000365C File Offset: 0x0000185C
		[Token(Token = "0x600051D")]
		[Address(RVA = "0x969A70", Offset = "0x968E70", VA = "0x10969A70")]
		internal static bool ToBoolean(object value)
		{
			return default(bool);
		}

		// Token: 0x04000194 RID: 404
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000194")]
		internal string _originalExpression;

		// Token: 0x04000195 RID: 405
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000195")]
		private bool _parsed;

		// Token: 0x04000196 RID: 406
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000196")]
		private bool _bound;

		// Token: 0x04000197 RID: 407
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000197")]
		private ExpressionNode _expr;

		// Token: 0x04000198 RID: 408
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000198")]
		private DataTable _table;

		// Token: 0x04000199 RID: 409
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000199")]
		private readonly StorageType _storageType;

		// Token: 0x0400019A RID: 410
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400019A")]
		private readonly Type _dataType;

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400019B")]
		private DataColumn[] _dependency;
	}
}
