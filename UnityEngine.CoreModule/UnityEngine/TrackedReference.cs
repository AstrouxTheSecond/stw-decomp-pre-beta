using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	[UsedByNativeCode]
	[StructLayout(0)]
	public class TrackedReference
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000582")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected TrackedReference()
		{
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00005310 File Offset: 0x00003510
		[Token(Token = "0x6000583")]
		[Address(RVA = "0xCA82D0", Offset = "0xCA76D0", VA = "0x10CA82D0")]
		public static bool operator ==(TrackedReference x, TrackedReference y)
		{
			return default(bool);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00005328 File Offset: 0x00003528
		[Token(Token = "0x6000584")]
		[Address(RVA = "0xCA81E0", Offset = "0xCA75E0", VA = "0x10CA81E0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00005340 File Offset: 0x00003540
		[Token(Token = "0x6000585")]
		[Address(RVA = "0xCA82B0", Offset = "0xCA76B0", VA = "0x10CA82B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400037D RID: 893
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400037D")]
		internal IntPtr m_Ptr;
	}
}
