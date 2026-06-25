using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	[Attribute(Name = "NullableAttribute", RVA = "0x27100", Offset = "0x26500")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x27100", Offset = "0x26500")]
	internal static class ReflectionUtils
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x10038A0", Offset = "0x1002CA0", VA = "0x110038A0")]
		static ReflectionUtils()
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x1003510", Offset = "0x1002910", VA = "0x11003510")]
		public static bool IsVirtual(this PropertyInfo propertyInfo)
		{
			return default(bool);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x10006A0", Offset = "0xFFFAA0", VA = "0x110006A0")]
		public static MethodInfo GetBaseDefinition(this PropertyInfo propertyInfo)
		{
			return null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x1003490", Offset = "0x1002890", VA = "0x11003490")]
		public static bool IsPublic(PropertyInfo property)
		{
			return default(bool);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x10023E0", Offset = "0x10017E0", VA = "0x110023E0")]
		public static string GetTypeName(Type t, TypeNameAssemblyFormatHandling assemblyFormat, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] ISerializationBinder binder)
		{
			return null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x1001C70", Offset = "0x1001070", VA = "0x11001C70")]
		private static string GetFullyQualifiedTypeName(Type t, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] ISerializationBinder binder)
		{
			return null;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x1003610", Offset = "0x1002A10", VA = "0x11003610")]
		private static string RemoveAssemblyDetails(string fullyQualifiedTypeName)
		{
			return null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x10026B0", Offset = "0x1001AB0", VA = "0x110026B0")]
		public static bool HasDefaultConstructor(Type t, bool nonPublic)
		{
			return default(bool);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x1000F00", Offset = "0x1000300", VA = "0x11000F00")]
		public static ConstructorInfo GetDefaultConstructor(Type t)
		{
			return null;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x1000F60", Offset = "0x1000360", VA = "0x11000F60")]
		public static ConstructorInfo GetDefaultConstructor(Type t, bool nonPublic)
		{
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x1003160", Offset = "0x1002560", VA = "0x11003160")]
		public static bool IsNullable(Type t)
		{
			return default(bool);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x1003070", Offset = "0x1002470", VA = "0x11003070")]
		public static bool IsNullableType(Type t)
		{
			return default(bool);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x1000180", Offset = "0xFFF580", VA = "0x11000180")]
		public static Type EnsureNotNullableType(Type t)
		{
			return null;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x1000130", Offset = "0xFFF530", VA = "0x11000130")]
		public static Type EnsureNotByRefType(Type t)
		{
			return null;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x1002F30", Offset = "0x1002330", VA = "0x11002F30")]
		public static bool IsGenericDefinition(Type type, Type genericInterfaceDefinition)
		{
			return default(bool);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x6000232")]
		[Address(RVA = "0x10027A0", Offset = "0x1001BA0", VA = "0x110027A0")]
		public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition)
		{
			return default(bool);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x1002800", Offset = "0x1001C00", VA = "0x11002800")]
		public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition, [Attribute(Name = "NotNullWhenAttribute", RVA = "0x1CD10", Offset = "0x1C110")] [Attribute(Name = "NullableAttribute", RVA = "0x1CD10", Offset = "0x1C110")] out Type implementingType)
		{
			return default(bool);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x1002DD0", Offset = "0x10021D0", VA = "0x11002DD0")]
		public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition)
		{
			return default(bool);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x1002B80", Offset = "0x1001F80", VA = "0x11002B80")]
		public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] out Type implementingType)
		{
			return default(bool);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x1002A80", Offset = "0x1001E80", VA = "0x11002A80")]
		private static bool InheritsGenericDefinitionInternal(Type type, Type genericClassDefinition, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] out Type implementingType)
		{
			return default(bool);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x1000C70", Offset = "0x1000070", VA = "0x11000C70")]
		public static Type GetCollectionItemType(Type type)
		{
			return null;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x1001330", Offset = "0x1000730", VA = "0x11001330")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public static void GetDictionaryKeyValueTypes([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] Type dictionaryType, out Type keyType, out Type valueType)
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x1001F60", Offset = "0x1001360", VA = "0x11001F60")]
		public static Type GetMemberUnderlyingType(MemberInfo member)
		{
			return null;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x1002E30", Offset = "0x1002230", VA = "0x11002E30")]
		public static bool IsByRefLikeType(Type type)
		{
			return default(bool);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x600023B")]
		[Address(RVA = "0x1002FD0", Offset = "0x10023D0", VA = "0x11002FD0")]
		public static bool IsIndexedProperty(PropertyInfo property)
		{
			return default(bool);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x600023C")]
		[Address(RVA = "0xFFFEE0", Offset = "0xFFF2E0", VA = "0x10FFFEE0")]
		public static bool CanReadMemberValue(MemberInfo member, bool nonPublic)
		{
			return default(bool);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x1000000", Offset = "0xFFF400", VA = "0x11000000")]
		public static bool CanSetMemberValue(MemberInfo member, bool nonPublic, bool canSetReadOnly)
		{
			return default(bool);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x10015D0", Offset = "0x10009D0", VA = "0x110015D0")]
		public static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x1003220", Offset = "0x1002620", VA = "0x11003220")]
		private static bool IsOverridenGenericMember(MemberInfo memberInfo, BindingFlags bindingAttr)
		{
			return default(bool);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x279070", Offset = "0x278470", VA = "0x10279070")]
		public static T GetAttribute<T>(object attributeProvider) where T : Attribute
		{
			return null;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x2790D0", Offset = "0x2784D0", VA = "0x102790D0")]
		public static T GetAttribute<T>(object attributeProvider, bool inherit) where T : Attribute
		{
			return null;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000242")]
		[Address(RVA = "0xBE1F90", Offset = "0xBE1390", VA = "0x10BE1F90")]
		public static T[] GetAttributes<T>(object attributeProvider, bool inherit) where T : Attribute
		{
			return null;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x10002A0", Offset = "0xFFF6A0", VA = "0x110002A0")]
		public static Attribute[] GetAttributes(object attributeProvider, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1003770", Offset = "0x1002B70", VA = "0x11003770")]
		public static StructMultiKey<string, string> SplitFullyQualifiedTypeName(string fullyQualifiedTypeName)
		{
			return default(StructMultiKey<string, string>);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x10001F0", Offset = "0xFFF5F0", VA = "0x110001F0")]
		private static int? GetAssemblyDelimiterIndex(string fullyQualifiedTypeName)
		{
			return null;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x1001D80", Offset = "0x1001180", VA = "0x11001D80")]
		public static MemberInfo GetMemberInfoFromType(Type targetType, MemberInfo memberInfo)
		{
			return null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x1001B80", Offset = "0x1000F80", VA = "0x11001B80")]
		public static IEnumerable<FieldInfo> GetFields(Type targetType, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x10007A0", Offset = "0xFFFBA0", VA = "0x110007A0")]
		private static void GetChildPrivateFields(IList<MemberInfo> initialFields, Type type, BindingFlags bindingAttr)
		{
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x1002140", Offset = "0x1001540", VA = "0x11002140")]
		public static IEnumerable<PropertyInfo> GetProperties(Type targetType, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x1003750", Offset = "0x1002B50", VA = "0x11003750")]
		public static BindingFlags RemoveFlag(this BindingFlags bindingAttr, BindingFlags flag)
		{
			return BindingFlags.Default;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x1000930", Offset = "0xFFFD30", VA = "0x11000930")]
		private static void GetChildPrivateProperties(IList<PropertyInfo> initialProperties, Type type, BindingFlags bindingAttr)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x1001050", Offset = "0x1000450", VA = "0x11001050")]
		public static object GetDefaultValue(Type type)
		{
			return null;
		}

		// Token: 0x040001A5 RID: 421
		[Token(Token = "0x40001A5")]
		public static readonly Type[] EmptyTypes;

		// Token: 0x02000071 RID: 113
		[Token(Token = "0x2000071")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600024D")]
			[Address(RVA = "0x1005250", Offset = "0x1004650", VA = "0x11005250")]
			static <>c()
			{
			}

			// Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600024E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600024F RID: 591 RVA: 0x00002A18 File Offset: 0x00000C18
			[Token(Token = "0x600024F")]
			[Address(RVA = "0x1004A60", Offset = "0x1003E60", VA = "0x11004A60")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetDefaultConstructor>b__11_0(ConstructorInfo c)
			{
				return default(bool);
			}

			// Token: 0x06000250 RID: 592 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000250")]
			[Address(RVA = "0x1004AC0", Offset = "0x1003EC0", VA = "0x11004AC0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal string <GetFieldsAndProperties>b__31_0(MemberInfo m)
			{
				return null;
			}

			// Token: 0x06000251 RID: 593 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000251")]
			[Address(RVA = "0x1004AC0", Offset = "0x1003EC0", VA = "0x11004AC0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal Type <GetMemberInfoFromType>b__39_0(ParameterInfo p)
			{
				return null;
			}

			// Token: 0x06000252 RID: 594 RVA: 0x00002A30 File Offset: 0x00000C30
			[Token(Token = "0x6000252")]
			[Address(RVA = "0x1004A40", Offset = "0x1003E40", VA = "0x11004A40")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetChildPrivateFields>b__41_0(FieldInfo f)
			{
				return default(bool);
			}

			// Token: 0x040001A6 RID: 422
			[Token(Token = "0x40001A6")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static readonly ReflectionUtils.<>c <>9;

			// Token: 0x040001A7 RID: 423
			[Token(Token = "0x40001A7")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<ConstructorInfo, bool> <>9__11_0;

			// Token: 0x040001A8 RID: 424
			[Token(Token = "0x40001A8")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<MemberInfo, string> <>9__31_0;

			// Token: 0x040001A9 RID: 425
			[Token(Token = "0x40001A9")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<ParameterInfo, Type> <>9__39_0;

			// Token: 0x040001AA RID: 426
			[Token(Token = "0x40001AA")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public static Func<FieldInfo, bool> <>9__41_0;
		}

		// Token: 0x02000072 RID: 114
		[Token(Token = "0x2000072")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000253")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass31_0()
			{
			}

			// Token: 0x06000254 RID: 596 RVA: 0x00002A48 File Offset: 0x00000C48
			[Token(Token = "0x6000254")]
			[Address(RVA = "0x1004EB0", Offset = "0x10042B0", VA = "0x11004EB0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetFieldsAndProperties>b__1(MemberInfo m)
			{
				return default(bool);
			}

			// Token: 0x040001AB RID: 427
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001AB")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public MemberInfo memberInfo;
		}

		// Token: 0x02000073 RID: 115
		[Token(Token = "0x2000073")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			// Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000255")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass44_0()
			{
			}

			// Token: 0x06000256 RID: 598 RVA: 0x00002A60 File Offset: 0x00000C60
			[Token(Token = "0x6000256")]
			[Address(RVA = "0x1004FB0", Offset = "0x10043B0", VA = "0x11004FB0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetChildPrivateProperties>b__0(PropertyInfo p)
			{
				return default(bool);
			}

			// Token: 0x06000257 RID: 599 RVA: 0x00002A78 File Offset: 0x00000C78
			[Token(Token = "0x6000257")]
			[Address(RVA = "0x1005010", Offset = "0x1004410", VA = "0x11005010")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetChildPrivateProperties>b__1(PropertyInfo p)
			{
				return default(bool);
			}

			// Token: 0x040001AC RID: 428
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001AC")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public PropertyInfo subTypeProperty;
		}

		// Token: 0x02000074 RID: 116
		[Token(Token = "0x2000074")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_1
		{
			// Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000258")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass44_1()
			{
			}

			// Token: 0x06000259 RID: 601 RVA: 0x00002A90 File Offset: 0x00000C90
			[Token(Token = "0x6000259")]
			[Address(RVA = "0x1005100", Offset = "0x1004500", VA = "0x11005100")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal bool <GetChildPrivateProperties>b__2(PropertyInfo p)
			{
				return default(bool);
			}

			// Token: 0x040001AD RID: 429
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001AD")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public Type subTypePropertyDeclaringType;

			// Token: 0x040001AE RID: 430
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001AE")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public ReflectionUtils.<>c__DisplayClass44_0 CS$<>8__locals1;
		}
	}
}
