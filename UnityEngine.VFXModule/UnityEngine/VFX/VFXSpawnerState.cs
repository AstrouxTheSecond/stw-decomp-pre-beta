using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.VFX
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[NativeType]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public sealed class VFXSpawnerState : IDisposable
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
		internal VFXSpawnerState(IntPtr ptr, bool owner)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1071DD0", Offset = "0x10711D0", VA = "0x11071DD0")]
		[RequiredByNativeCode]
		internal static VFXSpawnerState CreateSpawnerStateWrapper()
		{
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1071FD0", Offset = "0x10713D0", VA = "0x11071FD0")]
		[RequiredByNativeCode]
		internal void SetWrapValue(IntPtr ptr)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1071F60", Offset = "0x1071360", VA = "0x11071F60")]
		private void Release()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1071E80", Offset = "0x1071280", VA = "0x11071E80", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1071E20", Offset = "0x1071220", VA = "0x11071E20", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1071F30", Offset = "0x1071330", VA = "0x11071F30")]
		[NativeMethod]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x04000005 RID: 5
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000005")]
		private IntPtr m_Ptr;

		// Token: 0x04000006 RID: 6
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		private bool m_Owner;
	}
}
