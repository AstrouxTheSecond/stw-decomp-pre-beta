using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000194 RID: 404
	[Token(Token = "0x2000194")]
	internal sealed class IndexMethodByRefUpdater : ByRefUpdater
	{
		// Token: 0x060008D2 RID: 2258 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x9C1E90", Offset = "0x9C1290", VA = "0x109C1E90")]
		public IndexMethodByRefUpdater(LocalDefinition? obj, LocalDefinition[] args, MethodInfo indexer, int argumentIndex)
		{
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0x9C1C50", Offset = "0x9C1050", VA = "0x109C1C50", Slot = "4")]
		public override void Update(InterpretedFrame frame, object value)
		{
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D4")]
		[Address(RVA = "0x9C1B40", Offset = "0x9C0F40", VA = "0x109C1B40", Slot = "5")]
		public override void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
		}

		// Token: 0x0400033B RID: 827
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400033B")]
		private readonly MethodInfo _indexer;

		// Token: 0x0400033C RID: 828
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400033C")]
		private readonly LocalDefinition? _obj;

		// Token: 0x0400033D RID: 829
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400033D")]
		private readonly LocalDefinition[] _args;
	}
}
