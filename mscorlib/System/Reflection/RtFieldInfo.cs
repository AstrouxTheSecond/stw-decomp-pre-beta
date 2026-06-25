using System;
using System.Diagnostics;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000246 RID: 582
	[Token(Token = "0x2000246")]
	internal abstract class RtFieldInfo : RuntimeFieldInfo
	{
		// Token: 0x06001423 RID: 5155 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001423")]
		[Address(RVA = "0x69D6D0", Offset = "0x69CAD0", VA = "0x1069D6D0")]
		internal object UnsafeGetValue(object obj)
		{
			return null;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001424")]
		[Address(RVA = "0x69D440", Offset = "0x69C840", VA = "0x1069D440")]
		internal void CheckConsistency(object target)
		{
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001425")]
		[Address(RVA = "0x69D6F0", Offset = "0x69CAF0", VA = "0x1069D6F0")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		internal void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001426")]
		[Address(RVA = "0x69D5A0", Offset = "0x69C9A0", VA = "0x1069D5A0", Slot = "30")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public override void SetValueDirect(TypedReference obj, object value)
		{
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001427")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected RtFieldInfo()
		{
		}
	}
}
