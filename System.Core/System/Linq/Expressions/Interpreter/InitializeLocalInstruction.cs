using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001A4 RID: 420
	[Token(Token = "0x20001A4")]
	internal abstract class InitializeLocalInstruction : LocalAccessInstruction
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		internal InitializeLocalInstruction(int index)
		{
		}

		// Token: 0x020001A5 RID: 421
		[Token(Token = "0x20001A5")]
		internal sealed class Reference : InitializeLocalInstruction, IBoxableInstruction
		{
			// Token: 0x06000919 RID: 2329 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000919")]
			[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
			internal Reference(int index)
			{
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x00004D40 File Offset: 0x00002F40
			[Token(Token = "0x600091A")]
			[Address(RVA = "0x6E9370", Offset = "0x6E8770", VA = "0x106E9370", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600091B RID: 2331 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600091B")]
			[Address(RVA = "0x6E92E0", Offset = "0x6E86E0", VA = "0x106E92E0", Slot = "10")]
			public Instruction BoxIfIndexMatches(int index)
			{
				return null;
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x0600091C RID: 2332 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E4")]
			public override string InstructionName
			{
				[Token(Token = "0x600091C")]
				[Address(RVA = "0x6E93B0", Offset = "0x6E87B0", VA = "0x106E93B0", Slot = "9")]
				get
				{
					return null;
				}
			}
		}

		// Token: 0x020001A6 RID: 422
		[Token(Token = "0x20001A6")]
		internal sealed class ImmutableValue : InitializeLocalInstruction, IBoxableInstruction
		{
			// Token: 0x0600091D RID: 2333 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600091D")]
			[Address(RVA = "0x6D0F00", Offset = "0x6D0300", VA = "0x106D0F00")]
			internal ImmutableValue(int index, object defaultValue)
			{
			}

			// Token: 0x0600091E RID: 2334 RVA: 0x00004D58 File Offset: 0x00002F58
			[Token(Token = "0x600091E")]
			[Address(RVA = "0x6D1090", Offset = "0x6D0490", VA = "0x106D1090", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600091F RID: 2335 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600091F")]
			[Address(RVA = "0x6D1030", Offset = "0x6D0430", VA = "0x106D1030", Slot = "10")]
			public Instruction BoxIfIndexMatches(int index)
			{
				return null;
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x06000920 RID: 2336 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E5")]
			public override string InstructionName
			{
				[Token(Token = "0x6000920")]
				[Address(RVA = "0x6D1100", Offset = "0x6D0500", VA = "0x106D1100", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x04000348 RID: 840
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000348")]
			private readonly object _defaultValue;
		}

		// Token: 0x020001A7 RID: 423
		[Token(Token = "0x20001A7")]
		internal sealed class ImmutableBox : InitializeLocalInstruction
		{
			// Token: 0x06000921 RID: 2337 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000921")]
			[Address(RVA = "0x6D0F00", Offset = "0x6D0300", VA = "0x106D0F00")]
			internal ImmutableBox(int index, object defaultValue)
			{
			}

			// Token: 0x06000922 RID: 2338 RVA: 0x00004D70 File Offset: 0x00002F70
			[Token(Token = "0x6000922")]
			[Address(RVA = "0x6D0E50", Offset = "0x6D0250", VA = "0x106D0E50", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x06000923 RID: 2339 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E6")]
			public override string InstructionName
			{
				[Token(Token = "0x6000923")]
				[Address(RVA = "0x6D0F20", Offset = "0x6D0320", VA = "0x106D0F20", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x04000349 RID: 841
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000349")]
			private readonly object _defaultValue;
		}

		// Token: 0x020001A8 RID: 424
		[Token(Token = "0x20001A8")]
		internal sealed class ImmutableRefBox : InitializeLocalInstruction
		{
			// Token: 0x06000924 RID: 2340 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000924")]
			[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
			internal ImmutableRefBox(int index)
			{
			}

			// Token: 0x06000925 RID: 2341 RVA: 0x00004D88 File Offset: 0x00002F88
			[Token(Token = "0x6000925")]
			[Address(RVA = "0x6D0F50", Offset = "0x6D0350", VA = "0x106D0F50", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x06000926 RID: 2342 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E7")]
			public override string InstructionName
			{
				[Token(Token = "0x6000926")]
				[Address(RVA = "0x6D1000", Offset = "0x6D0400", VA = "0x106D1000", Slot = "9")]
				get
				{
					return null;
				}
			}
		}

		// Token: 0x020001A9 RID: 425
		[Token(Token = "0x20001A9")]
		internal sealed class ParameterBox : InitializeLocalInstruction
		{
			// Token: 0x06000927 RID: 2343 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000927")]
			[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
			public ParameterBox(int index)
			{
			}

			// Token: 0x06000928 RID: 2344 RVA: 0x00004DA0 File Offset: 0x00002FA0
			[Token(Token = "0x6000928")]
			[Address(RVA = "0x6E9130", Offset = "0x6E8530", VA = "0x106E9130", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x06000929 RID: 2345 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E8")]
			public override string InstructionName
			{
				[Token(Token = "0x6000929")]
				[Address(RVA = "0x6E91F0", Offset = "0x6E85F0", VA = "0x106E91F0", Slot = "9")]
				get
				{
					return null;
				}
			}
		}

		// Token: 0x020001AA RID: 426
		[Token(Token = "0x20001AA")]
		internal sealed class Parameter : InitializeLocalInstruction, IBoxableInstruction
		{
			// Token: 0x0600092A RID: 2346 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600092A")]
			[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
			internal Parameter(int index)
			{
			}

			// Token: 0x0600092B RID: 2347 RVA: 0x00004DB8 File Offset: 0x00002FB8
			[Token(Token = "0x600092B")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600092C RID: 2348 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600092C")]
			[Address(RVA = "0x6E9220", Offset = "0x6E8620", VA = "0x106E9220", Slot = "10")]
			public Instruction BoxIfIndexMatches(int index)
			{
				return null;
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x0600092D RID: 2349 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001E9")]
			public override string InstructionName
			{
				[Token(Token = "0x600092D")]
				[Address(RVA = "0x6E92B0", Offset = "0x6E86B0", VA = "0x106E92B0", Slot = "9")]
				get
				{
					return null;
				}
			}
		}

		// Token: 0x020001AB RID: 427
		[Token(Token = "0x20001AB")]
		internal sealed class MutableValue : InitializeLocalInstruction, IBoxableInstruction
		{
			// Token: 0x0600092E RID: 2350 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600092E")]
			[Address(RVA = "0x6D0F00", Offset = "0x6D0300", VA = "0x106D0F00")]
			internal MutableValue(int index, Type type)
			{
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x00004DD0 File Offset: 0x00002FD0
			[Token(Token = "0x600092F")]
			[Address(RVA = "0x6E8FC0", Offset = "0x6E83C0", VA = "0x106E8FC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000930 RID: 2352 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000930")]
			[Address(RVA = "0x6E8F60", Offset = "0x6E8360", VA = "0x106E8F60", Slot = "10")]
			public Instruction BoxIfIndexMatches(int index)
			{
				return null;
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x06000931 RID: 2353 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001EA")]
			public override string InstructionName
			{
				[Token(Token = "0x6000931")]
				[Address(RVA = "0x6E9100", Offset = "0x6E8500", VA = "0x106E9100", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x0400034A RID: 842
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400034A")]
			private readonly Type _type;
		}

		// Token: 0x020001AC RID: 428
		[Token(Token = "0x20001AC")]
		internal sealed class MutableBox : InitializeLocalInstruction
		{
			// Token: 0x06000932 RID: 2354 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000932")]
			[Address(RVA = "0x6D0F00", Offset = "0x6D0300", VA = "0x106D0F00")]
			internal MutableBox(int index, Type type)
			{
			}

			// Token: 0x06000933 RID: 2355 RVA: 0x00004DE8 File Offset: 0x00002FE8
			[Token(Token = "0x6000933")]
			[Address(RVA = "0x6E8DD0", Offset = "0x6E81D0", VA = "0x106E8DD0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x06000934 RID: 2356 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001EB")]
			public override string InstructionName
			{
				[Token(Token = "0x6000934")]
				[Address(RVA = "0x6E8F30", Offset = "0x6E8330", VA = "0x106E8F30", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x0400034B RID: 843
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400034B")]
			private readonly Type _type;
		}
	}
}
