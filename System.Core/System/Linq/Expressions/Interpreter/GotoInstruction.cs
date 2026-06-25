using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000EC RID: 236
	[Token(Token = "0x20000EC")]
	internal sealed class GotoInstruction : IndexedBranchInstruction
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000169")]
		public override string InstructionName
		{
			[Token(Token = "0x6000612")]
			[Address(RVA = "0x9BED40", Offset = "0x9BE140", VA = "0x109BED40", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x1700016A")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000613")]
			[Address(RVA = "0x9B3F20", Offset = "0x9B3320", VA = "0x109B3F20", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x1700016B")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000614")]
			[Address(RVA = "0x6D72F0", Offset = "0x6D66F0", VA = "0x106D72F0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x9BED10", Offset = "0x9BE110", VA = "0x109BED10")]
		private GotoInstruction(int targetIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue)
		{
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x9BEAB0", Offset = "0x9BDEB0", VA = "0x109BEAB0")]
		internal static GotoInstruction Create(int labelIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue)
		{
			return null;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x9BEC10", Offset = "0x9BE010", VA = "0x109BEC10", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x9BECD0", Offset = "0x9BE0D0", VA = "0x109BECD0")]
		static GotoInstruction()
		{
		}

		// Token: 0x04000203 RID: 515
		[Token(Token = "0x4000203")]
		private static readonly GotoInstruction[] s_cache;

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000204")]
		private readonly bool _hasResult;

		// Token: 0x04000205 RID: 517
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000205")]
		private readonly bool _hasValue;

		// Token: 0x04000206 RID: 518
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000206")]
		private readonly bool _labelTargetGetsValue;
	}
}
