using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class ControllerColliderHit
	{
		// Token: 0x04000001 RID: 1
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		internal CharacterController m_Controller;

		// Token: 0x04000002 RID: 2
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		internal Collider m_Collider;

		// Token: 0x04000003 RID: 3
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000003")]
		internal Vector3 m_Point;

		// Token: 0x04000004 RID: 4
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000004")]
		internal Vector3 m_Normal;

		// Token: 0x04000005 RID: 5
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000005")]
		internal Vector3 m_MoveDirection;

		// Token: 0x04000006 RID: 6
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000006")]
		internal float m_MoveLength;

		// Token: 0x04000007 RID: 7
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000007")]
		internal int m_Push;
	}
}
