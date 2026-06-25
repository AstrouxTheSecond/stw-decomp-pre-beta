using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x20000A0")]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class ResourceRequest : AsyncOperation
	{
		// Token: 0x0400035D RID: 861
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400035D")]
		internal string m_Path;

		// Token: 0x0400035E RID: 862
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400035E")]
		internal Type m_Type;
	}
}
