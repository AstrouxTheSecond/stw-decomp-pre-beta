using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000055 RID: 85
	[Token(Token = "0x2000055")]
	[UsedByNativeCode]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DB30", Offset = "0x4CF30")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DB30", Offset = "0x4CF30")]
	public class Renderer : Component
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x17000075")]
		public Bounds bounds
		{
			[Token(Token = "0x60001BD")]
			[Address(RVA = "0xA31180", Offset = "0xA30580", VA = "0x10A31180")]
			[FreeFunction]
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0xA310C0", Offset = "0xA304C0", VA = "0x10A310C0")]
		[FreeFunction]
		private Material GetMaterial()
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0xA310F0", Offset = "0xA304F0", VA = "0x10A310F0")]
		[FreeFunction]
		private Material GetSharedMaterial()
		{
			return null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0xA31120", Offset = "0xA30520", VA = "0x10A31120")]
		[FreeFunction]
		private void SetMaterial(Material m)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00002F58 File Offset: 0x00001158
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000076")]
		public bool enabled
		{
			[Token(Token = "0x60001C1")]
			[Address(RVA = "0xA311C0", Offset = "0xA305C0", VA = "0x10A311C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0xA31250", Offset = "0xA30650", VA = "0x10A31250")]
			set
			{
			}
		}

		// Token: 0x17000077 RID: 119
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000077")]
		public ShadowCastingMode shadowCastingMode
		{
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0xA312B0", Offset = "0xA306B0", VA = "0x10A312B0")]
			set
			{
			}
		}

		// Token: 0x17000078 RID: 120
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000078")]
		public bool receiveShadows
		{
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0xA31280", Offset = "0xA30680", VA = "0x10A31280")]
			set
			{
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000079")]
		public int sortingLayerID
		{
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0xA311F0", Offset = "0xA305F0", VA = "0x10A311F0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0xA312E0", Offset = "0xA306E0", VA = "0x10A312E0")]
			set
			{
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007A")]
		public int sortingOrder
		{
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0xA31220", Offset = "0xA30620", VA = "0x10A31220")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0xA31310", Offset = "0xA30710", VA = "0x10A31310")]
			set
			{
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700007B")]
		public Material material
		{
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0xA310C0", Offset = "0xA304C0", VA = "0x10A310C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007C")]
		public Material sharedMaterial
		{
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0xA310F0", Offset = "0xA304F0", VA = "0x10A310F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0xA31120", Offset = "0xA30520", VA = "0x10A31120")]
			set
			{
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0xA31150", Offset = "0xA30550", VA = "0x10A31150")]
		private void get_bounds_Injected(out Bounds ret)
		{
		}
	}
}
