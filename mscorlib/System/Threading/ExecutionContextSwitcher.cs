using System;
using System.Runtime.ExceptionServices;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x0200030E RID: 782
	[Token(Token = "0x200030E")]
	internal struct ExecutionContextSwitcher
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x00012570 File Offset: 0x00010770
		[Token(Token = "0x6001BB3")]
		[Address(RVA = "0x884BE0", Offset = "0x883FE0", VA = "0x10884BE0")]
		[HandleProcessCorruptedStateExceptions]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B6B0", Offset = "0x1AAB0")]
		internal bool UndoNoThrow()
		{
			return default(bool);
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BB4")]
		[Address(RVA = "0x884CB0", Offset = "0x8840B0", VA = "0x10884CB0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		internal void Undo()
		{
		}

		// Token: 0x04000F8B RID: 3979
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F8B")]
		internal ExecutionContext.Reader outerEC;

		// Token: 0x04000F8C RID: 3980
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000F8C")]
		internal bool outerECBelongsToScope;

		// Token: 0x04000F8D RID: 3981
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F8D")]
		internal object hecsw;

		// Token: 0x04000F8E RID: 3982
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F8E")]
		internal Thread thread;
	}
}
