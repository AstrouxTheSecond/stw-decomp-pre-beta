using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200009B RID: 155
	[Token(Token = "0x200006B")]
	[Serializable]
	public struct Mesh_Extents
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x2B0510", Offset = "0x2AF910", VA = "0x102B0510")]
		public Mesh_Extents(Vector2 min, Vector2 max)
		{
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000518")]
		[Address(RVA = "0x2B23F0", Offset = "0x2B17F0", VA = "0x102B23F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400054F RID: 1359
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004BA")]
		public Vector2 min;

		// Token: 0x04000550 RID: 1360
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004BB")]
		public Vector2 max;
	}
}
