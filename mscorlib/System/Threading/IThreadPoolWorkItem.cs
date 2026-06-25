using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000326 RID: 806
	[Token(Token = "0x2000326")]
	internal interface IThreadPoolWorkItem
	{
		// Token: 0x06001C63 RID: 7267
		[Token(Token = "0x6001C63")]
		[Address(Slot = "0")]
		void ExecuteWorkItem();

		// Token: 0x06001C64 RID: 7268
		[Token(Token = "0x6001C64")]
		[Address(Slot = "1")]
		void MarkAborted(ThreadAbortException tae);
	}
}
