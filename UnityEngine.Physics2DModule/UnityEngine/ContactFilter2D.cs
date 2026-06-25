using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x42440", Offset = "0x41840")]
	[Serializable]
	public struct ContactFilter2D
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x106BAA0", Offset = "0x106AEA0", VA = "0x1106BAA0")]
		private void CheckConsistency()
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x106BC20", Offset = "0x106B020", VA = "0x1106BC20")]
		public void SetLayerMask(LayerMask layerMask)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x106BBD0", Offset = "0x106AFD0", VA = "0x1106BBD0")]
		public void SetDepth(float minDepth, float maxDepth)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x106BAD0", Offset = "0x106AED0", VA = "0x1106BAD0")]
		internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
		{
			return default(ContactFilter2D);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x106BAA0", Offset = "0x106AEA0", VA = "0x1106BAA0")]
		private static void CheckConsistency_Injected(ref ContactFilter2D _unity_self)
		{
		}

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000007")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x425B0", Offset = "0x419B0")]
		public bool useTriggers;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000008")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42620", Offset = "0x41A20")]
		public bool useLayerMask;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000009")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x426C0", Offset = "0x41AC0")]
		public bool useDepth;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x400000A")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42760", Offset = "0x41B60")]
		public bool useOutsideDepth;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400000B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x427C0", Offset = "0x41BC0")]
		public bool useNormalAngle;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x400000C")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42830", Offset = "0x41C30")]
		public bool useOutsideNormalAngle;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000D")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x428D0", Offset = "0x41CD0")]
		public LayerMask layerMask;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000E")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42C10", Offset = "0x42010")]
		public float minDepth;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000F")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42CC0", Offset = "0x420C0")]
		public float maxDepth;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000010")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42DF0", Offset = "0x421F0")]
		public float minNormalAngle;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000011")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x42EC0", Offset = "0x422C0")]
		public float maxNormalAngle;
	}
}
