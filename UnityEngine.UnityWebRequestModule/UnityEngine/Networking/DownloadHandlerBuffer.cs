using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace UnityEngine.Networking
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3CBC0", Offset = "0x3BFC0")]
	[StructLayout(0)]
	public sealed class DownloadHandlerBuffer : DownloadHandler
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x104EF70", Offset = "0x104E370", VA = "0x1104EF70")]
		private static IntPtr Create(DownloadHandlerBuffer obj)
		{
			return 0;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x104EFD0", Offset = "0x104E3D0", VA = "0x1104EFD0")]
		private void InternalCreateBuffer()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x104F000", Offset = "0x104E400", VA = "0x1104F000")]
		public DownloadHandlerBuffer()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x104EFA0", Offset = "0x104E3A0", VA = "0x1104EFA0", Slot = "5")]
		protected override byte[] GetData()
		{
			return null;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x104EFA0", Offset = "0x104E3A0", VA = "0x1104EFA0")]
		private byte[] InternalGetData()
		{
			return null;
		}
	}
}
