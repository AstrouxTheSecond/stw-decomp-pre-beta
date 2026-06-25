using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class CFArray : CFObject
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x5D2650", Offset = "0x5D1A50", VA = "0x105D2650")]
		public CFArray(IntPtr handle, bool own)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x5D2520", Offset = "0x5D1920", VA = "0x105D2520")]
		static CFArray()
		{
		}

		// Token: 0x060000D6 RID: 214
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x5D2460", Offset = "0x5D1860", VA = "0x105D2460")]
		private static extern IntPtr CFArrayGetCount(IntPtr handle);

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x1700000D")]
		public int Count
		{
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0x5D2660", Offset = "0x5D1A60", VA = "0x105D2660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060000D8 RID: 216
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x5D24C0", Offset = "0x5D18C0", VA = "0x105D24C0")]
		private static extern IntPtr CFArrayGetValueAtIndex(IntPtr handle, IntPtr index);

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x1700000E")]
		public IntPtr Item
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x5D2710", Offset = "0x5D1B10", VA = "0x105D2710")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0400006A RID: 106
		[Token(Token = "0x400006A")]
		private static readonly IntPtr kCFTypeArrayCallbacks;
	}
}
