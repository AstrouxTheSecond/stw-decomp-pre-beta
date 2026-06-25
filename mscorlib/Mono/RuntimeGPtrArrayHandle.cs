using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct RuntimeGPtrArrayHandle
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x692E20", Offset = "0x692220", VA = "0x10692E20")]
		internal RuntimeGPtrArrayHandle(IntPtr ptr)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x17000007")]
		internal int Length
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x8A6220", Offset = "0x8A5620", VA = "0x108A6220")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x17000008")]
		internal IntPtr Item
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x8A6210", Offset = "0x8A5610", VA = "0x108A6210")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x8A61A0", Offset = "0x8A55A0", VA = "0x108A61A0")]
		internal IntPtr Lookup(int i)
		{
			return 0;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x8A6190", Offset = "0x8A5590", VA = "0x108A6190")]
		private unsafe static void GPtrArrayFree(RuntimeStructs.GPtrArray* value)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x8A6170", Offset = "0x8A5570", VA = "0x108A6170")]
		internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h)
		{
		}

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000007")]
		private unsafe RuntimeStructs.GPtrArray* value;
	}
}
