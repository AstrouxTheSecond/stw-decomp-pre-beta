using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000193 RID: 403
	[Token(Token = "0x2000193")]
	internal sealed class PropertyByRefUpdater : ByRefUpdater
	{
		// Token: 0x060008CF RID: 2255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CF")]
		[Address(RVA = "0xA19A30", Offset = "0xA18E30", VA = "0x10A19A30")]
		public PropertyByRefUpdater(LocalDefinition? obj, PropertyInfo property, int argumentIndex)
		{
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D0")]
		[Address(RVA = "0xA198F0", Offset = "0xA18CF0", VA = "0x10A198F0", Slot = "4")]
		public override void Update(InterpretedFrame frame, object value)
		{
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D1")]
		[Address(RVA = "0xA197F0", Offset = "0xA18BF0", VA = "0x10A197F0", Slot = "5")]
		public override void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
		}

		// Token: 0x04000339 RID: 825
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000339")]
		private readonly LocalDefinition? _object;

		// Token: 0x0400033A RID: 826
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400033A")]
		private readonly PropertyInfo _property;
	}
}
