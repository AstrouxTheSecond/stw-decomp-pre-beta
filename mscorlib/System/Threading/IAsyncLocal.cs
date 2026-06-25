using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000308 RID: 776
	[Token(Token = "0x2000308")]
	internal interface IAsyncLocal
	{
		// Token: 0x06001BA3 RID: 7075
		[Token(Token = "0x6001BA3")]
		[Address(Slot = "0")]
		void OnValueChanged(object previousValue, object currentValue, bool contextChanged);
	}
}
