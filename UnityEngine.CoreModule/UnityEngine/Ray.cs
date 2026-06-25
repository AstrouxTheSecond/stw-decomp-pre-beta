using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	public struct Ray
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0xA2B550", Offset = "0xA2A950", VA = "0x10A2B550")]
		public Ray(Vector3 origin, Vector3 direction)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x1700003F")]
		public Vector3 origin
		{
			[Token(Token = "0x600011B")]
			[Address(RVA = "0xA2B590", Offset = "0xA2A990", VA = "0x10A2B590")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x17000040")]
		public Vector3 direction
		{
			[Token(Token = "0x600011C")]
			[Address(RVA = "0x3B9460", Offset = "0x3B8860", VA = "0x103B9460")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x600011D")]
		[Address(RVA = "0xA2B340", Offset = "0xA2A740", VA = "0x10A2B340")]
		public Vector3 GetPoint(float distance)
		{
			return default(Vector3);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600011E")]
		[Address(RVA = "0xA2B430", Offset = "0xA2A830", VA = "0x10A2B430", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000086")]
		private Vector3 m_Origin;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000087")]
		private Vector3 m_Direction;
	}
}
