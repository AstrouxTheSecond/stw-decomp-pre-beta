using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10AC0", Offset = "0xFEC0")]
	public class CapsuleCollider : Collider
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000021EC File Offset: 0x000003EC
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000014")]
		public Vector3 center
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1062B00", Offset = "0x1061F00", VA = "0x11062B00")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x1062BD0", Offset = "0x1061FD0", VA = "0x11062BD0")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002204 File Offset: 0x00000404
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000015")]
		public float radius
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x1062B70", Offset = "0x1061F70", VA = "0x11062B70")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x1062C40", Offset = "0x1062040", VA = "0x11062C40")]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000221C File Offset: 0x0000041C
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000016")]
		public float height
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x1062B40", Offset = "0x1061F40", VA = "0x11062B40")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x1062C00", Offset = "0x1062000", VA = "0x11062C00")]
			set
			{
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1062AD0", Offset = "0x1061ED0", VA = "0x11062AD0")]
		private void get_center_Injected(out Vector3 ret)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1062BA0", Offset = "0x1061FA0", VA = "0x11062BA0")]
		private void set_center_Injected(ref Vector3 value)
		{
		}
	}
}
