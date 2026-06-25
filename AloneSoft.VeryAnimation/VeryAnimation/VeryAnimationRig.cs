using System;
using Cpp2IlInjected;
using UnityEngine;

namespace VeryAnimation
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[DisallowMultipleComponent]
	[Attribute(Name = "DefaultExecutionOrder", RVA = "0x3F8E0", Offset = "0x3ECE0")]
	public class VeryAnimationRig : MonoBehaviour
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void SetBaseTransform()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public VeryAnimationRig()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000001")]
		public VeryAnimationRig.BasePoseTransformOffset basePoseLeftHand;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000002")]
		public VeryAnimationRig.BasePoseTransformOffset basePoseRightHand;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000003")]
		public VeryAnimationRig.BasePoseTransformOffset basePoseLeftFoot;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000004")]
		public VeryAnimationRig.BasePoseTransformOffset basePoseRightFoot;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000006")]
		[Serializable]
		public struct BasePoseTransformOffset
		{
			// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x1072D10", Offset = "0x1072110", VA = "0x11072D10")]
			public BasePoseTransformOffset(Transform constraint, Quaternion offsetRotation)
			{
			}

			// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1072CE0", Offset = "0x10720E0", VA = "0x11072CE0")]
			public BasePoseTransformOffset(Transform constraint, Vector3 offsetPosition, Quaternion offsetRotation)
			{
			}

			// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x1072C30", Offset = "0x1072030", VA = "0x11072C30")]
			public void Reset()
			{
			}

			// Token: 0x04000005 RID: 5
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000005")]
			public Transform constraint;

			// Token: 0x04000006 RID: 6
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000006")]
			public VeryAnimationRig.BasePoseTransformOffset.Enable enable;

			// Token: 0x04000007 RID: 7
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000007")]
			public Vector3 offsetPosition;

			// Token: 0x04000008 RID: 8
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000008")]
			public Quaternion offsetRotation;

			// Token: 0x02000005 RID: 5
			[Token(Token = "0x2000007")]
			[Flags]
			public enum Enable
			{
				// Token: 0x0400000A RID: 10
				[Token(Token = "0x400000A")]
				None = 0,
				// Token: 0x0400000B RID: 11
				[Token(Token = "0x400000B")]
				Position = 1,
				// Token: 0x0400000C RID: 12
				[Token(Token = "0x400000C")]
				Rotation = 2
			}
		}
	}
}
