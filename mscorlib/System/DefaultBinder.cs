using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000D0 RID: 208
	[Token(Token = "0x20000D0")]
	[Serializable]
	internal class DefaultBinder : Binder
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000770")]
		[Address(RVA = "0xB39A50", Offset = "0xB38E50", VA = "0x10B39A50", Slot = "4")]
		public override MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo cultureInfo, string[] names, out object state)
		{
			return null;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000771")]
		[Address(RVA = "0xB39620", Offset = "0xB38A20", VA = "0x10B39620", Slot = "5")]
		public override FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo cultureInfo)
		{
			return null;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000772")]
		[Address(RVA = "0xB3D1B0", Offset = "0xB3C5B0", VA = "0x10B3D1B0", Slot = "6")]
		public override MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000773")]
		[Address(RVA = "0xB3D780", Offset = "0xB3CB80", VA = "0x10B3D780", Slot = "7")]
		public override PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000774")]
		[Address(RVA = "0xB3BA80", Offset = "0xB3AE80", VA = "0x10B3BA80", Slot = "8")]
		public override object ChangeType(object value, Type type, CultureInfo cultureInfo)
		{
			return null;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000775")]
		[Address(RVA = "0xB3CDD0", Offset = "0xB3C1D0", VA = "0x10B3CDD0", Slot = "9")]
		public override void ReorderArgumentArray(ref object[] args, object state)
		{
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000776")]
		[Address(RVA = "0xB3BE00", Offset = "0xB3B200", VA = "0x10B3BE00")]
		public static MethodBase ExactBinding(MethodBase[] match, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000777")]
		[Address(RVA = "0xB3C0C0", Offset = "0xB3B4C0", VA = "0x10B3C0C0")]
		public static PropertyInfo ExactPropertyBinding(PropertyInfo[] match, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00007170 File Offset: 0x00005370
		[Token(Token = "0x6000778")]
		[Address(RVA = "0xB3C9F0", Offset = "0xB3BDF0", VA = "0x10B3C9F0")]
		private static int FindMostSpecific(ParameterInfo[] p1, int[] paramOrder1, Type paramArrayType1, ParameterInfo[] p2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args)
		{
			return 0;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00007188 File Offset: 0x00005388
		[Token(Token = "0x6000779")]
		[Address(RVA = "0xB3C6A0", Offset = "0xB3BAA0", VA = "0x10B3C6A0")]
		private static int FindMostSpecificType(Type c1, Type c2, Type t)
		{
			return 0;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000071A0 File Offset: 0x000053A0
		[Token(Token = "0x600077A")]
		[Address(RVA = "0xB3C4A0", Offset = "0xB3B8A0", VA = "0x10B3C4A0")]
		private static int FindMostSpecificMethod(MethodBase m1, int[] paramOrder1, Type paramArrayType1, MethodBase m2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args)
		{
			return 0;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000071B8 File Offset: 0x000053B8
		[Token(Token = "0x600077B")]
		[Address(RVA = "0xB3C3F0", Offset = "0xB3B7F0", VA = "0x10B3C3F0")]
		private static int FindMostSpecificField(FieldInfo cur1, FieldInfo cur2)
		{
			return 0;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000071D0 File Offset: 0x000053D0
		[Token(Token = "0x600077C")]
		[Address(RVA = "0xB3C3F0", Offset = "0xB3B7F0", VA = "0x10B3C3F0")]
		private static int FindMostSpecificProperty(PropertyInfo cur1, PropertyInfo cur2)
		{
			return 0;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000071E8 File Offset: 0x000053E8
		[Token(Token = "0x600077D")]
		[Address(RVA = "0xB3BAE0", Offset = "0xB3AEE0", VA = "0x10B3BAE0")]
		internal static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2)
		{
			return default(bool);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00007200 File Offset: 0x00005400
		[Token(Token = "0x600077E")]
		[Address(RVA = "0xB3CD50", Offset = "0xB3C150", VA = "0x10B3CD50")]
		internal static int GetHierarchyDepth(Type t)
		{
			return 0;
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600077F")]
		[Address(RVA = "0xB3C310", Offset = "0xB3B710", VA = "0x10B3C310")]
		internal static MethodBase FindMostDerivedNewSlotMeth(MethodBase[] match, int cMatches)
		{
			return null;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000780")]
		[Address(RVA = "0xB3D070", Offset = "0xB3C470", VA = "0x10B3D070")]
		private static void ReorderParams(int[] paramOrder, object[] vars)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00007218 File Offset: 0x00005418
		[Token(Token = "0x6000781")]
		[Address(RVA = "0xB3BC40", Offset = "0xB3B040", VA = "0x10B3BC40")]
		private static bool CreateParamOrder(int[] paramOrder, ParameterInfo[] pars, string[] names)
		{
			return default(bool);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00007230 File Offset: 0x00005430
		[Token(Token = "0x6000782")]
		[Address(RVA = "0xB3B850", Offset = "0xB3AC50", VA = "0x10B3B850")]
		private static bool CanConvertPrimitive(RuntimeType source, RuntimeType target)
		{
			return default(bool);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00007248 File Offset: 0x00005448
		[Token(Token = "0x6000783")]
		[Address(RVA = "0xB3B780", Offset = "0xB3AB80", VA = "0x10B3B780")]
		private static bool CanConvertPrimitiveObjectToType(object source, RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DefaultBinder()
		{
		}

		// Token: 0x020000D1 RID: 209
		[Token(Token = "0x20000D1")]
		internal class BinderState
		{
			// Token: 0x06000785 RID: 1925 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000785")]
			[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
			internal BinderState(int[] argsMap, int originalSize, bool isParamArray)
			{
			}

			// Token: 0x04000325 RID: 805
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000325")]
			internal int[] m_argsMap;

			// Token: 0x04000326 RID: 806
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000326")]
			internal int m_originalSize;

			// Token: 0x04000327 RID: 807
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000327")]
			internal bool m_isParamArray;
		}

		// Token: 0x020000D2 RID: 210
		[Token(Token = "0x20000D2")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000786 RID: 1926 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000786")]
			[Address(RVA = "0x437150", Offset = "0x436550", VA = "0x10437150")]
			static <>c()
			{
			}

			// Token: 0x06000787 RID: 1927 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000787")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x00007260 File Offset: 0x00005460
			[Token(Token = "0x6000788")]
			[Address(RVA = "0x436EF0", Offset = "0x4362F0", VA = "0x10436EF0")]
			internal bool <SelectProperty>b__3_0(Type t)
			{
				return default(bool);
			}

			// Token: 0x04000328 RID: 808
			[Token(Token = "0x4000328")]
			public static readonly DefaultBinder.<>c <>9;

			// Token: 0x04000329 RID: 809
			[Token(Token = "0x4000329")]
			public static Predicate<Type> <>9__3_0;
		}
	}
}
