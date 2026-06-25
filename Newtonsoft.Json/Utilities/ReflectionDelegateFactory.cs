using System;
using System.Reflection;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x200006A")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal abstract class ReflectionDelegateFactory
	{
		// Token: 0x06000207 RID: 519 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xEFD440", Offset = "0xEFC840", VA = "0x10EFD440")]
		public Func<T, object> CreateGet<T>(MemberInfo memberInfo)
		{
			return null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xB82C30", Offset = "0xB82030", VA = "0x10B82C30")]
		public Action<T, object> CreateSet<T>(MemberInfo memberInfo)
		{
			return null;
		}

		// Token: 0x06000209 RID: 521
		[Token(Token = "0x6000209")]
		[Address(Slot = "4")]
		public abstract MethodCall<T, object> CreateMethodCall<T>(MethodBase method);

		// Token: 0x0600020A RID: 522
		[Token(Token = "0x600020A")]
		[Address(Slot = "5")]
		public abstract ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method);

		// Token: 0x0600020B RID: 523
		[Token(Token = "0x600020B")]
		[Address(Slot = "6")]
		public abstract Func<T> CreateDefaultConstructor<T>(Type type);

		// Token: 0x0600020C RID: 524
		[Token(Token = "0x600020C")]
		[Address(Slot = "7")]
		public abstract Func<T, object> CreateGet<T>(PropertyInfo propertyInfo);

		// Token: 0x0600020D RID: 525
		[Token(Token = "0x600020D")]
		[Address(Slot = "8")]
		public abstract Func<T, object> CreateGet<T>(FieldInfo fieldInfo);

		// Token: 0x0600020E RID: 526
		[Token(Token = "0x600020E")]
		[Address(Slot = "9")]
		public abstract Action<T, object> CreateSet<T>(FieldInfo fieldInfo);

		// Token: 0x0600020F RID: 527
		[Token(Token = "0x600020F")]
		[Address(Slot = "10")]
		public abstract Action<T, object> CreateSet<T>(PropertyInfo propertyInfo);

		// Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected ReflectionDelegateFactory()
		{
		}
	}
}
