using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F4 RID: 500
	[Token(Token = "0x20001F4")]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E800", Offset = "0x2DC00")]
	public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext>
	{
		// Token: 0x060008BD RID: 2237 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x60008BD")]
		[Address(RVA = "0xA318C0", Offset = "0xA30CC0", VA = "0x10A318C0")]
		private int GetNumberOfCameras_Internal()
		{
			return 0;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0xA31890", Offset = "0xA30C90", VA = "0x10A31890")]
		private Camera GetCamera_Internal(int index)
		{
			return null;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal ScriptableRenderContext(IntPtr ptr)
		{
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0xA318C0", Offset = "0xA30CC0", VA = "0x10A318C0")]
		internal int GetNumberOfCameras()
		{
			return 0;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0xA31890", Offset = "0xA30C90", VA = "0x10A31890")]
		internal Camera GetCamera(int index)
		{
			return null;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000065D0 File Offset: 0x000047D0
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0xA317D0", Offset = "0xA30BD0", VA = "0x10A317D0", Slot = "4")]
		public bool Equals(ScriptableRenderContext other)
		{
			return default(bool);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0xA31820", Offset = "0xA30C20", VA = "0x10A31820", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0xA318C0", Offset = "0xA30CC0", VA = "0x10A318C0")]
		private static int GetNumberOfCameras_Internal_Injected(ref ScriptableRenderContext _unity_self)
		{
			return 0;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60008C6")]
		[Address(RVA = "0xA31890", Offset = "0xA30C90", VA = "0x10A31890")]
		private static Camera GetCamera_Internal_Injected(ref ScriptableRenderContext _unity_self, int index)
		{
			return null;
		}

		// Token: 0x040005AE RID: 1454
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AE")]
		private IntPtr m_Ptr;
	}
}
