using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10700", Offset = "0xFB00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10700", Offset = "0xFB00")]
	[StructLayout(0)]
	public class AsyncOperation : YieldInstruction
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0xA8B9F0", Offset = "0xA8ADF0", VA = "0x10A8B9F0")]
		[NativeMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x10810", Offset = "0xFC10")]
		private static void InternalDestroy(IntPtr ptr)
		{
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00005058 File Offset: 0x00003258
		[Token(Token = "0x17000113")]
		public bool isDone
		{
			[Token(Token = "0x60004D5")]
			[Address(RVA = "0xA8BA70", Offset = "0xA8AE70", VA = "0x10A8BA70")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000114 RID: 276
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000114")]
		public bool allowSceneActivation
		{
			[Token(Token = "0x60004D6")]
			[Address(RVA = "0xA8BAA0", Offset = "0xA8AEA0", VA = "0x10A8BAA0")]
			[NativeMethod]
			set
			{
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0xA8B930", Offset = "0xA8AD30", VA = "0x10A8B930", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0xA8BA20", Offset = "0xA8AE20", VA = "0x10A8BA20")]
		[RequiredByNativeCode]
		internal void InvokeCompletionEvent()
		{
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public AsyncOperation()
		{
		}

		// Token: 0x0400035F RID: 863
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400035F")]
		internal IntPtr m_Ptr;

		// Token: 0x04000360 RID: 864
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000360")]
		private Action<AsyncOperation> m_completeCallback;
	}
}
