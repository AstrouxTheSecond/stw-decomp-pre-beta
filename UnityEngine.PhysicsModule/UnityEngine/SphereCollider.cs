using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10C20", Offset = "0x10020")]
	public class SphereCollider : Collider
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000019")]
		public Vector3 center
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x1065990", Offset = "0x1064D90", VA = "0x11065990")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1065A30", Offset = "0x1064E30", VA = "0x11065A30")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000227C File Offset: 0x0000047C
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700001A")]
		public float radius
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x10659D0", Offset = "0x1064DD0", VA = "0x110659D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x1065A60", Offset = "0x1064E60", VA = "0x11065A60")]
			set
			{
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1065960", Offset = "0x1064D60", VA = "0x11065960")]
		private void get_center_Injected(out Vector3 ret)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1065A00", Offset = "0x1064E00", VA = "0x11065A00")]
		private void set_center_Injected(ref Vector3 value)
		{
		}
	}
}
