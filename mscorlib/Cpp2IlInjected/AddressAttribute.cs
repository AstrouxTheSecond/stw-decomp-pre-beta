using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000685 RID: 1669
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06002DD7 RID: 11735 RVA: 0x00002050 File Offset: 0x00000250
		public AddressAttribute()
		{
		}

		// Token: 0x04001A7E RID: 6782
		public string RVA;

		// Token: 0x04001A7F RID: 6783
		public string Offset;

		// Token: 0x04001A80 RID: 6784
		public string VA;

		// Token: 0x04001A81 RID: 6785
		public string Slot;
	}
}
