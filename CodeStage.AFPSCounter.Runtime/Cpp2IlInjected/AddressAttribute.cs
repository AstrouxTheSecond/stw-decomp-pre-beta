using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000014 RID: 20
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000121 RID: 289 RVA: 0x00002862 File Offset: 0x00000A62
		public AddressAttribute()
		{
		}

		// Token: 0x040000D2 RID: 210
		public string RVA;

		// Token: 0x040000D3 RID: 211
		public string Offset;

		// Token: 0x040000D4 RID: 212
		public string VA;

		// Token: 0x040000D5 RID: 213
		public string Slot;
	}
}
