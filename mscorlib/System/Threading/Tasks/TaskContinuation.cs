using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000368 RID: 872
	[Token(Token = "0x2000368")]
	internal abstract class TaskContinuation
	{
		// Token: 0x06001DEA RID: 7658
		[Token(Token = "0x6001DEA")]
		[Address(Slot = "4")]
		internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask);

		// Token: 0x06001DEB RID: 7659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DEB")]
		[Address(RVA = "0x88CA70", Offset = "0x88BE70", VA = "0x1088CA70")]
		protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection)
		{
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DEC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected TaskContinuation()
		{
		}
	}
}
