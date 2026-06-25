using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200006D RID: 109
	[Token(Token = "0x200006D")]
	internal struct Range
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x4D6460", Offset = "0x4D5860", VA = "0x104D6460")]
		public Range(int min, int max)
		{
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00003C2C File Offset: 0x00001E2C
		[Token(Token = "0x170000E8")]
		public int Count
		{
			[Token(Token = "0x6000616")]
			[Address(RVA = "0x4D64C0", Offset = "0x4D58C0", VA = "0x104D64C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00003C44 File Offset: 0x00001E44
		[Token(Token = "0x170000E9")]
		public bool IsNull
		{
			[Token(Token = "0x6000617")]
			[Address(RVA = "0x4D64E0", Offset = "0x4D58E0", VA = "0x104D64E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00003C5C File Offset: 0x00001E5C
		[Token(Token = "0x170000EA")]
		public int Min
		{
			[Token(Token = "0x6000618")]
			[Address(RVA = "0x4D64F0", Offset = "0x4D58F0", VA = "0x104D64F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x4D6410", Offset = "0x4D5810", VA = "0x104D6410")]
		internal void CheckNull()
		{
		}

		// Token: 0x04000237 RID: 567
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000237")]
		private int _min;

		// Token: 0x04000238 RID: 568
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000238")]
		private int _max;

		// Token: 0x04000239 RID: 569
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000239")]
		private bool _isNotNull;
	}
}
