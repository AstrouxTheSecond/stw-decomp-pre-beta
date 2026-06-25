using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x0200024C RID: 588
	[Token(Token = "0x200024C")]
	[Serializable]
	[StructLayout(0)]
	internal class MonoCMethod : RuntimeConstructorInfo
	{
		// Token: 0x0600147E RID: 5246 RVA: 0x0000EF40 File Offset: 0x0000D140
		[Token(Token = "0x600147E")]
		[Address(RVA = "0xB03BF0", Offset = "0xB02FF0", VA = "0x10B03BF0", Slot = "19")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600147F")]
		[Address(RVA = "0xB03C40", Offset = "0xB03040", VA = "0x10B03C40", Slot = "18")]
		public override ParameterInfo[] GetParameters()
		{
			return null;
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001480")]
		[Address(RVA = "0xB03C40", Offset = "0xB03040", VA = "0x10B03C40", Slot = "39")]
		internal override ParameterInfo[] GetParametersInternal()
		{
			return null;
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0000EF58 File Offset: 0x0000D158
		[Token(Token = "0x6001481")]
		[Address(RVA = "0xB03C20", Offset = "0xB03020", VA = "0x10B03C20", Slot = "40")]
		internal override int GetParametersCount()
		{
			return 0;
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001482")]
		[Address(RVA = "0xB03C60", Offset = "0xB03060", VA = "0x10B03C60")]
		internal object InternalInvoke(object obj, object[] parameters, out Exception exc)
		{
			return null;
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001483")]
		[Address(RVA = "0xB03DF0", Offset = "0xB031F0", VA = "0x10B03DF0", Slot = "22")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001484")]
		[Address(RVA = "0xB039B0", Offset = "0xB02DB0", VA = "0x10B039B0")]
		private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001485")]
		[Address(RVA = "0xB03C80", Offset = "0xB03080", VA = "0x10B03C80")]
		public object InternalInvoke(object obj, object[] parameters)
		{
			return null;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001486")]
		[Address(RVA = "0xB03DD0", Offset = "0xB031D0", VA = "0x10B03DD0", Slot = "41")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x0000EF70 File Offset: 0x0000D170
		[Token(Token = "0x17000239")]
		public override RuntimeMethodHandle MethodHandle
		{
			[Token(Token = "0x6001487")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "20")]
			get
			{
				return default(RuntimeMethodHandle);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x0000EF88 File Offset: 0x0000D188
		[Token(Token = "0x1700023A")]
		public override MethodAttributes Attributes
		{
			[Token(Token = "0x6001488")]
			[Address(RVA = "0xB04080", Offset = "0xB03480", VA = "0x10B04080", Slot = "21")]
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0000EFA0 File Offset: 0x0000D1A0
		[Token(Token = "0x1700023B")]
		public override CallingConventions CallingConvention
		{
			[Token(Token = "0x6001489")]
			[Address(RVA = "0xB040A0", Offset = "0xB034A0", VA = "0x10B040A0", Slot = "23")]
			get
			{
				return (CallingConventions)0;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x0000EFB8 File Offset: 0x0000D1B8
		[Token(Token = "0x1700023C")]
		public override bool ContainsGenericParameters
		{
			[Token(Token = "0x600148A")]
			[Address(RVA = "0xB040D0", Offset = "0xB034D0", VA = "0x10B040D0", Slot = "26")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700023D")]
		public override Type ReflectedType
		{
			[Token(Token = "0x600148B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700023E")]
		public override Type DeclaringType
		{
			[Token(Token = "0x600148C")]
			[Address(RVA = "0xB04110", Offset = "0xB03510", VA = "0x10B04110", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700023F")]
		public override string Name
		{
			[Token(Token = "0x600148D")]
			[Address(RVA = "0xB04140", Offset = "0xB03540", VA = "0x10B04140", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x0000EFD0 File Offset: 0x0000D1D0
		[Token(Token = "0x600148E")]
		[Address(RVA = "0xB03ED0", Offset = "0xB032D0", VA = "0x10B03ED0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600148F")]
		[Address(RVA = "0xB03B80", Offset = "0xB02F80", VA = "0x10B03B80", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001490")]
		[Address(RVA = "0xB03B30", Offset = "0xB02F30", VA = "0x10B03B30", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001491")]
		[Address(RVA = "0xB03BD0", Offset = "0xB02FD0", VA = "0x10B03BD0", Slot = "36")]
		public override MethodBody GetMethodBody()
		{
			return null;
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001492")]
		[Address(RVA = "0xB03F20", Offset = "0xB03320", VA = "0x10B03F20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001493")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0000EFE8 File Offset: 0x0000D1E8
		[Token(Token = "0x6001494")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0")]
		private static int get_core_clr_security_level()
		{
			return 0;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x0000F000 File Offset: 0x0000D200
		[Token(Token = "0x17000240")]
		public override bool IsSecurityCritical
		{
			[Token(Token = "0x6001495")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001496")]
		[Address(RVA = "0xB04070", Offset = "0xB03470", VA = "0x10B04070")]
		public MonoCMethod()
		{
		}

		// Token: 0x04000B34 RID: 2868
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B34")]
		internal IntPtr mhandle;

		// Token: 0x04000B35 RID: 2869
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B35")]
		private string name;

		// Token: 0x04000B36 RID: 2870
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B36")]
		private Type reftype;
	}
}
