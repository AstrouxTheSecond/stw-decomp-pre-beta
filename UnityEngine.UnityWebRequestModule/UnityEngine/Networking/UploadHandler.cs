using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Networking
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3CBF0", Offset = "0x3BFF0")]
	[StructLayout(0)]
	public class UploadHandler
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x1050D90", Offset = "0x1050190", VA = "0x11050D90")]
		[NativeMethod]
		private void Release()
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x1050D20", Offset = "0x1050120", VA = "0x11050D20", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0400003A RID: 58
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003A")]
		[NonSerialized]
		internal IntPtr m_Ptr;
	}
}
