using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x200006C")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class ReflectionObject
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700006D")]
		public IDictionary<string, ReflectionMember> Members
		{
			[Token(Token = "0x6000217")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0xFFFE80", Offset = "0xFFF280", VA = "0x10FFFE80")]
		private ReflectionObject([Attribute(Name = "NullableAttribute", RVA = "0x26B20", Offset = "0x25F20")] ObjectConstructor<object> creator)
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000219")]
		[Address(RVA = "0xFFFE10", Offset = "0xFFF210", VA = "0x10FFFE10")]
		public object GetValue(object target, string member)
		{
			return null;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600021A")]
		[Address(RVA = "0xFFFDC0", Offset = "0xFFF1C0", VA = "0x10FFFDC0")]
		public Type GetType(string member)
		{
			return null;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600021B")]
		[Address(RVA = "0xFFF680", Offset = "0xFFEA80", VA = "0x10FFF680")]
		public static ReflectionObject Create(Type t, params string[] memberNames)
		{
			return null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600021C")]
		[Address(RVA = "0xFFF6A0", Offset = "0xFFEAA0", VA = "0x10FFF6A0")]
		public static ReflectionObject Create(Type t, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] MethodBase creator, params string[] memberNames)
		{
			return null;
		}

		// Token: 0x040001A0 RID: 416
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A0")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x269F0", Offset = "0x25DF0")]
		private readonly ObjectConstructor<object> <Creator>k__BackingField;

		// Token: 0x040001A1 RID: 417
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A1")]
		[CompilerGenerated]
		private readonly IDictionary<string, ReflectionMember> <Members>k__BackingField;

		// Token: 0x0200006D RID: 109
		[Token(Token = "0x200006D")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600021D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_0()
			{
			}

			// Token: 0x0600021E RID: 542 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600021E")]
			[Address(RVA = "0x1004CC0", Offset = "0x10040C0", VA = "0x11004CC0")]
			internal object <Create>b__0([Attribute(Name = "NullableAttribute", RVA = "0x26DE0", Offset = "0x261E0")] object[] args)
			{
				return null;
			}

			// Token: 0x040001A2 RID: 418
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001A2")]
			[Attribute(Name = "NullableAttribute", RVA = "0x26CB0", Offset = "0x260B0")]
			public Func<object> ctor;
		}

		// Token: 0x0200006E RID: 110
		[Token(Token = "0x200006E")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_1
		{
			// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600021F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_1()
			{
			}

			// Token: 0x06000220 RID: 544 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000220")]
			[Address(RVA = "0x1004D10", Offset = "0x1004110", VA = "0x11004D10")]
			internal object <Create>b__1(object target)
			{
				return null;
			}

			// Token: 0x040001A3 RID: 419
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001A3")]
			[Attribute(Name = "NullableAttribute", RVA = "0x26ED0", Offset = "0x262D0")]
			public MethodCall<object, object> call;
		}

		// Token: 0x0200006F RID: 111
		[Token(Token = "0x200006F")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_2
		{
			// Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000221")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_2()
			{
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000222")]
			[Address(RVA = "0x1004DE0", Offset = "0x10041E0", VA = "0x11004DE0")]
			internal void <Create>b__2(object target, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg)
			{
			}

			// Token: 0x040001A4 RID: 420
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001A4")]
			[Attribute(Name = "NullableAttribute", RVA = "0x26F50", Offset = "0x26350")]
			public MethodCall<object, object> call;
		}
	}
}
