using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000081 RID: 129
	[Token(Token = "0x2000081")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x6870", Offset = "0x5C70")]
	public class Cursor
	{
		// Token: 0x170000D1 RID: 209
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public static bool visible
		{
			[Token(Token = "0x600034A")]
			[Address(RVA = "0xA90D10", Offset = "0xA90110", VA = "0x10A90D10")]
			set
			{
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00003900 File Offset: 0x00001B00
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D2")]
		public static CursorLockMode lockState
		{
			[Token(Token = "0x600034B")]
			[Address(RVA = "0xA90CC0", Offset = "0xA900C0", VA = "0x10A90CC0")]
			get
			{
				return CursorLockMode.None;
			}
			[Token(Token = "0x600034C")]
			[Address(RVA = "0xA90CE0", Offset = "0xA900E0", VA = "0x10A90CE0")]
			set
			{
			}
		}
	}
}
