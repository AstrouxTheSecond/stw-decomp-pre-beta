using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200002C")]
	internal static class SetPropertyUtility
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x2B27A0", Offset = "0x2B1BA0", VA = "0x102B27A0")]
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			return default(bool);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x48A770", Offset = "0x489B70", VA = "0x1048A770")]
		public static bool SetEquatableStruct<T>(ref T currentValue, T newValue) where T : IEquatable<T>
		{
			return default(bool);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x48A830", Offset = "0x489C30", VA = "0x1048A830")]
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			return default(bool);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x48A730", Offset = "0x489B30", VA = "0x1048A730")]
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			return default(bool);
		}
	}
}
