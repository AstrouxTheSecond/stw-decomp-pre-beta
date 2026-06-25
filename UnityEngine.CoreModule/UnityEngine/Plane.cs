using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	[UsedByNativeCode]
	public struct Plane
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000116")]
		[Address(RVA = "0xA26510", Offset = "0xA25910", VA = "0x10A26510")]
		public Plane(Vector3 inNormal, Vector3 inPoint)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000117")]
		[Address(RVA = "0xA26280", Offset = "0xA25680", VA = "0x10A26280")]
		public void SetNormalAndPosition(Vector3 inNormal, Vector3 inPoint)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x6000118")]
		[Address(RVA = "0xA26140", Offset = "0xA25540", VA = "0x10A26140")]
		public bool Raycast(Ray ray, out float enter)
		{
			return default(bool);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000119")]
		[Address(RVA = "0xA26340", Offset = "0xA25740", VA = "0x10A26340", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000083 RID: 131
		[Token(Token = "0x4000083")]
		internal const int size = 16;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000084")]
		private Vector3 m_Normal;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000085")]
		private float m_Distance;
	}
}
