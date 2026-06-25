using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x20000BA")]
	internal class ArraySubsetEnumerator : IEnumerator
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x79BA90", Offset = "0x79AE90", VA = "0x1079BA90")]
		public ArraySubsetEnumerator(Array array, int count)
		{
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x79BA70", Offset = "0x79AE70", VA = "0x1079BA70", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x5FF3D0", Offset = "0x5FE7D0", VA = "0x105FF3D0", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008D")]
		public object Current
		{
			[Token(Token = "0x6000447")]
			[Address(RVA = "0x79BAC0", Offset = "0x79AEC0", VA = "0x1079BAC0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400032C RID: 812
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400032C")]
		private Array array;

		// Token: 0x0400032D RID: 813
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400032D")]
		private int total;

		// Token: 0x0400032E RID: 814
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032E")]
		private int current;
	}
}
