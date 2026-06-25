using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000128 RID: 296
	[Token(Token = "0x2000128")]
	[Serializable]
	[StructLayout(0)]
	internal class RuntimeType : TypeInfo, ISerializable, ICloneable
	{
		// Token: 0x06000A25 RID: 2597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A25")]
		[Address(RVA = "0x356D40", Offset = "0x356140", VA = "0x10356D40")]
		private static void ThrowIfTypeNeverValidGenericArgument(RuntimeType type)
		{
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A26")]
		[Address(RVA = "0x356AE0", Offset = "0x355EE0", VA = "0x10356AE0")]
		internal static void SanityCheckGenericArguments(RuntimeType[] genericArguments, RuntimeType[] genericParamters)
		{
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A27")]
		[Address(RVA = "0x356C90", Offset = "0x356090", VA = "0x10356C90")]
		private static void SplitName(string fullname, out string name, out string ns)
		{
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A28")]
		[Address(RVA = "0x350200", Offset = "0x34F600", VA = "0x10350200")]
		private static void FilterHelper(BindingFlags bindingFlags, ref string name, bool allowPrefixLookup, out bool prefixLookup, out bool ignoreCase, out RuntimeType.MemberListType listType)
		{
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A29")]
		[Address(RVA = "0x3502F0", Offset = "0x34F6F0", VA = "0x103502F0")]
		private static void FilterHelper(BindingFlags bindingFlags, ref string name, out bool ignoreCase, out RuntimeType.MemberListType listType)
		{
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x000091F8 File Offset: 0x000073F8
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x3500B0", Offset = "0x34F4B0", VA = "0x103500B0")]
		private static bool FilterApplyPrefixLookup(MemberInfo memberInfo, string name, bool ignoreCase)
		{
			return default(bool);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00009210 File Offset: 0x00007410
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0x34FBE0", Offset = "0x34EFE0", VA = "0x1034FBE0")]
		private static bool FilterApplyBase(MemberInfo memberInfo, BindingFlags bindingFlags, bool isPublic, bool isNonProtectedInternal, bool isStatic, string name, bool prefixLookup)
		{
			return default(bool);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00009228 File Offset: 0x00007428
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0x350120", Offset = "0x34F520", VA = "0x10350120")]
		private static bool FilterApplyType(Type type, BindingFlags bindingFlags, string name, bool prefixLookup, string ns)
		{
			return default(bool);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00009240 File Offset: 0x00007440
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0x350030", Offset = "0x34F430", VA = "0x10350030")]
		private static bool FilterApplyMethodInfo(RuntimeMethodInfo method, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes)
		{
			return default(bool);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00009258 File Offset: 0x00007458
		[Token(Token = "0x6000A2E")]
		[Address(RVA = "0x34FD90", Offset = "0x34F190", VA = "0x1034FD90")]
		private static bool FilterApplyConstructorInfo(RuntimeConstructorInfo constructor, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes)
		{
			return default(bool);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00009270 File Offset: 0x00007470
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x34FE10", Offset = "0x34F210", VA = "0x1034FE10")]
		private static bool FilterApplyMethodBase(MethodBase methodBase, BindingFlags methodFlags, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes)
		{
			return default(bool);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x3572F0", Offset = "0x3566F0", VA = "0x103572F0")]
		internal RuntimeType()
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00009288 File Offset: 0x00007488
		[Token(Token = "0x6000A31")]
		[Address(RVA = "0x356290", Offset = "0x355690", VA = "0x10356290")]
		internal bool IsSpecialSerializableType()
		{
			return default(bool);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x000092A0 File Offset: 0x000074A0
		[Token(Token = "0x6000A32")]
		[Address(RVA = "0x352BF0", Offset = "0x351FF0", VA = "0x10352BF0")]
		private RuntimeType.ListBuilder<MethodInfo> GetMethodCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<MethodInfo>);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x000092B8 File Offset: 0x000074B8
		[Token(Token = "0x6000A33")]
		[Address(RVA = "0x350810", Offset = "0x34FC10", VA = "0x10350810")]
		private RuntimeType.ListBuilder<ConstructorInfo> GetConstructorCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<ConstructorInfo>);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x000092D0 File Offset: 0x000074D0
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x353D60", Offset = "0x353160", VA = "0x10353D60")]
		private RuntimeType.ListBuilder<PropertyInfo> GetPropertyCandidates(string name, BindingFlags bindingAttr, Type[] types, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<PropertyInfo>);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x000092E8 File Offset: 0x000074E8
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x351730", Offset = "0x350B30", VA = "0x10351730")]
		private RuntimeType.ListBuilder<EventInfo> GetEventCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<EventInfo>);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00009300 File Offset: 0x00007500
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x351D00", Offset = "0x351100", VA = "0x10351D00")]
		private RuntimeType.ListBuilder<FieldInfo> GetFieldCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<FieldInfo>);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00009318 File Offset: 0x00007518
		[Token(Token = "0x6000A37")]
		[Address(RVA = "0x353290", Offset = "0x352690", VA = "0x10353290")]
		private RuntimeType.ListBuilder<Type> GetNestedTypeCandidates(string fullname, BindingFlags bindingAttr, bool allowPrefixLookup)
		{
			return default(RuntimeType.ListBuilder<Type>);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A38")]
		[Address(RVA = "0x353230", Offset = "0x352630", VA = "0x10353230", Slot = "43")]
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A39")]
		[Address(RVA = "0x350E30", Offset = "0x350230", VA = "0x10350E30", Slot = "36")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3A")]
		[Address(RVA = "0x353D00", Offset = "0x353100", VA = "0x10353D00", Slot = "56")]
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x3523D0", Offset = "0x3517D0", VA = "0x103523D0", Slot = "46")]
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3C")]
		[Address(RVA = "0x352D80", Offset = "0x352180", VA = "0x10352D80", Slot = "41")]
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3D")]
		[Address(RVA = "0x350A40", Offset = "0x34FE40", VA = "0x10350A40", Slot = "34")]
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3E")]
		[Address(RVA = "0x353F10", Offset = "0x353310", VA = "0x10353F10", Slot = "55")]
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A3F")]
		[Address(RVA = "0x3518C0", Offset = "0x350CC0", VA = "0x103518C0", Slot = "49")]
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A40")]
		[Address(RVA = "0x351E90", Offset = "0x351290", VA = "0x10351E90", Slot = "44")]
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A41")]
		[Address(RVA = "0x353480", Offset = "0x352880", VA = "0x10353480", Slot = "59")]
		public override Type GetNestedType(string fullname, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x3527B0", Offset = "0x351BB0", VA = "0x103527B0", Slot = "62")]
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C8")]
		public override Module Module
		{
			[Token(Token = "0x6000A43")]
			[Address(RVA = "0x3540F0", Offset = "0x3534F0", VA = "0x103540F0", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A44")]
		[Address(RVA = "0x3540F0", Offset = "0x3534F0", VA = "0x103540F0")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C9")]
		public override Assembly Assembly
		{
			[Token(Token = "0x6000A45")]
			[Address(RVA = "0x3540E0", Offset = "0x3534E0", VA = "0x103540E0", Slot = "24")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A46")]
		[Address(RVA = "0x3540E0", Offset = "0x3534E0", VA = "0x103540E0")]
		internal RuntimeAssembly GetRuntimeAssembly()
		{
			return null;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00009330 File Offset: 0x00007530
		[Token(Token = "0x170000CA")]
		public override RuntimeTypeHandle TypeHandle
		{
			[Token(Token = "0x6000A47")]
			[Address(RVA = "0x357880", Offset = "0x356C80", VA = "0x10357880", Slot = "25")]
			get
			{
				return default(RuntimeTypeHandle);
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00009348 File Offset: 0x00007548
		[Token(Token = "0x6000A48")]
		[Address(RVA = "0x356260", Offset = "0x355660", VA = "0x10356260", Slot = "114")]
		public override bool IsInstanceOfType(object o)
		{
			return default(bool);
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00009360 File Offset: 0x00007560
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x356360", Offset = "0x355760", VA = "0x10356360", Slot = "113")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override bool IsSubclassOf(Type type)
		{
			return default(bool);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00009378 File Offset: 0x00007578
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x3551E0", Offset = "0x3545E0", VA = "0x103551E0", Slot = "115")]
		public override bool IsAssignableFrom(Type c)
		{
			return default(bool);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00009390 File Offset: 0x00007590
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x3561D0", Offset = "0x3555D0", VA = "0x103561D0", Slot = "116")]
		public override bool IsEquivalentTo(Type other)
		{
			return default(bool);
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000CB")]
		public override Type BaseType
		{
			[Token(Token = "0x6000A4C")]
			[Address(RVA = "0x357390", Offset = "0x356790", VA = "0x10357390", Slot = "30")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x3505C0", Offset = "0x34F9C0", VA = "0x103505C0")]
		private RuntimeType GetBaseType()
		{
			return null;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000CC")]
		public override Type UnderlyingSystemType
		{
			[Token(Token = "0x6000A4E")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "112")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000093A8 File Offset: 0x000075A8
		[Token(Token = "0x6000A4F")]
		[Address(RVA = "0x3505B0", Offset = "0x34F9B0", VA = "0x103505B0", Slot = "94")]
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.NotPublic;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000093C0 File Offset: 0x000075C0
		[Token(Token = "0x6000A50")]
		[Address(RVA = "0x3552D0", Offset = "0x3546D0", VA = "0x103552D0", Slot = "101")]
		protected override bool IsContextfulImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000093D8 File Offset: 0x000075D8
		[Token(Token = "0x6000A51")]
		[Address(RVA = "0x3552A0", Offset = "0x3546A0", VA = "0x103552A0", Slot = "96")]
		protected override bool IsByRefImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000093F0 File Offset: 0x000075F0
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0x356280", Offset = "0x355680", VA = "0x10356280", Slot = "98")]
		protected override bool IsPrimitiveImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00009408 File Offset: 0x00007608
		[Token(Token = "0x6000A53")]
		[Address(RVA = "0x356270", Offset = "0x355670", VA = "0x10356270", Slot = "97")]
		protected override bool IsPointerImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00009420 File Offset: 0x00007620
		[Token(Token = "0x6000A54")]
		[Address(RVA = "0x3552B0", Offset = "0x3546B0", VA = "0x103552B0", Slot = "99")]
		protected override bool IsCOMObjectImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00009438 File Offset: 0x00007638
		[Token(Token = "0x6000A55")]
		[Address(RVA = "0x3564C0", Offset = "0x3558C0", VA = "0x103564C0", Slot = "93")]
		protected override bool IsValueTypeImpl()
		{
			return default(bool);
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00009450 File Offset: 0x00007650
		[Token(Token = "0x170000CD")]
		public override bool IsEnum
		{
			[Token(Token = "0x6000A56")]
			[Address(RVA = "0x3576F0", Offset = "0x356AF0", VA = "0x103576F0", Slot = "75")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00009468 File Offset: 0x00007668
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x354310", Offset = "0x353710", VA = "0x10354310", Slot = "106")]
		protected override bool HasElementTypeImpl()
		{
			return default(bool);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00009480 File Offset: 0x00007680
		[Token(Token = "0x170000CE")]
		public override GenericParameterAttributes GenericParameterAttributes
		{
			[Token(Token = "0x6000A58")]
			[Address(RVA = "0x357580", Offset = "0x356980", VA = "0x10357580", Slot = "64")]
			get
			{
				return GenericParameterAttributes.None;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00009498 File Offset: 0x00007698
		[Token(Token = "0x170000CF")]
		internal override bool IsSzArray
		{
			[Token(Token = "0x6000A59")]
			[Address(RVA = "0x3577E0", Offset = "0x356BE0", VA = "0x103577E0", Slot = "78")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000094B0 File Offset: 0x000076B0
		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x3551D0", Offset = "0x3545D0", VA = "0x103551D0", Slot = "95")]
		protected override bool IsArrayImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000094C8 File Offset: 0x000076C8
		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x350530", Offset = "0x34F930", VA = "0x10350530", Slot = "29")]
		public override int GetArrayRank()
		{
			return 0;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0x351280", Offset = "0x350680", VA = "0x10351280", Slot = "103")]
		public override Type GetElementType()
		{
			return null;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A5D")]
		[Address(RVA = "0x351420", Offset = "0x350820", VA = "0x10351420", Slot = "107")]
		public override string[] GetEnumNames()
		{
			return null;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x3515B0", Offset = "0x3509B0", VA = "0x103515B0", Slot = "108")]
		public override Array GetEnumValues()
		{
			return null;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x351500", Offset = "0x350900", VA = "0x10351500", Slot = "109")]
		public override Type GetEnumUnderlyingType()
		{
			return null;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000094E0 File Offset: 0x000076E0
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x355D80", Offset = "0x355180", VA = "0x10355D80", Slot = "110")]
		public override bool IsEnumDefined(object value)
		{
			return default(bool);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A61")]
		[Address(RVA = "0x351290", Offset = "0x350690", VA = "0x10351290", Slot = "111")]
		public override string GetEnumName(object value)
		{
			return null;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x352450", Offset = "0x351850", VA = "0x10352450")]
		internal RuntimeType[] GetGenericArgumentsInternal()
		{
			return null;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A63")]
		[Address(RVA = "0x3524D0", Offset = "0x3518D0", VA = "0x103524D0", Slot = "104")]
		public override Type[] GetGenericArguments()
		{
			return null;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A64")]
		[Address(RVA = "0x3566C0", Offset = "0x355AC0", VA = "0x103566C0", Slot = "100")]
		public override Type MakeGenericType(params Type[] instantiation)
		{
			return null;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x000094F8 File Offset: 0x000076F8
		[Token(Token = "0x170000D0")]
		public override bool IsGenericTypeDefinition
		{
			[Token(Token = "0x6000A65")]
			[Address(RVA = "0x357760", Offset = "0x356B60", VA = "0x10357760", Slot = "80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00009510 File Offset: 0x00007710
		[Token(Token = "0x170000D1")]
		public override bool IsGenericParameter
		{
			[Token(Token = "0x6000A66")]
			[Address(RVA = "0x357750", Offset = "0x356B50", VA = "0x10357750", Slot = "82")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00009528 File Offset: 0x00007728
		[Token(Token = "0x170000D2")]
		public override int GenericParameterPosition
		{
			[Token(Token = "0x6000A67")]
			[Address(RVA = "0x357630", Offset = "0x356A30", VA = "0x10357630", Slot = "83")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A68")]
		[Address(RVA = "0x352650", Offset = "0x351A50", VA = "0x10352650", Slot = "105")]
		public override Type GetGenericTypeDefinition()
		{
			return null;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00009540 File Offset: 0x00007740
		[Token(Token = "0x170000D3")]
		public override bool IsGenericType
		{
			[Token(Token = "0x6000A69")]
			[Address(RVA = "0x357770", Offset = "0x356B70", VA = "0x10357770", Slot = "79")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00009558 File Offset: 0x00007758
		[Token(Token = "0x170000D4")]
		public override bool IsConstructedGenericType
		{
			[Token(Token = "0x6000A6A")]
			[Address(RVA = "0x3576B0", Offset = "0x356AB0", VA = "0x103576B0", Slot = "81")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A6B")]
		[Address(RVA = "0x354320", Offset = "0x353720", VA = "0x10354320", Slot = "23")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		public override object InvokeMember(string name, BindingFlags bindingFlags, Binder binder, object target, object[] providedArgs, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParams)
		{
			return null;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00009570 File Offset: 0x00007770
		[Token(Token = "0x6000A6C")]
		[Address(RVA = "0x34FBD0", Offset = "0x34EFD0", VA = "0x1034FBD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00009588 File Offset: 0x00007788
		[Token(Token = "0x6000A6D")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(RuntimeType left, RuntimeType right)
		{
			return default(bool);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000095A0 File Offset: 0x000077A0
		[Token(Token = "0x6000A6E")]
		[Address(RVA = "0x3578E0", Offset = "0x356CE0", VA = "0x103578E0")]
		public static bool operator !=(RuntimeType left, RuntimeType right)
		{
			return default(bool);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A6F")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "125")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x3539E0", Offset = "0x352DE0", VA = "0x103539E0", Slot = "124")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0x350EC0", Offset = "0x3502C0", VA = "0x10350EC0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A72")]
		[Address(RVA = "0x350F40", Offset = "0x350340", VA = "0x10350F40", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000095B8 File Offset: 0x000077B8
		[Token(Token = "0x6000A73")]
		[Address(RVA = "0x355C50", Offset = "0x355050", VA = "0x10355C50", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0x350EB0", Offset = "0x3502B0", VA = "0x10350EB0", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A75")]
		[Address(RVA = "0x3503C0", Offset = "0x34F7C0", VA = "0x103503C0", Slot = "117")]
		internal override string FormatTypeName(bool serialization)
		{
			return null;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x000095D0 File Offset: 0x000077D0
		[Token(Token = "0x170000D5")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x6000A76")]
			[Address(RVA = "0x3577F0", Offset = "0x356BF0", VA = "0x103577F0", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000D6")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6000A77")]
			[Address(RVA = "0x357860", Offset = "0x356C60", VA = "0x10357860", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x000095E8 File Offset: 0x000077E8
		[Token(Token = "0x170000D7")]
		public override int MetadataToken
		{
			[Token(Token = "0x6000A78")]
			[Address(RVA = "0x357830", Offset = "0x356C30", VA = "0x10357830", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x34EEC0", Offset = "0x34E2C0", VA = "0x1034EEC0")]
		private void CreateInstanceCheckThis()
		{
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x34F280", Offset = "0x34E680", VA = "0x1034F280")]
		internal object CreateInstanceImpl(BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x34F0A0", Offset = "0x34E4A0", VA = "0x1034F0A0")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal object CreateInstanceDefaultCtor(bool publicOnly, bool skipCheckThis, bool fillCache, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x351070", Offset = "0x350470", VA = "0x10351070")]
		internal MonoCMethod GetDefaultConstructor()
		{
			return null;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0x3511D0", Offset = "0x3505D0", VA = "0x103511D0")]
		private string GetDefaultMemberName()
		{
			return null;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x354100", Offset = "0x353500", VA = "0x10354100")]
		internal RuntimeConstructorInfo GetSerializationCtor()
		{
			return null;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x34FBA0", Offset = "0x34EFA0", VA = "0x1034FBA0")]
		internal object CreateInstanceSlow(bool publicOnly, bool skipCheckThis, bool fillCache, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x34F920", Offset = "0x34ED20", VA = "0x1034F920")]
		private object CreateInstanceMono(bool nonPublic)
		{
			return null;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A81")]
		[Address(RVA = "0x34ED20", Offset = "0x34E120", VA = "0x1034ED20")]
		internal object CheckValue(object value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
		{
			return null;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A82")]
		[Address(RVA = "0x356E70", Offset = "0x356270", VA = "0x10356E70")]
		private object TryConvertToType(object value, ref bool failed)
		{
			return null;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x3552E0", Offset = "0x3546E0", VA = "0x103552E0")]
		private static object IsConvertibleToPrimitiveType(object value, Type targetType)
		{
			return null;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A84")]
		[Address(RVA = "0x3507A0", Offset = "0x34FBA0", VA = "0x103507A0")]
		private string GetCachedName(TypeNameKind kind)
		{
			return null;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A85")]
		[Address(RVA = "0x3578B0", Offset = "0x356CB0", VA = "0x103578B0")]
		private Type make_array_type(int rank)
		{
			return null;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A86")]
		[Address(RVA = "0x3565B0", Offset = "0x3559B0", VA = "0x103565B0", Slot = "20")]
		public override Type MakeArrayType()
		{
			return null;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A87")]
		[Address(RVA = "0x3565C0", Offset = "0x3559C0", VA = "0x103565C0", Slot = "21")]
		public override Type MakeArrayType(int rank)
		{
			return null;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0x3578D0", Offset = "0x356CD0", VA = "0x103578D0")]
		private Type make_byref_type()
		{
			return null;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x356630", Offset = "0x355A30", VA = "0x10356630", Slot = "19")]
		public override Type MakeByRefType()
		{
			return null;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A8A")]
		[Address(RVA = "0x356AD0", Offset = "0x355ED0", VA = "0x10356AD0")]
		private static Type MakePointerType(Type type)
		{
			return null;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A8B")]
		[Address(RVA = "0x356A80", Offset = "0x355E80", VA = "0x10356A80", Slot = "18")]
		public override Type MakePointerType()
		{
			return null;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00009600 File Offset: 0x00007800
		[Token(Token = "0x170000D8")]
		public override bool ContainsGenericParameters
		{
			[Token(Token = "0x6000A8C")]
			[Address(RVA = "0x3573A0", Offset = "0x3567A0", VA = "0x103573A0", Slot = "84")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x352570", Offset = "0x351970", VA = "0x10352570", Slot = "85")]
		public override Type[] GetGenericParameterConstraints()
		{
			return null;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x34F170", Offset = "0x34E570", VA = "0x1034F170")]
		internal static object CreateInstanceForAnotherGenericParameter(Type genericType, RuntimeType genericArgument)
		{
			return null;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x3566A0", Offset = "0x355AA0", VA = "0x103566A0")]
		private static Type MakeGenericType(Type gt, Type[] types)
		{
			return null;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00009618 File Offset: 0x00007818
		[Token(Token = "0x6000A90")]
		[Address(RVA = "0x353210", Offset = "0x352610", VA = "0x10353210")]
		internal IntPtr GetMethodsByName_native(IntPtr namePtr, BindingFlags bindingAttr, bool ignoreCase)
		{
			return 0;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A91")]
		[Address(RVA = "0x352F80", Offset = "0x352380", VA = "0x10352F80")]
		internal RuntimeMethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, bool ignoreCase, RuntimeType reflectedType)
		{
			return null;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00009630 File Offset: 0x00007830
		[Token(Token = "0x6000A92")]
		[Address(RVA = "0x353CE0", Offset = "0x3530E0", VA = "0x10353CE0")]
		private IntPtr GetPropertiesByName_native(IntPtr name, BindingFlags bindingAttr, bool icase)
		{
			return 0;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00009648 File Offset: 0x00007848
		[Token(Token = "0x6000A93")]
		[Address(RVA = "0x350E90", Offset = "0x350290", VA = "0x10350E90")]
		private IntPtr GetConstructors_native(BindingFlags bindingAttr)
		{
			return 0;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0x350C30", Offset = "0x350030", VA = "0x10350C30")]
		private RuntimeConstructorInfo[] GetConstructors_internal(BindingFlags bindingAttr, RuntimeType reflectedType)
		{
			return null;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A95")]
		[Address(RVA = "0x353A50", Offset = "0x352E50", VA = "0x10353A50")]
		private RuntimePropertyInfo[] GetPropertiesByName(string name, BindingFlags bindingAttr, bool icase, RuntimeType reflectedType)
		{
			return null;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00009660 File Offset: 0x00007860
		[Token(Token = "0x6000A96")]
		[Address(RVA = "0x3542C0", Offset = "0x3536C0", VA = "0x103542C0", Slot = "22")]
		protected override TypeCode GetTypeCodeImpl()
		{
			return TypeCode.Empty;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00009678 File Offset: 0x00007878
		[Token(Token = "0x6000A97")]
		[Address(RVA = "0x3542B0", Offset = "0x3536B0", VA = "0x103542B0")]
		private static TypeCode GetTypeCodeImplInternal(Type type)
		{
			return TypeCode.Empty;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A98")]
		[Address(RVA = "0x356E50", Offset = "0x356250", VA = "0x10356E50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00009690 File Offset: 0x00007890
		[Token(Token = "0x6000A99")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private bool IsGenericCOMObjectImpl()
		{
			return default(bool);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A9A")]
		[Address(RVA = "0x34F910", Offset = "0x34ED10", VA = "0x1034F910")]
		private static object CreateInstanceInternal(Type type)
		{
			return null;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000D9")]
		public override MethodBase DeclaringMethod
		{
			[Token(Token = "0x6000A9B")]
			[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x357350", Offset = "0x356750", VA = "0x10357350")]
		internal string getFullName(bool full_name, bool assembly_qualified)
		{
			return null;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x3524B0", Offset = "0x3518B0", VA = "0x103524B0")]
		private Type[] GetGenericArgumentsInternal(bool runtimeArray)
		{
			return null;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000096A8 File Offset: 0x000078A8
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x352530", Offset = "0x351930", VA = "0x10352530")]
		private GenericParameterAttributes GetGenericParameterAttributes()
		{
			return GenericParameterAttributes.None;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000096C0 File Offset: 0x000078C0
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x352640", Offset = "0x351A40", VA = "0x10352640")]
		private int GetGenericParameterPosition()
		{
			return 0;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x000096D8 File Offset: 0x000078D8
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x351CE0", Offset = "0x3510E0", VA = "0x10351CE0")]
		private IntPtr GetEvents_native(IntPtr name, BindingFlags bindingAttr)
		{
			return 0;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000096F0 File Offset: 0x000078F0
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x352430", Offset = "0x351830", VA = "0x10352430")]
		private IntPtr GetFields_native(IntPtr name, BindingFlags bindingAttr)
		{
			return 0;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AA2")]
		[Address(RVA = "0x352140", Offset = "0x351540", VA = "0x10352140")]
		private RuntimeFieldInfo[] GetFields_internal(string name, BindingFlags bindingAttr, RuntimeType reflectedType)
		{
			return null;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AA3")]
		[Address(RVA = "0x351A50", Offset = "0x350E50", VA = "0x10351A50")]
		private RuntimeEventInfo[] GetEvents_internal(string name, BindingFlags bindingAttr, RuntimeType reflectedType)
		{
			return null;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AA4")]
		[Address(RVA = "0x3527A0", Offset = "0x351BA0", VA = "0x103527A0", Slot = "47")]
		public override Type[] GetInterfaces()
		{
			return null;
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00009708 File Offset: 0x00007908
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x3539C0", Offset = "0x352DC0", VA = "0x103539C0")]
		private IntPtr GetNestedTypes_native(IntPtr name, BindingFlags bindingAttr)
		{
			return 0;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x3536C0", Offset = "0x352AC0", VA = "0x103536C0")]
		private RuntimeType[] GetNestedTypes_internal(string displayName, BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000DA")]
		public override string AssemblyQualifiedName
		{
			[Token(Token = "0x6000AA7")]
			[Address(RVA = "0x357370", Offset = "0x356770", VA = "0x10357370", Slot = "28")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000DB")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6000AA8")]
			[Address(RVA = "0x3574B0", Offset = "0x3568B0", VA = "0x103574B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000DC")]
		public override string Name
		{
			[Token(Token = "0x6000AA9")]
			[Address(RVA = "0x357840", Offset = "0x356C40", VA = "0x10357840", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000DD")]
		public override string Namespace
		{
			[Token(Token = "0x6000AAA")]
			[Address(RVA = "0x357850", Offset = "0x356C50", VA = "0x10357850", Slot = "27")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00009720 File Offset: 0x00007920
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x3526D0", Offset = "0x351AD0", VA = "0x103526D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000DE")]
		public override string FullName
		{
			[Token(Token = "0x6000AAC")]
			[Address(RVA = "0x3574C0", Offset = "0x3568C0", VA = "0x103574C0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00009738 File Offset: 0x00007938
		[Token(Token = "0x170000DF")]
		public override bool IsSZArray
		{
			[Token(Token = "0x6000AAD")]
			[Address(RVA = "0x357780", Offset = "0x356B80", VA = "0x10357780", Slot = "120")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x3570D0", Offset = "0x3564D0", VA = "0x103570D0")]
		static RuntimeType()
		{
		}

		// Token: 0x0400047B RID: 1147
		[Token(Token = "0x400047B")]
		internal static readonly RuntimeType ValueType;

		// Token: 0x0400047C RID: 1148
		[Token(Token = "0x400047C")]
		internal static readonly RuntimeType EnumType;

		// Token: 0x0400047D RID: 1149
		[Token(Token = "0x400047D")]
		private static readonly RuntimeType ObjectType;

		// Token: 0x0400047E RID: 1150
		[Token(Token = "0x400047E")]
		private static readonly RuntimeType StringType;

		// Token: 0x0400047F RID: 1151
		[Token(Token = "0x400047F")]
		private static readonly RuntimeType DelegateType;

		// Token: 0x04000480 RID: 1152
		[Token(Token = "0x4000480")]
		private static Type[] s_SICtorParamTypes;

		// Token: 0x04000481 RID: 1153
		[Token(Token = "0x4000481")]
		private const BindingFlags MemberBindingMask = (BindingFlags)255;

		// Token: 0x04000482 RID: 1154
		[Token(Token = "0x4000482")]
		private const BindingFlags InvocationMask = BindingFlags.InvokeMethod | BindingFlags.CreateInstance | BindingFlags.GetField | BindingFlags.SetField | BindingFlags.GetProperty | BindingFlags.SetProperty | BindingFlags.PutDispProperty | BindingFlags.PutRefDispProperty;

		// Token: 0x04000483 RID: 1155
		[Token(Token = "0x4000483")]
		private const BindingFlags BinderNonCreateInstance = BindingFlags.InvokeMethod | BindingFlags.GetField | BindingFlags.SetField | BindingFlags.GetProperty | BindingFlags.SetProperty;

		// Token: 0x04000484 RID: 1156
		[Token(Token = "0x4000484")]
		private const BindingFlags BinderGetSetProperty = BindingFlags.GetProperty | BindingFlags.SetProperty;

		// Token: 0x04000485 RID: 1157
		[Token(Token = "0x4000485")]
		private const BindingFlags BinderSetInvokeProperty = BindingFlags.InvokeMethod | BindingFlags.SetProperty;

		// Token: 0x04000486 RID: 1158
		[Token(Token = "0x4000486")]
		private const BindingFlags BinderGetSetField = BindingFlags.GetField | BindingFlags.SetField;

		// Token: 0x04000487 RID: 1159
		[Token(Token = "0x4000487")]
		private const BindingFlags BinderSetInvokeField = BindingFlags.InvokeMethod | BindingFlags.SetField;

		// Token: 0x04000488 RID: 1160
		[Token(Token = "0x4000488")]
		private const BindingFlags BinderNonFieldGetSet = (BindingFlags)16773888;

		// Token: 0x04000489 RID: 1161
		[Token(Token = "0x4000489")]
		private const BindingFlags ClassicBindingMask = BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.SetProperty | BindingFlags.PutDispProperty | BindingFlags.PutRefDispProperty;

		// Token: 0x0400048A RID: 1162
		[Token(Token = "0x400048A")]
		private static RuntimeType s_typedRef;

		// Token: 0x0400048B RID: 1163
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400048B")]
		[NonSerialized]
		private MonoTypeInfo type_info;

		// Token: 0x0400048C RID: 1164
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400048C")]
		internal object GenericCache;

		// Token: 0x0400048D RID: 1165
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400048D")]
		private RuntimeConstructorInfo m_serializationCtor;

		// Token: 0x02000129 RID: 297
		[Token(Token = "0x2000129")]
		internal enum MemberListType
		{
			// Token: 0x0400048F RID: 1167
			[Token(Token = "0x400048F")]
			All,
			// Token: 0x04000490 RID: 1168
			[Token(Token = "0x4000490")]
			CaseSensitive,
			// Token: 0x04000491 RID: 1169
			[Token(Token = "0x4000491")]
			CaseInsensitive,
			// Token: 0x04000492 RID: 1170
			[Token(Token = "0x4000492")]
			HandleToInfo
		}

		// Token: 0x0200012A RID: 298
		[Token(Token = "0x200012A")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		private struct ListBuilder<T> where T : class
		{
			// Token: 0x06000AAF RID: 2735 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AAF")]
			[Address(RVA = "0xB42430", Offset = "0xB41830", VA = "0x10B42430")]
			public ListBuilder(int capacity)
			{
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170000E0")]
			public T Item
			{
				[Token(Token = "0x6000AB0")]
				[Address(RVA = "0xB42460", Offset = "0xB41860", VA = "0x10B42460")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000AB1 RID: 2737 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000AB1")]
			[Address(RVA = "0xB42280", Offset = "0xB41680", VA = "0x10B42280")]
			public T[] ToArray()
			{
				return null;
			}

			// Token: 0x06000AB2 RID: 2738 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AB2")]
			[Address(RVA = "0xB42200", Offset = "0xB41600", VA = "0x10B42200")]
			public void CopyTo(object[] array, int index)
			{
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00009750 File Offset: 0x00007950
			[Token(Token = "0x170000E1")]
			public int Count
			{
				[Token(Token = "0x6000AB3")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000AB4 RID: 2740 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AB4")]
			[Address(RVA = "0xB420D0", Offset = "0xB414D0", VA = "0x10B420D0")]
			public void Add(T item)
			{
			}

			// Token: 0x04000493 RID: 1171
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000493")]
			private T[] _items;

			// Token: 0x04000494 RID: 1172
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000494")]
			private T _item;

			// Token: 0x04000495 RID: 1173
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000495")]
			private int _count;

			// Token: 0x04000496 RID: 1174
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000496")]
			private int _capacity;
		}
	}
}
