using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x108B0", Offset = "0xFCB0")]
	public class CharacterController : Collider
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1062CB0", Offset = "0x10620B0", VA = "0x11062CB0")]
		public CollisionFlags Move(Vector3 motion)
		{
			return CollisionFlags.None;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x17000013")]
		public bool isGrounded
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x1062CE0", Offset = "0x10620E0", VA = "0x11062CE0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x10910", Offset = "0xFD10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1062C80", Offset = "0x1062080", VA = "0x11062C80")]
		private CollisionFlags Move_Injected(ref Vector3 motion)
		{
			return CollisionFlags.None;
		}
	}
}
