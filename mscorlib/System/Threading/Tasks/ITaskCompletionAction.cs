using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000365 RID: 869
	[Token(Token = "0x2000365")]
	internal interface ITaskCompletionAction
	{
		// Token: 0x06001DE4 RID: 7652
		[Token(Token = "0x6001DE4")]
		[Address(Slot = "0")]
		void Invoke(Task completingTask);
	}
}
