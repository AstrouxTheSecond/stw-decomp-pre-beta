using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x02000102 RID: 258
	[Token(Token = "0x2000102")]
	internal sealed class ReflectTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		internal ReflectTypeDescriptionProvider()
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EB")]
		private static Hashtable IntrinsicTypeConverters
		{
			[Token(Token = "0x60005B0")]
			[Address(RVA = "0x7B3280", Offset = "0x7B2680", VA = "0x107B3280")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B1")]
		[Address(RVA = "0x7AF940", Offset = "0x7AED40", VA = "0x107AF940", Slot = "4")]
		public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return null;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B2")]
		[Address(RVA = "0x7AF870", Offset = "0x7AEC70", VA = "0x107AF870")]
		private static object CreateInstance(Type objectType, Type callingType)
		{
			return null;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x7AFAB0", Offset = "0x7AEEB0", VA = "0x107AFAB0")]
		internal AttributeCollection GetAttributes(Type type)
		{
			return null;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B4")]
		[Address(RVA = "0x7AFAE0", Offset = "0x7AEEE0", VA = "0x107AFAE0", Slot = "5")]
		public override IDictionary GetCache(object instance)
		{
			return null;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B5")]
		[Address(RVA = "0x7AFC60", Offset = "0x7AF060", VA = "0x107AFC60")]
		internal TypeConverter GetConverter(Type type, object instance)
		{
			return null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x7AFC90", Offset = "0x7AF090", VA = "0x107AFC90")]
		internal AttributeCollection GetExtendedAttributes(object instance)
		{
			return null;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0x7AFCE0", Offset = "0x7AF0E0", VA = "0x107AFCE0")]
		internal TypeConverter GetExtendedConverter(object instance)
		{
			return null;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x7AFD20", Offset = "0x7AF120", VA = "0x107AFD20")]
		internal PropertyDescriptorCollection GetExtendedProperties(object instance)
		{
			return null;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x7B0170", Offset = "0x7AF570", VA = "0x107B0170", Slot = "7")]
		protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
		{
			return null;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0x7B03D0", Offset = "0x7AF7D0", VA = "0x107B03D0")]
		private static IExtenderProvider[] GetExtenders(ICollection components, object instance, IDictionary cache)
		{
			return null;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x7B0100", Offset = "0x7AF500", VA = "0x107B0100")]
		internal object GetExtendedPropertyOwner(object instance, PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			return null;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x7B0B50", Offset = "0x7AFF50", VA = "0x107B0B50")]
		internal PropertyDescriptorCollection GetProperties(Type type)
		{
			return null;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BE")]
		[Address(RVA = "0x7B0B80", Offset = "0x7AFF80", VA = "0x107B0B80")]
		internal object GetPropertyOwner(Type type, object instance, PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BF")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "8")]
		public override Type GetReflectionType(Type objectType, object instance)
		{
			return null;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C0")]
		[Address(RVA = "0x7B0BD0", Offset = "0x7AFFD0", VA = "0x107B0BD0")]
		private ReflectTypeDescriptionProvider.ReflectedTypeData GetTypeData(Type type, bool createIfNeeded)
		{
			return null;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C1")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return null;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0x7B0E30", Offset = "0x7B0230", VA = "0x107B0E30")]
		private static Type GetTypeFromName(string typeName)
		{
			return null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x7B0F30", Offset = "0x7B0330", VA = "0x107B0F30")]
		internal bool IsPopulated(Type type)
		{
			return default(bool);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C4")]
		[Address(RVA = "0x7B0F60", Offset = "0x7B0360", VA = "0x107B0F60")]
		private static Attribute[] ReflectGetAttributes(Type type)
		{
			return null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x7B13A0", Offset = "0x7B07A0", VA = "0x107B13A0")]
		internal static Attribute[] ReflectGetAttributes(MemberInfo member)
		{
			return null;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x7B17E0", Offset = "0x7B0BE0", VA = "0x107B17E0")]
		private static PropertyDescriptor[] ReflectGetExtendedProperties(IExtenderProvider provider)
		{
			return null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x7B22A0", Offset = "0x7B16A0", VA = "0x107B22A0")]
		private static PropertyDescriptor[] ReflectGetProperties(Type type)
		{
			return null;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x7B27F0", Offset = "0x7B1BF0", VA = "0x107B27F0")]
		internal void Refresh(Type type)
		{
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x7B2820", Offset = "0x7B1C20", VA = "0x107B2820")]
		private static object SearchIntrinsicTable(Hashtable table, Type callingType)
		{
			return null;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x7B2FA0", Offset = "0x7B23A0", VA = "0x107B2FA0")]
		static ReflectTypeDescriptionProvider()
		{
		}

		// Token: 0x040003D3 RID: 979
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003D3")]
		private Hashtable _typeData;

		// Token: 0x040003D4 RID: 980
		[Token(Token = "0x40003D4")]
		private static Type[] _typeConstructor;

		// Token: 0x040003D5 RID: 981
		[Token(Token = "0x40003D5")]
		private static Hashtable _intrinsicTypeConverters;

		// Token: 0x040003D6 RID: 982
		[Token(Token = "0x40003D6")]
		private static object _intrinsicReferenceKey;

		// Token: 0x040003D7 RID: 983
		[Token(Token = "0x40003D7")]
		private static object _intrinsicNullableKey;

		// Token: 0x040003D8 RID: 984
		[Token(Token = "0x40003D8")]
		private static object _dictionaryKey;

		// Token: 0x040003D9 RID: 985
		[Token(Token = "0x40003D9")]
		private static Hashtable _propertyCache;

		// Token: 0x040003DA RID: 986
		[Token(Token = "0x40003DA")]
		private static Hashtable _attributeCache;

		// Token: 0x040003DB RID: 987
		[Token(Token = "0x40003DB")]
		private static Hashtable _extendedPropertyCache;

		// Token: 0x040003DC RID: 988
		[Token(Token = "0x40003DC")]
		private static readonly Guid _extenderProviderKey;

		// Token: 0x040003DD RID: 989
		[Token(Token = "0x40003DD")]
		private static readonly Guid _extenderPropertiesKey;

		// Token: 0x040003DE RID: 990
		[Token(Token = "0x40003DE")]
		private static readonly Guid _extenderProviderPropertiesKey;

		// Token: 0x040003DF RID: 991
		[Token(Token = "0x40003DF")]
		private static readonly Type[] _skipInterfaceAttributeList;

		// Token: 0x040003E0 RID: 992
		[Token(Token = "0x40003E0")]
		private static object _internalSyncObject;

		// Token: 0x02000103 RID: 259
		[Token(Token = "0x2000103")]
		private class ReflectedTypeData
		{
			// Token: 0x060005CB RID: 1483 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005CB")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal ReflectedTypeData(Type type)
			{
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060005CC RID: 1484 RVA: 0x000044A0 File Offset: 0x000026A0
			[Token(Token = "0x170000EC")]
			internal bool IsPopulated
			{
				[Token(Token = "0x60005CC")]
				[Address(RVA = "0x84DEA0", Offset = "0x84D2A0", VA = "0x1084DEA0")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005CD")]
			[Address(RVA = "0x84D150", Offset = "0x84C550", VA = "0x1084D150")]
			internal AttributeCollection GetAttributes()
			{
				return null;
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005CE")]
			[Address(RVA = "0x84D5D0", Offset = "0x84C9D0", VA = "0x1084D5D0")]
			internal TypeConverter GetConverter(object instance)
			{
				return null;
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005CF")]
			[Address(RVA = "0x84DA70", Offset = "0x84CE70", VA = "0x1084DA70")]
			internal PropertyDescriptorCollection GetProperties()
			{
				return null;
			}

			// Token: 0x060005D0 RID: 1488 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D0")]
			[Address(RVA = "0x84DCC0", Offset = "0x84D0C0", VA = "0x1084DCC0")]
			private Type GetTypeFromName(string typeName)
			{
				return null;
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005D1")]
			[Address(RVA = "0x84DE60", Offset = "0x84D260", VA = "0x1084DE60")]
			internal void Refresh()
			{
			}

			// Token: 0x040003E1 RID: 993
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003E1")]
			private Type _type;

			// Token: 0x040003E2 RID: 994
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003E2")]
			private AttributeCollection _attributes;

			// Token: 0x040003E3 RID: 995
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40003E3")]
			private EventDescriptorCollection _events;

			// Token: 0x040003E4 RID: 996
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40003E4")]
			private PropertyDescriptorCollection _properties;

			// Token: 0x040003E5 RID: 997
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40003E5")]
			private TypeConverter _converter;

			// Token: 0x040003E6 RID: 998
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40003E6")]
			private object[] _editors;

			// Token: 0x040003E7 RID: 999
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40003E7")]
			private Type[] _editorTypes;

			// Token: 0x040003E8 RID: 1000
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40003E8")]
			private int _editorCount;
		}
	}
}
