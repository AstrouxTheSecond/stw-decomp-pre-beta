using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200015F RID: 351
	[Token(Token = "0x200015F")]
	internal sealed class LabelInfo
	{
		// Token: 0x060007E7 RID: 2023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E7")]
		[Address(RVA = "0x6D6E40", Offset = "0x6D6240", VA = "0x106D6E40")]
		internal LabelInfo(LabelTarget node)
		{
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0x6D6A50", Offset = "0x6D5E50", VA = "0x106D6A50")]
		internal BranchLabel GetLabel(LightCompiler compiler)
		{
			return null;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0x6D6A90", Offset = "0x6D5E90", VA = "0x106D6A90")]
		internal void Reference(LabelScopeInfo block)
		{
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0x6D6490", Offset = "0x6D5890", VA = "0x106D6490")]
		internal void Define(LabelScopeInfo block)
		{
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x6D6B60", Offset = "0x6D5F60", VA = "0x106D6B60")]
		private void ValidateJump(LabelScopeInfo reference)
		{
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007EC")]
		[Address(RVA = "0x6D6AF0", Offset = "0x6D5EF0", VA = "0x106D6AF0")]
		internal void ValidateFinish()
		{
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007ED")]
		[Address(RVA = "0x6D6860", Offset = "0x6D5C60", VA = "0x106D6860")]
		private void EnsureLabel(LightCompiler compiler)
		{
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00004608 File Offset: 0x00002808
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x6D67E0", Offset = "0x6D5BE0", VA = "0x106D67E0")]
		private bool DefinedIn(LabelScopeInfo scope)
		{
			return default(bool);
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x170001BC")]
		private bool HasDefinitions
		{
			[Token(Token = "0x60007EF")]
			[Address(RVA = "0x609360", Offset = "0x608760", VA = "0x10609360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F0")]
		[Address(RVA = "0x6D68A0", Offset = "0x6D5CA0", VA = "0x106D68A0")]
		private LabelScopeInfo FirstDefinition()
		{
			return null;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007F1")]
		[Address(RVA = "0x6D63C0", Offset = "0x6D57C0", VA = "0x106D63C0")]
		private void AddDefinition(LabelScopeInfo scope)
		{
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x170001BD")]
		private bool HasMultipleDefinitions
		{
			[Token(Token = "0x60007F2")]
			[Address(RVA = "0x6D6EA0", Offset = "0x6D62A0", VA = "0x106D6EA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F3")]
		[Address(RVA = "0xBE1280", Offset = "0xBE0680", VA = "0x10BE1280")]
		internal static T CommonNode<T>(T first, T second, Func<T, T> parent) where T : class
		{
			return null;
		}

		// Token: 0x040002C0 RID: 704
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002C0")]
		private readonly LabelTarget _node;

		// Token: 0x040002C1 RID: 705
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002C1")]
		private BranchLabel _label;

		// Token: 0x040002C2 RID: 706
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C2")]
		private object _definitions;

		// Token: 0x040002C3 RID: 707
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002C3")]
		private readonly List<LabelScopeInfo> _references;

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C4")]
		private bool _acrossBlockJump;

		// Token: 0x02000160 RID: 352
		[Token(Token = "0x2000160")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060007F4 RID: 2036 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60007F4")]
			[Address(RVA = "0x6E9620", Offset = "0x6E8A20", VA = "0x106E9620")]
			static <>c()
			{
			}

			// Token: 0x060007F5 RID: 2037 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60007F5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060007F6 RID: 2038 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007F6")]
			[Address(RVA = "0x6E9600", Offset = "0x6E8A00", VA = "0x106E9600")]
			internal LabelScopeInfo <ValidateJump>b__9_0(LabelScopeInfo b)
			{
				return null;
			}

			// Token: 0x040002C5 RID: 709
			[Token(Token = "0x40002C5")]
			public static readonly LabelInfo.<>c <>9;

			// Token: 0x040002C6 RID: 710
			[Token(Token = "0x40002C6")]
			public static Func<LabelScopeInfo, LabelScopeInfo> <>9__9_0;
		}
	}
}
