using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000019 RID: 25
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000242E File Offset: 0x0000062E
		public AddressAttribute()
		{
		}

		// Token: 0x04000094 RID: 148
		public string RVA;

		// Token: 0x04000095 RID: 149
		public string Offset;

		// Token: 0x04000096 RID: 150
		public string VA;

		// Token: 0x04000097 RID: 151
		public string Slot;
	}
}
