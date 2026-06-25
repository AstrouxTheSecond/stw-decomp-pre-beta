using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4F090", Offset = "0x4E490")]
	public struct MeshId : IEquatable<MeshId>
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x10608A0", Offset = "0x105FCA0", VA = "0x110608A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1060870", Offset = "0x105FC70", VA = "0x11060870", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1060790", Offset = "0x105FB90", VA = "0x11060790", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1060840", Offset = "0x105FC40", VA = "0x11060840", Slot = "4")]
		public bool Equals(MeshId other)
		{
			return default(bool);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1060900", Offset = "0x105FD00", VA = "0x11060900")]
		static MeshId()
		{
		}

		// Token: 0x04000050 RID: 80
		[Token(Token = "0x4000050")]
		private static MeshId s_InvalidId;

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		private ulong m_SubId1;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000052")]
		private ulong m_SubId2;
	}
}
