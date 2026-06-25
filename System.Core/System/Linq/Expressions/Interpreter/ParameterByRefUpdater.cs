using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000190 RID: 400
	[Token(Token = "0x2000190")]
	internal sealed class ParameterByRefUpdater : ByRefUpdater
	{
		// Token: 0x060008C7 RID: 2247 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008C7")]
		[Address(RVA = "0xA19720", Offset = "0xA18B20", VA = "0x10A19720")]
		public ParameterByRefUpdater(LocalVariable parameter, int argumentIndex)
		{
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008C8")]
		[Address(RVA = "0xA195C0", Offset = "0xA189C0", VA = "0x10A195C0", Slot = "4")]
		public override void Update(InterpretedFrame frame, object value)
		{
		}

		// Token: 0x04000334 RID: 820
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000334")]
		private readonly LocalVariable _parameter;
	}
}
