using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000254 RID: 596
	[Token(Token = "0x2000254")]
	[Serializable]
	[StructLayout(0)]
	internal class MonoProperty : RuntimePropertyInfo
	{
		// Token: 0x060014B5 RID: 5301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014B5")]
		[Address(RVA = "0xB05E90", Offset = "0xB05290", VA = "0x10B05E90")]
		private void CachePropertyInfo(PInfo flags)
		{
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0000F090 File Offset: 0x0000D290
		[Token(Token = "0x17000248")]
		public override PropertyAttributes Attributes
		{
			[Token(Token = "0x60014B6")]
			[Address(RVA = "0xB06C20", Offset = "0xB06020", VA = "0x10B06C20", Slot = "17")]
			get
			{
				return PropertyAttributes.None;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0000F0A8 File Offset: 0x0000D2A8
		[Token(Token = "0x17000249")]
		public override bool CanRead
		{
			[Token(Token = "0x60014B7")]
			[Address(RVA = "0xB06C50", Offset = "0xB06050", VA = "0x10B06C50", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
		[Token(Token = "0x1700024A")]
		public override bool CanWrite
		{
			[Token(Token = "0x60014B8")]
			[Address(RVA = "0xB06CA0", Offset = "0xB060A0", VA = "0x10B06CA0", Slot = "19")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700024B")]
		public override Type PropertyType
		{
			[Token(Token = "0x60014B9")]
			[Address(RVA = "0xB06D50", Offset = "0xB06150", VA = "0x10B06D50", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700024C")]
		public override Type ReflectedType
		{
			[Token(Token = "0x60014BA")]
			[Address(RVA = "0xB06E20", Offset = "0xB06220", VA = "0x10B06E20", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700024D")]
		public override Type DeclaringType
		{
			[Token(Token = "0x60014BB")]
			[Address(RVA = "0xB06CF0", Offset = "0xB060F0", VA = "0x10B06CF0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700024E")]
		public override string Name
		{
			[Token(Token = "0x60014BC")]
			[Address(RVA = "0xB06D20", Offset = "0xB06120", VA = "0x10B06D20", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014BD")]
		[Address(RVA = "0xB061B0", Offset = "0xB055B0", VA = "0x10B061B0", Slot = "21")]
		public override MethodInfo[] GetAccessors(bool nonPublic)
		{
			return null;
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014BE")]
		[Address(RVA = "0xB06440", Offset = "0xB05840", VA = "0x10B06440", Slot = "23")]
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			return null;
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014BF")]
		[Address(RVA = "0xB064C0", Offset = "0xB058C0", VA = "0x10B064C0", Slot = "24")]
		public override ParameterInfo[] GetIndexParameters()
		{
			return null;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C0")]
		[Address(RVA = "0xB067F0", Offset = "0xB05BF0", VA = "0x10B067F0", Slot = "26")]
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			return null;
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C1")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0", Slot = "33")]
		public override object GetConstantValue()
		{
			return null;
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C2")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0", Slot = "34")]
		public override object GetRawConstantValue()
		{
			return null;
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
		[Token(Token = "0x60014C3")]
		[Address(RVA = "0xB06A00", Offset = "0xB05E00", VA = "0x10B06A00", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C4")]
		[Address(RVA = "0xB063E0", Offset = "0xB057E0", VA = "0x10B063E0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C5")]
		[Address(RVA = "0xB06380", Offset = "0xB05780", VA = "0x10B06380", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C6")]
		[Address(RVA = "0x5A2360", Offset = "0x5A1760", VA = "0x105A2360")]
		private static object GetterAdapterFrame<T, R>(MonoProperty.Getter<T, R> getter, object obj)
		{
			return null;
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C7")]
		[Address(RVA = "0x5A23D0", Offset = "0x5A17D0", VA = "0x105A23D0")]
		private static object StaticGetterAdapterFrame<R>(MonoProperty.StaticGetter<R> getter, object obj)
		{
			return null;
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C8")]
		[Address(RVA = "0xB05EC0", Offset = "0xB052C0", VA = "0x10B05EC0")]
		private static MonoProperty.GetterAdapter CreateGetterDelegate(MethodInfo method)
		{
			return null;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014C9")]
		[Address(RVA = "0x695F10", Offset = "0x695310", VA = "0x10695F10", Slot = "27")]
		public override object GetValue(object obj, object[] index)
		{
			return null;
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014CA")]
		[Address(RVA = "0xB06870", Offset = "0xB05C70", VA = "0x10B06870", Slot = "28")]
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014CB")]
		[Address(RVA = "0xB06A60", Offset = "0xB05E60", VA = "0x10B06A60", Slot = "30")]
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014CC")]
		[Address(RVA = "0xB06730", Offset = "0xB05B30", VA = "0x10B06730", Slot = "31")]
		public override Type[] GetOptionalCustomModifiers()
		{
			return null;
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014CD")]
		[Address(RVA = "0xB06790", Offset = "0xB05B90", VA = "0x10B06790", Slot = "32")]
		public override Type[] GetRequiredCustomModifiers()
		{
			return null;
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014CE")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014CF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public MonoProperty()
		{
		}

		// Token: 0x04000B44 RID: 2884
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B44")]
		internal IntPtr klass;

		// Token: 0x04000B45 RID: 2885
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B45")]
		internal IntPtr prop;

		// Token: 0x04000B46 RID: 2886
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B46")]
		private MonoPropertyInfo info;

		// Token: 0x04000B47 RID: 2887
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B47")]
		private PInfo cached;

		// Token: 0x04000B48 RID: 2888
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000B48")]
		private MonoProperty.GetterAdapter cached_getter;

		// Token: 0x02000255 RID: 597
		// (Invoke) Token: 0x060014D1 RID: 5329
		[Token(Token = "0x2000255")]
		private delegate object GetterAdapter(object _this);

		// Token: 0x02000256 RID: 598
		// (Invoke) Token: 0x060014D5 RID: 5333
		[Token(Token = "0x2000256")]
		private delegate R Getter<T, R>(T _this);

		// Token: 0x02000257 RID: 599
		// (Invoke) Token: 0x060014D9 RID: 5337
		[Token(Token = "0x2000257")]
		private delegate R StaticGetter<R>();
	}
}
