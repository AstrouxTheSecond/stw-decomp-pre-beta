using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000035")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x45BC0", Offset = "0x44FC0")]
	[StructLayout(0)]
	public class CullingGroup
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0xA90C70", Offset = "0xA90070", VA = "0x10A90C70")]
		[RequiredByNativeCode]
		private static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count)
		{
		}

		// Token: 0x04000078 RID: 120
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000078")]
		internal IntPtr m_Ptr;

		// Token: 0x04000079 RID: 121
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000079")]
		private CullingGroup.StateChanged m_OnStateChanged;

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060000E2 RID: 226
		[Token(Token = "0x2000036")]
		public delegate void StateChanged(CullingGroupEvent sphere);
	}
}
