using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10B50", Offset = "0xFF50")]
	public class BoxCollider : Collider
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000017")]
		public Vector3 center
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1062960", Offset = "0x1061D60", VA = "0x11062960")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1062A40", Offset = "0x1061E40", VA = "0x11062A40")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000224C File Offset: 0x0000044C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000018")]
		public Vector3 size
		{
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x10629D0", Offset = "0x1061DD0", VA = "0x110629D0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x1062AA0", Offset = "0x1061EA0", VA = "0x11062AA0")]
			set
			{
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1062930", Offset = "0x1061D30", VA = "0x11062930")]
		private void get_center_Injected(out Vector3 ret)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x1062A10", Offset = "0x1061E10", VA = "0x11062A10")]
		private void set_center_Injected(ref Vector3 value)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x10629A0", Offset = "0x1061DA0", VA = "0x110629A0")]
		private void get_size_Injected(out Vector3 ret)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1062A70", Offset = "0x1061E70", VA = "0x11062A70")]
		private void set_size_Injected(ref Vector3 value)
		{
		}
	}
}
