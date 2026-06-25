using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000241 RID: 577
	[Token(Token = "0x2000241")]
	[ComDefaultInterface(typeof(_Assembly))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xCE40", Offset = "0xC240")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCE40", Offset = "0xC240")]
	[Serializable]
	internal class MonoAssembly : RuntimeAssembly
	{
		// Token: 0x06001403 RID: 5123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001403")]
		[Address(RVA = "0xB03900", Offset = "0xB02D00", VA = "0x10B03900", Slot = "26")]
		public override Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001404")]
		[Address(RVA = "0xB036E0", Offset = "0xB02AE0", VA = "0x10B036E0", Slot = "27")]
		public override Module GetModule(string name)
		{
			return null;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001405")]
		[Address(RVA = "0xB03800", Offset = "0xB02C00", VA = "0x10B03800", Slot = "28")]
		public override Module[] GetModules(bool getResourceModules)
		{
			return null;
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001406")]
		[Address(RVA = "0xB039A0", Offset = "0xB02DA0", VA = "0x10B039A0")]
		public MonoAssembly()
		{
		}
	}
}
