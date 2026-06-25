using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000095 RID: 149
	[Token(Token = "0x2000065")]
	[Serializable]
	public struct VertexGradient
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050E")]
		[Address(RVA = "0x1042E20", Offset = "0x1042220", VA = "0x11042E20")]
		public VertexGradient(Color color)
		{
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050F")]
		[Address(RVA = "0x1042E40", Offset = "0x1042240", VA = "0x11042E40")]
		public VertexGradient(Color color0, Color color1, Color color2, Color color3)
		{
		}

		// Token: 0x04000534 RID: 1332
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049F")]
		public Color topLeft;

		// Token: 0x04000535 RID: 1333
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004A0")]
		public Color topRight;

		// Token: 0x04000536 RID: 1334
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004A1")]
		public Color bottomLeft;

		// Token: 0x04000537 RID: 1335
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40004A2")]
		public Color bottomRight;
	}
}
