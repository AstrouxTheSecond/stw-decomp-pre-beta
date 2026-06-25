using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000BB RID: 187
	[Token(Token = "0x20000BB")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x14640", Offset = "0x13A40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x14640", Offset = "0x13A40")]
	public struct LayerMask
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x000051A8 File Offset: 0x000033A8
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public static implicit operator int(LayerMask mask)
		{
			return 0;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000051C0 File Offset: 0x000033C0
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public static implicit operator LayerMask(int intVal)
		{
			return default(LayerMask);
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000051D8 File Offset: 0x000033D8
		[Token(Token = "0x17000127")]
		public int value
		{
			[Token(Token = "0x6000545")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000051F0 File Offset: 0x000033F0
		[Token(Token = "0x6000546")]
		[Address(RVA = "0xA946E0", Offset = "0xA93AE0", VA = "0x10A946E0")]
		[NativeMethod]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x15940", Offset = "0x14D40")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x15940", Offset = "0x14D40")]
		public static int NameToLayer(string layerName)
		{
			return 0;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00005208 File Offset: 0x00003408
		[Token(Token = "0x6000547")]
		[Address(RVA = "0xA94620", Offset = "0xA93A20", VA = "0x10A94620")]
		public static int GetMask(params string[] layerNames)
		{
			return 0;
		}

		// Token: 0x04000371 RID: 881
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000371")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x15910", Offset = "0x14D10")]
		private int m_Mask;
	}
}
