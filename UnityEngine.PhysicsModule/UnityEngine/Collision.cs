using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class Collision
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public ContactPoint[] contacts
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1062ED0", Offset = "0x10622D0", VA = "0x11062ED0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000008 RID: 8
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000008")]
		internal Vector3 m_Impulse;

		// Token: 0x04000009 RID: 9
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000009")]
		internal Vector3 m_RelativeVelocity;

		// Token: 0x0400000A RID: 10
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000A")]
		internal Rigidbody m_Rigidbody;

		// Token: 0x0400000B RID: 11
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400000B")]
		internal Collider m_Collider;

		// Token: 0x0400000C RID: 12
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400000C")]
		internal int m_ContactCount;

		// Token: 0x0400000D RID: 13
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400000D")]
		internal ContactPoint[] m_ReusedContacts;

		// Token: 0x0400000E RID: 14
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000E")]
		internal ContactPoint[] m_LegacyContacts;
	}
}
