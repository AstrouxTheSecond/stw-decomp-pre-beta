using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000035")]
	internal static class SetPropertyUtility
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x00003A68 File Offset: 0x00001C68
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x2B27A0", Offset = "0x2B1BA0", VA = "0x102B27A0")]
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			return default(bool);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00003A80 File Offset: 0x00001C80
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0x48A7D0", Offset = "0x489BD0", VA = "0x1048A7D0")]
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			return default(bool);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00003A98 File Offset: 0x00001C98
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x48A730", Offset = "0x489B30", VA = "0x1048A730")]
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			return default(bool);
		}
	}
}
