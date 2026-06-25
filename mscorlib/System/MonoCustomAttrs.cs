using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000179 RID: 377
	[Token(Token = "0x2000179")]
	internal static class MonoCustomAttrs
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		[Token(Token = "0x6000E6E")]
		[Address(RVA = "0x8340D0", Offset = "0x8334D0", VA = "0x108340D0")]
		private static bool IsUserCattrProvider(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E6F")]
		[Address(RVA = "0x832EA0", Offset = "0x8322A0", VA = "0x10832EA0")]
		internal static object[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs)
		{
			return null;
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E70")]
		[Address(RVA = "0x8338C0", Offset = "0x832CC0", VA = "0x108338C0")]
		internal static object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType)
		{
			return null;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E71")]
		[Address(RVA = "0x833CD0", Offset = "0x8330D0", VA = "0x10833CD0")]
		private static object[] GetPseudoCustomAttributes(Type type)
		{
			return null;
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E72")]
		[Address(RVA = "0x832C90", Offset = "0x832090", VA = "0x10832C90")]
		internal static object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly)
		{
			return null;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E73")]
		[Address(RVA = "0x832EC0", Offset = "0x8322C0", VA = "0x10832EC0")]
		internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E74")]
		[Address(RVA = "0x833790", Offset = "0x832B90", VA = "0x10833790")]
		internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit)
		{
			return null;
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E75")]
		[Address(RVA = "0x832E00", Offset = "0x832200", VA = "0x10832E00")]
		private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj)
		{
			return null;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E76")]
		[Address(RVA = "0x832E10", Offset = "0x832210", VA = "0x10832E10")]
		internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj)
		{
			return null;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		[Token(Token = "0x6000E77")]
		[Address(RVA = "0x833E30", Offset = "0x833230", VA = "0x10833E30")]
		internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		[Token(Token = "0x6000E78")]
		[Address(RVA = "0x833E10", Offset = "0x833210", VA = "0x10833E10")]
		internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType)
		{
			return default(bool);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E79")]
		[Address(RVA = "0x832800", Offset = "0x831C00", VA = "0x10832800")]
		private static PropertyInfo GetBasePropertyDefinition(MonoProperty property)
		{
			return null;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E7A")]
		[Address(RVA = "0x832640", Offset = "0x831A40", VA = "0x10832640")]
		private static EventInfo GetBaseEventDefinition(MonoEvent evt)
		{
			return null;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E7B")]
		[Address(RVA = "0x832A90", Offset = "0x831E90", VA = "0x10832A90")]
		private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj)
		{
			return null;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E7C")]
		[Address(RVA = "0x834280", Offset = "0x833680", VA = "0x10834280")]
		private static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType)
		{
			return null;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E7D")]
		[Address(RVA = "0x8344B0", Offset = "0x8338B0", VA = "0x108344B0")]
		private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType)
		{
			return null;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000E7E")]
		[Address(RVA = "0x834600", Offset = "0x833A00", VA = "0x10834600")]
		static MonoCustomAttrs()
		{
		}

		// Token: 0x04000614 RID: 1556
		[Token(Token = "0x4000614")]
		private static Assembly corlib;

		// Token: 0x04000615 RID: 1557
		[Token(Token = "0x4000615")]
		[ThreadStatic]
		private static Dictionary<Type, AttributeUsageAttribute> usage_cache;

		// Token: 0x04000616 RID: 1558
		[Token(Token = "0x4000616")]
		private static readonly AttributeUsageAttribute DefaultAttributeUsage;

		// Token: 0x0200017A RID: 378
		[Token(Token = "0x200017A")]
		private class AttributeInfo
		{
			// Token: 0x06000E7F RID: 3711 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E7F")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public AttributeInfo(AttributeUsageAttribute usage, int inheritanceLevel)
			{
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700015B")]
			public AttributeUsageAttribute Usage
			{
				[Token(Token = "0x6000E80")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
			[Token(Token = "0x1700015C")]
			public int InheritanceLevel
			{
				[Token(Token = "0x6000E81")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return 0;
				}
			}

			// Token: 0x04000617 RID: 1559
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000617")]
			private AttributeUsageAttribute _usage;

			// Token: 0x04000618 RID: 1560
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000618")]
			private int _inheritanceLevel;
		}
	}
}
