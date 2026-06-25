using System;
using Cpp2IlInjected;

namespace UnityEngine.XR
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	internal enum InputFeatureType : uint
	{
		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		Custom,
		// Token: 0x04000028 RID: 40
		[Token(Token = "0x4000028")]
		Binary,
		// Token: 0x04000029 RID: 41
		[Token(Token = "0x4000029")]
		DiscreteStates,
		// Token: 0x0400002A RID: 42
		[Token(Token = "0x400002A")]
		Axis1D,
		// Token: 0x0400002B RID: 43
		[Token(Token = "0x400002B")]
		Axis2D,
		// Token: 0x0400002C RID: 44
		[Token(Token = "0x400002C")]
		Axis3D,
		// Token: 0x0400002D RID: 45
		[Token(Token = "0x400002D")]
		Rotation,
		// Token: 0x0400002E RID: 46
		[Token(Token = "0x400002E")]
		Hand,
		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002F")]
		Bone,
		// Token: 0x04000030 RID: 48
		[Token(Token = "0x4000030")]
		Eyes,
		// Token: 0x04000031 RID: 49
		[Token(Token = "0x4000031")]
		kUnityXRInputFeatureTypeInvalid = 4294967295U
	}
}
