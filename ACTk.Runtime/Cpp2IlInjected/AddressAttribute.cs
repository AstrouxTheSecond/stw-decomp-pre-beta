using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000053 RID: 83
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600045E RID: 1118 RVA: 0x000053FA File Offset: 0x000035FA
		public AddressAttribute()
		{
		}

		// Token: 0x040001A7 RID: 423
		public string RVA;

		// Token: 0x040001A8 RID: 424
		public string Offset;

		// Token: 0x040001A9 RID: 425
		public string VA;

		// Token: 0x040001AA RID: 426
		public string Slot;
	}
}
