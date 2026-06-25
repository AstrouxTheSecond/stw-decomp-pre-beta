using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public class AndroidJavaProxy
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1039390", Offset = "0x1038790", VA = "0x11039390")]
		public AndroidJavaProxy(string javaInterface)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1039410", Offset = "0x1038810", VA = "0x11039410")]
		public AndroidJavaProxy(AndroidJavaClass javaInterface)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x10388A0", Offset = "0x1037CA0", VA = "0x110388A0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1038C60", Offset = "0x1038060", VA = "0x11038C60", Slot = "4")]
		public virtual AndroidJavaObject Invoke(string methodName, object[] args)
		{
			return null;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1038AE0", Offset = "0x1037EE0", VA = "0x11038AE0", Slot = "5")]
		public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs)
		{
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1038990", Offset = "0x1037D90", VA = "0x11038990")]
		internal AndroidJavaObject GetProxyObject()
		{
			return null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x10389F0", Offset = "0x1037DF0", VA = "0x110389F0")]
		internal IntPtr GetRawProxy()
		{
			return 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x10392F0", Offset = "0x10386F0", VA = "0x110392F0")]
		static AndroidJavaProxy()
		{
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000005")]
		public readonly AndroidJavaClass javaInterface;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		internal IntPtr proxyObject;

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		private static readonly GlobalJavaObjectRef s_JavaLangSystemClass;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		private static readonly IntPtr s_HashCodeMethodID;
	}
}
