using System;
using System.Collections;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000069")]
	internal class RegistryKeyComparer : IEqualityComparer
	{
		// Token: 0x0600027B RID: 635 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x8A48A0", Offset = "0x8A3CA0", VA = "0x108A48A0", Slot = "4")]
		public bool Equals(object x, object y)
		{
			return default(bool);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x8A4960", Offset = "0x8A3D60", VA = "0x108A4960", Slot = "5")]
		public int GetHashCode(object obj)
		{
			return 0;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public RegistryKeyComparer()
		{
		}
	}
}
