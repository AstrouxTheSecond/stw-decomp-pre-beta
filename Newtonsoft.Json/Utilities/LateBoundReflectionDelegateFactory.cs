using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000069")]
		internal static ReflectionDelegateFactory Instance
		{
			[Token(Token = "0x60001E4")]
			[Address(RVA = "0xFFEC50", Offset = "0xFFE050", VA = "0x10FFEC50")]
			get
			{
				return null;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0xFFEAC0", Offset = "0xFFDEC0", VA = "0x10FFEAC0", Slot = "5")]
		public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method)
		{
			return null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0xB81950", Offset = "0xB80D50", VA = "0x10B81950", Slot = "4")]
		public override MethodCall<T, object> CreateMethodCall<T>(MethodBase method)
		{
			return null;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0xEFD120", Offset = "0xEFC520", VA = "0x10EFD120", Slot = "6")]
		public override Func<T> CreateDefaultConstructor<T>(Type type)
		{
			return null;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0xEFD390", Offset = "0xEFC790", VA = "0x10EFD390", Slot = "7")]
		public override Func<T, object> CreateGet<T>(PropertyInfo propertyInfo)
		{
			return null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0xEFD2E0", Offset = "0xEFC6E0", VA = "0x10EFD2E0", Slot = "8")]
		public override Func<T, object> CreateGet<T>(FieldInfo fieldInfo)
		{
			return null;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0xB81A50", Offset = "0xB80E50", VA = "0x10B81A50", Slot = "9")]
		public override Action<T, object> CreateSet<T>(FieldInfo fieldInfo)
		{
			return null;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0xB81B00", Offset = "0xB80F00", VA = "0x10B81B00", Slot = "10")]
		public override Action<T, object> CreateSet<T>(PropertyInfo propertyInfo)
		{
			return null;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public LateBoundReflectionDelegateFactory()
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0xFFEC00", Offset = "0xFFE000", VA = "0x10FFEC00")]
		static LateBoundReflectionDelegateFactory()
		{
		}

		// Token: 0x04000192 RID: 402
		[Token(Token = "0x4000192")]
		private static readonly LateBoundReflectionDelegateFactory _instance;

		// Token: 0x02000060 RID: 96
		[Token(Token = "0x2000060")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			// Token: 0x060001EE RID: 494 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001EE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass3_0()
			{
			}

			// Token: 0x060001EF RID: 495 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0x1004F50", Offset = "0x1004350", VA = "0x11004F50")]
			internal object <CreateParameterizedConstructor>b__0([Attribute(Name = "NullableAttribute", RVA = "0x25280", Offset = "0x24680")] object[] a)
			{
				return null;
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F0")]
			[Address(RVA = "0x1004F80", Offset = "0x1004380", VA = "0x11004F80")]
			internal object <CreateParameterizedConstructor>b__1([Attribute(Name = "NullableAttribute", RVA = "0x253F0", Offset = "0x247F0")] object[] a)
			{
				return null;
			}

			// Token: 0x04000193 RID: 403
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000193")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public ConstructorInfo c;

			// Token: 0x04000194 RID: 404
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000194")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MethodBase method;
		}

		// Token: 0x02000061 RID: 97
		[Token(Token = "0x2000061")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0<T>
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001F1")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F2")]
			[Address(RVA = "0xE74F20", Offset = "0xE74320", VA = "0x10E74F20")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal object <CreateMethodCall>b__0(T o, [Attribute(Name = "NullableAttribute", RVA = "0x25620", Offset = "0x24A20")] object[] a)
			{
				return null;
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F3")]
			[Address(RVA = "0xE74F50", Offset = "0xE74350", VA = "0x10E74F50")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal object <CreateMethodCall>b__1(T o, [Attribute(Name = "NullableAttribute", RVA = "0x25730", Offset = "0x24B30")] object[] a)
			{
				return null;
			}

			// Token: 0x04000195 RID: 405
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000195")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public ConstructorInfo c;

			// Token: 0x04000196 RID: 406
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000196")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MethodBase method;
		}

		// Token: 0x02000062 RID: 98
		[Token(Token = "0x2000062")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0<T>
		{
			// Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001F4")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass5_0()
			{
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F5")]
			[Address(RVA = "0xE75260", Offset = "0xE74660", VA = "0x10E75260")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal T <CreateDefaultConstructor>b__0()
			{
				return null;
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F6")]
			[Address(RVA = "0xE752C0", Offset = "0xE746C0", VA = "0x10E752C0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal T <CreateDefaultConstructor>b__1()
			{
				return null;
			}

			// Token: 0x04000197 RID: 407
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000197")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public Type type;

			// Token: 0x04000198 RID: 408
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000198")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public ConstructorInfo constructorInfo;
		}

		// Token: 0x02000063 RID: 99
		[Token(Token = "0x2000063")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0<T>
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001F7")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass6_0()
			{
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001F8")]
			[Address(RVA = "0xE75330", Offset = "0xE74730", VA = "0x10E75330")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal object <CreateGet>b__0(T o)
			{
				return null;
			}

			// Token: 0x04000199 RID: 409
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000199")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public PropertyInfo propertyInfo;
		}

		// Token: 0x02000064 RID: 100
		[Token(Token = "0x2000064")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0<T>
		{
			// Token: 0x060001F9 RID: 505 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001F9")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass7_0()
			{
			}

			// Token: 0x060001FA RID: 506 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001FA")]
			[Address(RVA = "0x359E90", Offset = "0x359290", VA = "0x10359E90")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal object <CreateGet>b__0(T o)
			{
				return null;
			}

			// Token: 0x0400019A RID: 410
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400019A")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public FieldInfo fieldInfo;
		}

		// Token: 0x02000065 RID: 101
		[Token(Token = "0x2000065")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0<T>
		{
			// Token: 0x060001FB RID: 507 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001FB")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass8_0()
			{
			}

			// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001FC")]
			[Address(RVA = "0xE75360", Offset = "0xE74760", VA = "0x10E75360")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal void <CreateSet>b__0(T o, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object v)
			{
			}

			// Token: 0x0400019B RID: 411
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400019B")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public FieldInfo fieldInfo;
		}

		// Token: 0x02000066 RID: 102
		[Token(Token = "0x2000066")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0<T>
		{
			// Token: 0x060001FD RID: 509 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001FD")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass9_0()
			{
			}

			// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001FE")]
			[Address(RVA = "0xE75390", Offset = "0xE74790", VA = "0x10E75390")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal void <CreateSet>b__0(T o, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object v)
			{
			}

			// Token: 0x0400019C RID: 412
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400019C")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public PropertyInfo propertyInfo;
		}
	}
}
