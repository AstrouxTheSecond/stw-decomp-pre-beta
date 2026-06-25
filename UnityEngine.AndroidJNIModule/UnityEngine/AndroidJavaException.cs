using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public sealed class AndroidJavaException : Exception
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1037F10", Offset = "0x1037310", VA = "0x11037F10")]
		internal AndroidJavaException(string message, string javaStackTrace)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000001")]
		public override string StackTrace
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1037F70", Offset = "0x1037370", VA = "0x11037F70", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000001")]
		private string mJavaStackTrace;
	}
}
