using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Reflection;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x02000101 RID: 257
	[Token(Token = "0x2000101")]
	internal sealed class ReflectPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000599")]
		[Address(RVA = "0x7AE830", Offset = "0x7ADC30", VA = "0x107AE830")]
		public ReflectPropertyDescriptor(Type componentClass, string name, Type type, Attribute[] attributes)
		{
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600059A")]
		[Address(RVA = "0x7AE740", Offset = "0x7ADB40", VA = "0x107AE740")]
		public ReflectPropertyDescriptor(Type componentClass, string name, Type type, PropertyInfo propInfo, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs)
		{
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600059B")]
		[Address(RVA = "0x7AEA20", Offset = "0x7ADE20", VA = "0x107AEA20")]
		public ReflectPropertyDescriptor(Type componentClass, string name, Type type, Type receiverType, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs)
		{
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E3")]
		public override Type ComponentType
		{
			[Token(Token = "0x600059C")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E4")]
		private object DefaultValue
		{
			[Token(Token = "0x600059D")]
			[Address(RVA = "0x7AEAA0", Offset = "0x7ADEA0", VA = "0x107AEAA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E5")]
		private MethodInfo GetMethodValue
		{
			[Token(Token = "0x600059E")]
			[Address(RVA = "0x7AED20", Offset = "0x7AE120", VA = "0x107AED20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00004428 File Offset: 0x00002628
		[Token(Token = "0x170000E6")]
		private bool IsExtender
		{
			[Token(Token = "0x600059F")]
			[Address(RVA = "0x7AF080", Offset = "0x7AE480", VA = "0x107AF080")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x170000E7")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x60005A0")]
			[Address(RVA = "0x7AF0E0", Offset = "0x7AE4E0", VA = "0x107AF0E0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E8")]
		public override Type PropertyType
		{
			[Token(Token = "0x60005A1")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E9")]
		private MethodInfo SetMethodValue
		{
			[Token(Token = "0x60005A2")]
			[Address(RVA = "0x7AF1B0", Offset = "0x7AE5B0", VA = "0x107AF1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EA")]
		private MethodInfo ShouldSerializeMethodValue
		{
			[Token(Token = "0x60005A3")]
			[Address(RVA = "0x7AF6A0", Offset = "0x7AEAA0", VA = "0x107AF6A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
		internal Type ExtenderGetReceiverType()
		{
			return null;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x7AC990", Offset = "0x7ABD90", VA = "0x107AC990")]
		internal Type ExtenderGetType(IExtenderProvider provider)
		{
			return null;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A6")]
		[Address(RVA = "0x7AC9B0", Offset = "0x7ABDB0", VA = "0x107AC9B0")]
		internal object ExtenderGetValue(IExtenderProvider provider, object component)
		{
			return null;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x7ACAA0", Offset = "0x7ABEA0", VA = "0x107ACAA0")]
		internal void ExtenderSetValue(IExtenderProvider provider, object component, object value, PropertyDescriptor notifyDesc)
		{
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00004458 File Offset: 0x00002658
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x7ACDC0", Offset = "0x7AC1C0", VA = "0x107ACDC0")]
		internal bool ExtenderShouldSerializeValue(IExtenderProvider provider, object component)
		{
			return default(bool);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x7AD1D0", Offset = "0x7AC5D0", VA = "0x107AD1D0", Slot = "11")]
		protected override void FillAttributes(IList attributes)
		{
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x7ADA80", Offset = "0x7ACE80", VA = "0x107ADA80", Slot = "17")]
		public override object GetValue(object component)
		{
			return null;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x7ADD70", Offset = "0x7AD170", VA = "0x107ADD70", Slot = "18")]
		protected override void OnValueChanged(object component, EventArgs e)
		{
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0x7ADE50", Offset = "0x7AD250", VA = "0x107ADE50", Slot = "19")]
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00004470 File Offset: 0x00002670
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0x7AE220", Offset = "0x7AD620", VA = "0x107AE220", Slot = "20")]
		public override bool ShouldSerializeValue(object component)
		{
			return default(bool);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0x7AE540", Offset = "0x7AD940", VA = "0x107AE540")]
		static ReflectPropertyDescriptor()
		{
		}

		// Token: 0x040003BB RID: 955
		[Token(Token = "0x40003BB")]
		private static readonly Type[] argsNone;

		// Token: 0x040003BC RID: 956
		[Token(Token = "0x40003BC")]
		private static readonly object noValue;

		// Token: 0x040003BD RID: 957
		[Token(Token = "0x40003BD")]
		private static TraceSwitch PropDescCreateSwitch;

		// Token: 0x040003BE RID: 958
		[Token(Token = "0x40003BE")]
		private static TraceSwitch PropDescUsageSwitch;

		// Token: 0x040003BF RID: 959
		[Token(Token = "0x40003BF")]
		private static readonly int BitDefaultValueQueried;

		// Token: 0x040003C0 RID: 960
		[Token(Token = "0x40003C0")]
		private static readonly int BitGetQueried;

		// Token: 0x040003C1 RID: 961
		[Token(Token = "0x40003C1")]
		private static readonly int BitSetQueried;

		// Token: 0x040003C2 RID: 962
		[Token(Token = "0x40003C2")]
		private static readonly int BitShouldSerializeQueried;

		// Token: 0x040003C3 RID: 963
		[Token(Token = "0x40003C3")]
		private static readonly int BitResetQueried;

		// Token: 0x040003C4 RID: 964
		[Token(Token = "0x40003C4")]
		private static readonly int BitChangedQueried;

		// Token: 0x040003C5 RID: 965
		[Token(Token = "0x40003C5")]
		private static readonly int BitIPropChangedQueried;

		// Token: 0x040003C6 RID: 966
		[Token(Token = "0x40003C6")]
		private static readonly int BitReadOnlyChecked;

		// Token: 0x040003C7 RID: 967
		[Token(Token = "0x40003C7")]
		private static readonly int BitAmbientValueQueried;

		// Token: 0x040003C8 RID: 968
		[Token(Token = "0x40003C8")]
		private static readonly int BitSetOnDemand;

		// Token: 0x040003C9 RID: 969
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40003C9")]
		private BitVector32 state;

		// Token: 0x040003CA RID: 970
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40003CA")]
		private Type componentClass;

		// Token: 0x040003CB RID: 971
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40003CB")]
		private Type type;

		// Token: 0x040003CC RID: 972
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40003CC")]
		private object defaultValue;

		// Token: 0x040003CD RID: 973
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40003CD")]
		private PropertyInfo propInfo;

		// Token: 0x040003CE RID: 974
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40003CE")]
		private MethodInfo getMethod;

		// Token: 0x040003CF RID: 975
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40003CF")]
		private MethodInfo setMethod;

		// Token: 0x040003D0 RID: 976
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40003D0")]
		private MethodInfo shouldSerializeMethod;

		// Token: 0x040003D1 RID: 977
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40003D1")]
		private EventDescriptor realChangedEvent;

		// Token: 0x040003D2 RID: 978
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40003D2")]
		private Type receiverType;
	}
}
