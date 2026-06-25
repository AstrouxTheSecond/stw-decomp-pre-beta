using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x0200024A RID: 586
	[Token(Token = "0x200024A")]
	[Serializable]
	[StructLayout(0)]
	internal class MonoMethod : RuntimeMethodInfo
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001452")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		internal MonoMethod()
		{
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001453")]
		[Address(RVA = "0xB05860", Offset = "0xB04C60", VA = "0x10B05860")]
		internal static string get_name(MethodBase method)
		{
			return null;
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001454")]
		[Address(RVA = "0xB05840", Offset = "0xB04C40", VA = "0x10B05840")]
		internal static MonoMethod get_base_method(MonoMethod method, bool definition)
		{
			return null;
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001455")]
		[Address(RVA = "0xB04EA0", Offset = "0xB042A0", VA = "0x10B04EA0", Slot = "42")]
		public override MethodInfo GetBaseDefinition()
		{
			return null;
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001456")]
		[Address(RVA = "0xB04EB0", Offset = "0xB042B0", VA = "0x10B04EB0", Slot = "47")]
		internal override MethodInfo GetBaseMethod()
		{
			return null;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700022B")]
		public override Type ReturnType
		{
			[Token(Token = "0x6001457")]
			[Address(RVA = "0xB05810", Offset = "0xB04C10", VA = "0x10B05810", Slot = "41")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0000EE20 File Offset: 0x0000D020
		[Token(Token = "0x6001458")]
		[Address(RVA = "0xB03BF0", Offset = "0xB02FF0", VA = "0x10B03BF0", Slot = "19")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001459")]
		[Address(RVA = "0xB05040", Offset = "0xB04440", VA = "0x10B05040", Slot = "18")]
		public override ParameterInfo[] GetParameters()
		{
			return null;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600145A")]
		[Address(RVA = "0xB03C40", Offset = "0xB03040", VA = "0x10B03C40", Slot = "39")]
		internal override ParameterInfo[] GetParametersInternal()
		{
			return null;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0000EE38 File Offset: 0x0000D038
		[Token(Token = "0x600145B")]
		[Address(RVA = "0xB05020", Offset = "0xB04420", VA = "0x10B05020", Slot = "40")]
		internal override int GetParametersCount()
		{
			return 0;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600145C")]
		[Address(RVA = "0xB05210", Offset = "0xB04610", VA = "0x10B05210")]
		internal object InternalInvoke(object obj, object[] parameters, out Exception exc)
		{
			return null;
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600145D")]
		[Address(RVA = "0xB05230", Offset = "0xB04630", VA = "0x10B05230", Slot = "22")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600145E")]
		[Address(RVA = "0xB04C70", Offset = "0xB04070", VA = "0x10B04C70")]
		internal static void ConvertValues(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr)
		{
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0000EE50 File Offset: 0x0000D050
		[Token(Token = "0x1700022C")]
		public override RuntimeMethodHandle MethodHandle
		{
			[Token(Token = "0x600145F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "20")]
			get
			{
				return default(RuntimeMethodHandle);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0000EE68 File Offset: 0x0000D068
		[Token(Token = "0x1700022D")]
		public override MethodAttributes Attributes
		{
			[Token(Token = "0x6001460")]
			[Address(RVA = "0xB04080", Offset = "0xB03480", VA = "0x10B04080", Slot = "21")]
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0000EE80 File Offset: 0x0000D080
		[Token(Token = "0x1700022E")]
		public override CallingConventions CallingConvention
		{
			[Token(Token = "0x6001461")]
			[Address(RVA = "0xB040A0", Offset = "0xB034A0", VA = "0x10B040A0", Slot = "23")]
			get
			{
				return (CallingConventions)0;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700022F")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6001462")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000230")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6001463")]
			[Address(RVA = "0xB04110", Offset = "0xB03510", VA = "0x10B04110", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000231")]
		public override string Name
		{
			[Token(Token = "0x6001464")]
			[Address(RVA = "0xB04140", Offset = "0xB03540", VA = "0x10B04140", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0000EE98 File Offset: 0x0000D098
		[Token(Token = "0x6001465")]
		[Address(RVA = "0xB05420", Offset = "0xB04820", VA = "0x10B05420", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001466")]
		[Address(RVA = "0xB04EC0", Offset = "0xB042C0", VA = "0x10B04EC0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001467")]
		[Address(RVA = "0xB04F10", Offset = "0xB04310", VA = "0x10B04F10", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001468")]
		[Address(RVA = "0xB05000", Offset = "0xB04400", VA = "0x10B05000")]
		internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName)
		{
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001469")]
		[Address(RVA = "0xB050C0", Offset = "0xB044C0", VA = "0x10B050C0")]
		internal object[] GetPseudoCustomAttributes()
		{
			return null;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600146A")]
		[Address(RVA = "0xB05490", Offset = "0xB04890", VA = "0x10B05490", Slot = "44")]
		public override MethodInfo MakeGenericMethod(params Type[] methodInstantiation)
		{
			return null;
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600146B")]
		[Address(RVA = "0xB05470", Offset = "0xB04870", VA = "0x10B05470")]
		private MethodInfo MakeGenericMethod_impl(Type[] types)
		{
			return null;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600146C")]
		[Address(RVA = "0xB04F60", Offset = "0xB04360", VA = "0x10B04F60", Slot = "24")]
		public override Type[] GetGenericArguments()
		{
			return null;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600146D")]
		[Address(RVA = "0xB04F70", Offset = "0xB04370", VA = "0x10B04F70")]
		private MethodInfo GetGenericMethodDefinition_impl()
		{
			return null;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600146E")]
		[Address(RVA = "0xB04F80", Offset = "0xB04380", VA = "0x10B04F80", Slot = "43")]
		public override MethodInfo GetGenericMethodDefinition()
		{
			return null;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x0000EEB0 File Offset: 0x0000D0B0
		[Token(Token = "0x17000232")]
		public override bool IsGenericMethodDefinition
		{
			[Token(Token = "0x600146F")]
			[Address(RVA = "0xB057F0", Offset = "0xB04BF0", VA = "0x10B057F0", Slot = "25")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0000EEC8 File Offset: 0x0000D0C8
		[Token(Token = "0x17000233")]
		public override bool IsGenericMethod
		{
			[Token(Token = "0x6001470")]
			[Address(RVA = "0xB05800", Offset = "0xB04C00", VA = "0x10B05800", Slot = "27")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		[Token(Token = "0x17000234")]
		public override bool ContainsGenericParameters
		{
			[Token(Token = "0x6001471")]
			[Address(RVA = "0xB05720", Offset = "0xB04B20", VA = "0x10B05720", Slot = "26")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001472")]
		[Address(RVA = "0xB03BD0", Offset = "0xB02FD0", VA = "0x10B03BD0", Slot = "36")]
		public override MethodBody GetMethodBody()
		{
			return null;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001473")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0000EEF8 File Offset: 0x0000D0F8
		[Token(Token = "0x6001474")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0")]
		private static int get_core_clr_security_level()
		{
			return 0;
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x0000EF10 File Offset: 0x0000D110
		[Token(Token = "0x17000235")]
		public override bool IsSecurityCritical
		{
			[Token(Token = "0x6001475")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000B31 RID: 2865
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B31")]
		internal IntPtr mhandle;

		// Token: 0x04000B32 RID: 2866
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B32")]
		private string name;

		// Token: 0x04000B33 RID: 2867
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B33")]
		private Type reftype;
	}
}
