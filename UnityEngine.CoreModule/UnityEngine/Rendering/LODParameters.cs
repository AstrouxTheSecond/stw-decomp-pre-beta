using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F0 RID: 496
	[Token(Token = "0x20001F0")]
	public struct LODParameters : IEquatable<LODParameters>
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x6000896")]
		[Address(RVA = "0xA218B0", Offset = "0xA20CB0", VA = "0x10A218B0", Slot = "4")]
		public bool Equals(LODParameters other)
		{
			return default(bool);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x6000897")]
		[Address(RVA = "0xA21820", Offset = "0xA20C20", VA = "0x10A21820", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x6000898")]
		[Address(RVA = "0xA21940", Offset = "0xA20D40", VA = "0x10A21940", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040005A4 RID: 1444
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A4")]
		private int m_IsOrthographic;

		// Token: 0x040005A5 RID: 1445
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005A5")]
		private Vector3 m_CameraPosition;

		// Token: 0x040005A6 RID: 1446
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005A6")]
		private float m_FieldOfView;

		// Token: 0x040005A7 RID: 1447
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005A7")]
		private float m_OrthoSize;

		// Token: 0x040005A8 RID: 1448
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005A8")]
		private int m_CameraPixelHeight;
	}
}
