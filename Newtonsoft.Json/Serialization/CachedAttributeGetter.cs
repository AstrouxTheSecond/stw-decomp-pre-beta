using System;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007A RID: 122
	[Token(Token = "0x200007A")]
	internal static class CachedAttributeGetter<T> where T : Attribute
	{
		// Token: 0x0600027E RID: 638 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x86E370", Offset = "0x86D770", VA = "0x1086E370")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static T GetAttribute(object type)
		{
			return null;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x86E4A0", Offset = "0x86D8A0", VA = "0x1086E4A0")]
		static CachedAttributeGetter()
		{
		}

		// Token: 0x040001B3 RID: 435
		[Token(Token = "0x40001B3")]
		[Attribute(Name = "NullableAttribute", RVA = "0x2BDB0", Offset = "0x2B1B0")]
		private static readonly ThreadSafeStore<object, T> TypeAttributeCache;
	}
}
