using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001DF RID: 479
	[Token(Token = "0x20001DF")]
	public struct RenderTargetIdentifier : IEquatable<RenderTargetIdentifier>
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000839")]
		[Address(RVA = "0xA2F540", Offset = "0xA2E940", VA = "0x10A2F540")]
		public RenderTargetIdentifier(BuiltinRenderTextureType type)
		{
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083A")]
		[Address(RVA = "0xA2F1E0", Offset = "0xA2E5E0", VA = "0x10A2F1E0")]
		public RenderTargetIdentifier(int nameID)
		{
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083B")]
		[Address(RVA = "0xA2F500", Offset = "0xA2E900", VA = "0x10A2F500")]
		public RenderTargetIdentifier(RenderTargetIdentifier renderTargetIdentifier, int mipLevel, CubemapFace cubeFace = CubemapFace.Unknown, int depthSlice = 0)
		{
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083C")]
		[Address(RVA = "0xA2F240", Offset = "0xA2E640", VA = "0x10A2F240")]
		public RenderTargetIdentifier(Texture tex)
		{
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x600083D")]
		[Address(RVA = "0xA2F5A0", Offset = "0xA2E9A0", VA = "0x10A2F5A0")]
		public static implicit operator RenderTargetIdentifier(BuiltinRenderTextureType type)
		{
			return default(RenderTargetIdentifier);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x600083E")]
		[Address(RVA = "0xA2F670", Offset = "0xA2EA70", VA = "0x10A2F670")]
		public static implicit operator RenderTargetIdentifier(int nameID)
		{
			return default(RenderTargetIdentifier);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x600083F")]
		[Address(RVA = "0xA2F610", Offset = "0xA2EA10", VA = "0x10A2F610")]
		public static implicit operator RenderTargetIdentifier(Texture tex)
		{
			return default(RenderTargetIdentifier);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000840")]
		[Address(RVA = "0xA2F070", Offset = "0xA2E470", VA = "0x10A2F070", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x6000841")]
		[Address(RVA = "0xA2F030", Offset = "0xA2E430", VA = "0x10A2F030", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x6000842")]
		[Address(RVA = "0xA2EF40", Offset = "0xA2E340", VA = "0x10A2EF40", Slot = "4")]
		public bool Equals(RenderTargetIdentifier rhs)
		{
			return default(bool);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x6000843")]
		[Address(RVA = "0xA2EFA0", Offset = "0xA2E3A0", VA = "0x10A2EFA0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x04000545 RID: 1349
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000545")]
		private BuiltinRenderTextureType m_Type;

		// Token: 0x04000546 RID: 1350
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000546")]
		private int m_NameID;

		// Token: 0x04000547 RID: 1351
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000547")]
		private int m_InstanceID;

		// Token: 0x04000548 RID: 1352
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000548")]
		private IntPtr m_BufferPointer;

		// Token: 0x04000549 RID: 1353
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000549")]
		private int m_MipLevel;

		// Token: 0x0400054A RID: 1354
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400054A")]
		private CubemapFace m_CubeFace;

		// Token: 0x0400054B RID: 1355
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400054B")]
		private int m_DepthSlice;
	}
}
