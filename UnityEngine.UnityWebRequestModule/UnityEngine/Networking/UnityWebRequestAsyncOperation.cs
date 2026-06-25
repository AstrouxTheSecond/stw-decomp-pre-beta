using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Networking
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3BEB0", Offset = "0x3B2B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3BEB0", Offset = "0x3B2B0")]
	[StructLayout(0)]
	public class UnityWebRequestAsyncOperation : AsyncOperation
	{
		// Token: 0x17000002 RID: 2
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000002")]
		internal UnityWebRequest webRequest
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public UnityWebRequestAsyncOperation()
		{
		}

		// Token: 0x0400000B RID: 11
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private UnityWebRequest <webRequest>k__BackingField;
	}
}
