using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E2 RID: 226
	[Token(Token = "0x20000E2")]
	internal sealed class BranchLabel
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00003528 File Offset: 0x00001728
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000151")]
		internal int LabelIndex
		{
			[Token(Token = "0x60005D6")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60005D7")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x17000152")]
		internal bool HasRuntimeLabel
		{
			[Token(Token = "0x60005D8")]
			[Address(RVA = "0x9B4210", Offset = "0x9B3610", VA = "0x109B4210")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x17000153")]
		internal int TargetIndex
		{
			[Token(Token = "0x60005D9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x9B4190", Offset = "0x9B3590", VA = "0x109B4190")]
		internal RuntimeLabel ToRuntimeLabel()
		{
			return default(RuntimeLabel);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x9B4030", Offset = "0x9B3430", VA = "0x109B4030")]
		internal void Mark(InstructionList instructions)
		{
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x9B3F60", Offset = "0x9B3360", VA = "0x109B3F60")]
		internal void AddBranch(InstructionList instructions, int branchIndex)
		{
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x9B4000", Offset = "0x9B3400", VA = "0x109B4000")]
		internal void FixupBranch(InstructionList instructions, int branchIndex)
		{
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x9B41D0", Offset = "0x9B35D0", VA = "0x109B41D0")]
		public BranchLabel()
		{
		}

		// Token: 0x040001F3 RID: 499
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001F3")]
		private int _targetIndex;

		// Token: 0x040001F4 RID: 500
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001F4")]
		private int _stackDepth;

		// Token: 0x040001F5 RID: 501
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001F5")]
		private int _continuationStackDepth;

		// Token: 0x040001F6 RID: 502
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001F6")]
		private List<int> _forwardBranchFixups;

		// Token: 0x040001F7 RID: 503
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001F7")]
		[CompilerGenerated]
		private int <LabelIndex>k__BackingField;
	}
}
