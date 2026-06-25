using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000162 RID: 354
	[Token(Token = "0x2000162")]
	internal sealed class LabelScopeInfo
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x6D7030", Offset = "0x6D6430", VA = "0x106D7030")]
		internal LabelScopeInfo(LabelScopeInfo parent, LabelScopeKind kind)
		{
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00004650 File Offset: 0x00002850
		[Token(Token = "0x170001BE")]
		internal bool CanJumpInto
		{
			[Token(Token = "0x60007F8")]
			[Address(RVA = "0x6D7060", Offset = "0x6D6460", VA = "0x106D7060")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00004668 File Offset: 0x00002868
		[Token(Token = "0x60007F9")]
		[Address(RVA = "0x6D6F90", Offset = "0x6D6390", VA = "0x106D6F90")]
		internal bool ContainsTarget(LabelTarget target)
		{
			return default(bool);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x6D6FE0", Offset = "0x6D63E0", VA = "0x106D6FE0")]
		internal bool TryGetLabelInfo(LabelTarget target, out LabelInfo info)
		{
			return default(bool);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007FB")]
		[Address(RVA = "0x6D6F20", Offset = "0x6D6320", VA = "0x106D6F20")]
		internal void AddLabelInfo(LabelTarget target, LabelInfo info)
		{
		}

		// Token: 0x040002D1 RID: 721
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002D1")]
		private HybridReferenceDictionary<LabelTarget, LabelInfo> _labels;

		// Token: 0x040002D2 RID: 722
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002D2")]
		internal readonly LabelScopeKind Kind;

		// Token: 0x040002D3 RID: 723
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002D3")]
		internal readonly LabelScopeInfo Parent;
	}
}
