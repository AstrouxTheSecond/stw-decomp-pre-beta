using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	internal class SendMouseEvents
	{
		// Token: 0x0600004D RID: 77 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x106B980", Offset = "0x106AD80", VA = "0x1106B980")]
		[RequiredByNativeCode]
		private static void SetMouseMoved()
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x106A9E0", Offset = "0x1069DE0", VA = "0x1106A9E0")]
		[RequiredByNativeCode]
		private static void DoSendMouseEvents(int skipRTCameras)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x106B3F0", Offset = "0x106A7F0", VA = "0x1106B3F0")]
		private static void SendEvents(int i, SendMouseEvents.HitInfo hit)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x106B9D0", Offset = "0x106ADD0", VA = "0x1106B9D0")]
		static SendMouseEvents()
		{
		}

		// Token: 0x0400002C RID: 44
		[Token(Token = "0x400002C")]
		private static bool s_MouseUsed;

		// Token: 0x0400002D RID: 45
		[Token(Token = "0x400002D")]
		private static readonly SendMouseEvents.HitInfo[] m_LastHit;

		// Token: 0x0400002E RID: 46
		[Token(Token = "0x400002E")]
		private static readonly SendMouseEvents.HitInfo[] m_MouseDownHit;

		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002F")]
		private static readonly SendMouseEvents.HitInfo[] m_CurrentHit;

		// Token: 0x04000030 RID: 48
		[Token(Token = "0x4000030")]
		private static Camera[] m_Cameras;

		// Token: 0x0200000E RID: 14
		[Token(Token = "0x200000E")]
		private struct HitInfo
		{
			// Token: 0x06000051 RID: 81 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x1069D30", Offset = "0x1069130", VA = "0x11069D30")]
			public void SendMessage(string name)
			{
			}

			// Token: 0x06000052 RID: 82 RVA: 0x000024D4 File Offset: 0x000006D4
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x1069D60", Offset = "0x1069160", VA = "0x11069D60")]
			public static implicit operator bool(SendMouseEvents.HitInfo exists)
			{
				return default(bool);
			}

			// Token: 0x06000053 RID: 83 RVA: 0x000024EC File Offset: 0x000006EC
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x1069CA0", Offset = "0x10690A0", VA = "0x11069CA0")]
			public static bool Compare(SendMouseEvents.HitInfo lhs, SendMouseEvents.HitInfo rhs)
			{
				return default(bool);
			}

			// Token: 0x04000031 RID: 49
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000031")]
			public GameObject target;

			// Token: 0x04000032 RID: 50
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000032")]
			public Camera camera;
		}
	}
}
