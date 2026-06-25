using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200015E RID: 350
	[Token(Token = "0x200015E")]
	internal sealed class Interpreter
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x6D6300", Offset = "0x6D5700", VA = "0x106D6300")]
		internal Interpreter(string name, LocalVariables locals, InstructionArray instructions, DebugInfo[] debugInfos)
		{
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B7")]
		internal string Name
		{
			[Token(Token = "0x60007E0")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000045C0 File Offset: 0x000027C0
		[Token(Token = "0x170001B8")]
		internal int LocalCount
		{
			[Token(Token = "0x60007E1")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x000045D8 File Offset: 0x000027D8
		[Token(Token = "0x170001B9")]
		internal int ClosureSize
		{
			[Token(Token = "0x60007E2")]
			[Address(RVA = "0x6D6360", Offset = "0x6D5760", VA = "0x106D6360")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x170001BA")]
		internal InstructionArray Instructions
		{
			[Token(Token = "0x60007E3")]
			[Address(RVA = "0x6D63A0", Offset = "0x6D57A0", VA = "0x106D63A0")]
			get
			{
				return default(InstructionArray);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BB")]
		internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
		{
			[Token(Token = "0x60007E4")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x6D6230", Offset = "0x6D5630", VA = "0x106D6230")]
		public void Run(InterpretedFrame frame)
		{
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x6D62B0", Offset = "0x6D56B0", VA = "0x106D62B0")]
		static Interpreter()
		{
		}

		// Token: 0x040002B8 RID: 696
		[Token(Token = "0x40002B8")]
		internal static readonly object NoValue;

		// Token: 0x040002B9 RID: 697
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002B9")]
		private readonly InstructionArray _instructions;

		// Token: 0x040002BA RID: 698
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002BA")]
		internal readonly object[] _objects;

		// Token: 0x040002BB RID: 699
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002BB")]
		internal readonly RuntimeLabel[] _labels;

		// Token: 0x040002BC RID: 700
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002BC")]
		internal readonly DebugInfo[] _debugInfos;

		// Token: 0x040002BD RID: 701
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002BD")]
		[CompilerGenerated]
		private readonly string <Name>k__BackingField;

		// Token: 0x040002BE RID: 702
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002BE")]
		[CompilerGenerated]
		private readonly int <LocalCount>k__BackingField;

		// Token: 0x040002BF RID: 703
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002BF")]
		[CompilerGenerated]
		private readonly Dictionary<ParameterExpression, LocalVariable> <ClosureVariables>k__BackingField;
	}
}
