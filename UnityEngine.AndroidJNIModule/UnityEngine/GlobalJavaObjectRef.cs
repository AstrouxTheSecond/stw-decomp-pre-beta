using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	internal class GlobalJavaObjectRef
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x103A000", Offset = "0x1039400", VA = "0x1103A000")]
		public GlobalJavaObjectRef(IntPtr jobject)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1039F40", Offset = "0x1039340", VA = "0x11039F40", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x82CFA0", Offset = "0x82C3A0", VA = "0x1082CFA0")]
		public static implicit operator IntPtr(GlobalJavaObjectRef obj)
		{
			return 0;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1039EA0", Offset = "0x10392A0", VA = "0x11039EA0")]
		public void Dispose()
		{
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000002")]
		private bool m_disposed;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000003")]
		protected IntPtr m_jobject;
	}
}
