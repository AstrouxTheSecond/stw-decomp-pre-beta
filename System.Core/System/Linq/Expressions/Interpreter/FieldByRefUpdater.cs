using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000192 RID: 402
	[Token(Token = "0x2000192")]
	internal sealed class FieldByRefUpdater : ByRefUpdater
	{
		// Token: 0x060008CC RID: 2252 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CC")]
		[Address(RVA = "0x9BE5F0", Offset = "0x9BD9F0", VA = "0x109BE5F0")]
		public FieldByRefUpdater(LocalDefinition? obj, FieldInfo field, int argumentIndex)
		{
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CD")]
		[Address(RVA = "0x9BE560", Offset = "0x9BD960", VA = "0x109BE560", Slot = "4")]
		public override void Update(InterpretedFrame frame, object value)
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CE")]
		[Address(RVA = "0x9BE4E0", Offset = "0x9BD8E0", VA = "0x109BE4E0", Slot = "5")]
		public override void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
		}

		// Token: 0x04000337 RID: 823
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000337")]
		private readonly LocalDefinition? _object;

		// Token: 0x04000338 RID: 824
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000338")]
		private readonly FieldInfo _field;
	}
}
