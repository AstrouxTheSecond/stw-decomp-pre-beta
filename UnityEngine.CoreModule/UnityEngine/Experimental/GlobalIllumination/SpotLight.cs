using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000211 RID: 529
	[Token(Token = "0x2000211")]
	public struct SpotLight
	{
		// Token: 0x04000633 RID: 1587
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000633")]
		public int instanceID;

		// Token: 0x04000634 RID: 1588
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000634")]
		public bool shadow;

		// Token: 0x04000635 RID: 1589
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000635")]
		public LightMode mode;

		// Token: 0x04000636 RID: 1590
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000636")]
		public Vector3 position;

		// Token: 0x04000637 RID: 1591
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000637")]
		public Quaternion orientation;

		// Token: 0x04000638 RID: 1592
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000638")]
		public LinearColor color;

		// Token: 0x04000639 RID: 1593
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000639")]
		public LinearColor indirectColor;

		// Token: 0x0400063A RID: 1594
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400063A")]
		public float range;

		// Token: 0x0400063B RID: 1595
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400063B")]
		public float sphereRadius;

		// Token: 0x0400063C RID: 1596
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400063C")]
		public float coneAngle;

		// Token: 0x0400063D RID: 1597
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400063D")]
		public float innerConeAngle;

		// Token: 0x0400063E RID: 1598
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400063E")]
		public FalloffType falloff;

		// Token: 0x0400063F RID: 1599
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x400063F")]
		public AngularFalloffType angularFalloff;
	}
}
