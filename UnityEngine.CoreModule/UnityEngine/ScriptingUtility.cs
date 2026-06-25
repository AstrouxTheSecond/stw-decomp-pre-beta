using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C3 RID: 195
	[Token(Token = "0x20000C3")]
	internal class ScriptingUtility
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x000052F8 File Offset: 0x000034F8
		[Token(Token = "0x6000576")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		[RequiredByNativeCode]
		private static bool IsManagedCodeWorking()
		{
			return default(bool);
		}

		// Token: 0x020000C4 RID: 196
		[Token(Token = "0x20000C4")]
		private struct TestClass
		{
			// Token: 0x0400037B RID: 891
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400037B")]
			public int value;
		}
	}
}
