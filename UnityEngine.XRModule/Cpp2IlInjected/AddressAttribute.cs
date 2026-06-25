using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200001C RID: 28
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000038 RID: 56 RVA: 0x0000236E File Offset: 0x0000056E
		public AddressAttribute()
		{
		}

		// Token: 0x04000064 RID: 100
		public string RVA;

		// Token: 0x04000065 RID: 101
		public string Offset;

		// Token: 0x04000066 RID: 102
		public string VA;

		// Token: 0x04000067 RID: 103
		public string Slot;
	}
}
