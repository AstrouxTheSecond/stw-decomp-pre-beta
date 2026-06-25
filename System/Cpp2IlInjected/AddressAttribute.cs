using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000271 RID: 625
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000EE5 RID: 3813 RVA: 0x0000761E File Offset: 0x0000581E
		public AddressAttribute()
		{
		}

		// Token: 0x04000A36 RID: 2614
		public string RVA;

		// Token: 0x04000A37 RID: 2615
		public string Offset;

		// Token: 0x04000A38 RID: 2616
		public string VA;

		// Token: 0x04000A39 RID: 2617
		public string Slot;
	}
}
