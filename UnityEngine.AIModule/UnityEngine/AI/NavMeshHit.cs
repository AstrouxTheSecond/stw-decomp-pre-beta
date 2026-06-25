using System;
using Cpp2IlInjected;

namespace UnityEngine.AI
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x2A90", Offset = "0x1E90")]
	public struct NavMeshHit
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		public Vector3 position
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0xA2B590", Offset = "0xA2A990", VA = "0x10A2B590")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		private Vector3 m_Position;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		private Vector3 m_Normal;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000003")]
		private float m_Distance;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000004")]
		private int m_Mask;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000005")]
		private int m_Hit;
	}
}
