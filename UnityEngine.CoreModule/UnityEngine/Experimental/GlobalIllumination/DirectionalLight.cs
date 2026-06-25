using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200020F RID: 527
	[Token(Token = "0x200020F")]
	public struct DirectionalLight
	{
		// Token: 0x04000623 RID: 1571
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000623")]
		public int instanceID;

		// Token: 0x04000624 RID: 1572
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000624")]
		public bool shadow;

		// Token: 0x04000625 RID: 1573
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000625")]
		public LightMode mode;

		// Token: 0x04000626 RID: 1574
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000626")]
		public Vector3 direction;

		// Token: 0x04000627 RID: 1575
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000627")]
		public LinearColor color;

		// Token: 0x04000628 RID: 1576
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000628")]
		public LinearColor indirectColor;

		// Token: 0x04000629 RID: 1577
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000629")]
		public float penumbraWidthRadian;
	}
}
