using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000367 RID: 871
	[Token(Token = "0x2000367")]
	internal sealed class ContinuationTaskFromTask : Task
	{
		// Token: 0x06001DE8 RID: 7656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE8")]
		[Address(RVA = "0x884100", Offset = "0x883500", VA = "0x10884100")]
		public ContinuationTaskFromTask(Task antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE9")]
		[Address(RVA = "0x884030", Offset = "0x883430", VA = "0x10884030", Slot = "19")]
		internal override void InnerInvoke()
		{
		}

		// Token: 0x040010E1 RID: 4321
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40010E1")]
		private Task m_antecedent;
	}
}
