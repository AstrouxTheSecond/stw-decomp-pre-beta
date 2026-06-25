using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public class AndroidJavaObject : IDisposable
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x1038880", Offset = "0x1037C80", VA = "0x11038880")]
		public AndroidJavaObject(string className, params object[] args)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x1038260", Offset = "0x1037660", VA = "0x11038260", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
		public IntPtr GetRawObject()
		{
			return 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100")]
		public IntPtr GetRawClass()
		{
			return 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xB72640", Offset = "0xB71A40", VA = "0x10B72640")]
		public ReturnType Call<ReturnType>(string methodName, params object[] args)
		{
			return null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xB72640", Offset = "0xB71A40", VA = "0x10B72640")]
		public ReturnType CallStatic<ReturnType>(string methodName, params object[] args)
		{
			return null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x10381E0", Offset = "0x10375E0", VA = "0x110381E0")]
		protected void DebugPrint(string msg)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x10383C0", Offset = "0x10377C0", VA = "0x110383C0")]
		private void _AndroidJavaObject(string className, params object[] args)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x10387C0", Offset = "0x1037BC0", VA = "0x110387C0")]
		internal AndroidJavaObject(IntPtr jobject)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal AndroidJavaObject()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1038310", Offset = "0x1037710", VA = "0x11038310", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x10382D0", Offset = "0x10376D0", VA = "0x110382D0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xB74720", Offset = "0xB73B20", VA = "0x10B74720")]
		protected ReturnType _Call<ReturnType>(string methodName, params object[] args)
		{
			return null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000021")]
		[Address(RVA = "0xB73330", Offset = "0xB72730", VA = "0x10B73330")]
		protected ReturnType _CallStatic<ReturnType>(string methodName, params object[] args)
		{
			return null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x10380C0", Offset = "0x10374C0", VA = "0x110380C0")]
		internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject)
		{
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1037FA0", Offset = "0x10373A0", VA = "0x11037FA0")]
		internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass)
		{
			return null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000024")]
		[Address(RVA = "0xB72670", Offset = "0xB71A70", VA = "0x10B72670")]
		internal static ReturnType FromJavaArrayDeleteLocalRef<ReturnType>(IntPtr jobject)
		{
			return null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
		protected IntPtr _GetRawObject()
		{
			return 0;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100")]
		protected IntPtr _GetRawClass()
		{
			return 0;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1038790", Offset = "0x1037B90", VA = "0x11038790")]
		static AndroidJavaObject()
		{
		}

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		private static bool enableDebugPrints;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		internal GlobalJavaObjectRef m_jobject;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000B")]
		internal GlobalJavaObjectRef m_jclass;
	}
}
