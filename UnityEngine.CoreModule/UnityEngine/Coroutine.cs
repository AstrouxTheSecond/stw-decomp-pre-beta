using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x12940", Offset = "0x11D40")]
	[StructLayout(0)]
	public sealed class Coroutine : YieldInstruction
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private Coroutine()
		{
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050E")]
		[Address(RVA = "0xA902C0", Offset = "0xA8F6C0", VA = "0x10A902C0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050F")]
		[Address(RVA = "0xA90380", Offset = "0xA8F780", VA = "0x10A90380")]
		[FreeFunction]
		private static void ReleaseCoroutine(IntPtr ptr)
		{
		}

		// Token: 0x04000370 RID: 880
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000370")]
		internal IntPtr m_Ptr;
	}
}
