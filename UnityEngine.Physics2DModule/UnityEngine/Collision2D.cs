using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class Collision2D
	{
		// Token: 0x04000012 RID: 18
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000012")]
		internal int m_Collider;

		// Token: 0x04000013 RID: 19
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000013")]
		internal int m_OtherCollider;

		// Token: 0x04000014 RID: 20
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000014")]
		internal int m_Rigidbody;

		// Token: 0x04000015 RID: 21
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000015")]
		internal int m_OtherRigidbody;

		// Token: 0x04000016 RID: 22
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000016")]
		internal Vector2 m_RelativeVelocity;

		// Token: 0x04000017 RID: 23
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000017")]
		internal int m_Enabled;

		// Token: 0x04000018 RID: 24
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000018")]
		internal int m_ContactCount;

		// Token: 0x04000019 RID: 25
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000019")]
		internal ContactPoint2D[] m_ReusedContacts;

		// Token: 0x0400001A RID: 26
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400001A")]
		internal ContactPoint2D[] m_LegacyContacts;
	}
}
