using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000214 RID: 532
	[Token(Token = "0x2000214")]
	[UsedByNativeCode]
	public struct LightDataGI
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000918")]
		[Address(RVA = "0xA94900", Offset = "0xA93D00", VA = "0x10A94900")]
		public void Init(ref DirectionalLight light)
		{
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000919")]
		[Address(RVA = "0xA947B0", Offset = "0xA93BB0", VA = "0x10A947B0")]
		public void Init(ref PointLight light)
		{
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091A")]
		[Address(RVA = "0xA94A10", Offset = "0xA93E10", VA = "0x10A94A10")]
		public void Init(ref SpotLight light)
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091B")]
		[Address(RVA = "0xA94880", Offset = "0xA93C80", VA = "0x10A94880")]
		public void Init(ref RectangleLight light)
		{
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091C")]
		[Address(RVA = "0xA94730", Offset = "0xA93B30", VA = "0x10A94730")]
		public void Init(ref DiscLight light)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091D")]
		[Address(RVA = "0xA94710", Offset = "0xA93B10", VA = "0x10A94710")]
		public void InitNoBake(int lightInstanceID)
		{
		}

		// Token: 0x04000655 RID: 1621
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000655")]
		public int instanceID;

		// Token: 0x04000656 RID: 1622
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000656")]
		public LinearColor color;

		// Token: 0x04000657 RID: 1623
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000657")]
		public LinearColor indirectColor;

		// Token: 0x04000658 RID: 1624
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000658")]
		public Quaternion orientation;

		// Token: 0x04000659 RID: 1625
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000659")]
		public Vector3 position;

		// Token: 0x0400065A RID: 1626
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400065A")]
		public float range;

		// Token: 0x0400065B RID: 1627
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400065B")]
		public float coneAngle;

		// Token: 0x0400065C RID: 1628
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400065C")]
		public float innerConeAngle;

		// Token: 0x0400065D RID: 1629
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400065D")]
		public float shape0;

		// Token: 0x0400065E RID: 1630
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400065E")]
		public float shape1;

		// Token: 0x0400065F RID: 1631
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400065F")]
		public LightType type;

		// Token: 0x04000660 RID: 1632
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x4000660")]
		public LightMode mode;

		// Token: 0x04000661 RID: 1633
		[FieldOffset(Offset = "0x56")]
		[Token(Token = "0x4000661")]
		public byte shadow;

		// Token: 0x04000662 RID: 1634
		[FieldOffset(Offset = "0x57")]
		[Token(Token = "0x4000662")]
		public FalloffType falloff;
	}
}
