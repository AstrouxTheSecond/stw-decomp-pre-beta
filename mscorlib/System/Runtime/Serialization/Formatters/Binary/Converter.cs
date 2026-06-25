using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042E RID: 1070
	[Token(Token = "0x200042E")]
	internal sealed class Converter
	{
		// Token: 0x0600222A RID: 8746 RVA: 0x000146E8 File Offset: 0x000128E8
		[Token(Token = "0x600222A")]
		[Address(RVA = "0x661F90", Offset = "0x661390", VA = "0x10661F90")]
		internal static InternalPrimitiveTypeE ToCode(Type type)
		{
			return InternalPrimitiveTypeE.Invalid;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00014700 File Offset: 0x00012900
		[Token(Token = "0x600222B")]
		[Address(RVA = "0x661E80", Offset = "0x661280", VA = "0x10661E80")]
		internal static bool IsWriteAsByteArray(InternalPrimitiveTypeE code)
		{
			return default(bool);
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x00014718 File Offset: 0x00012918
		[Token(Token = "0x600222C")]
		[Address(RVA = "0x6624C0", Offset = "0x6618C0", VA = "0x106624C0")]
		internal static int TypeLength(InternalPrimitiveTypeE code)
		{
			return 0;
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600222D")]
		[Address(RVA = "0x661EC0", Offset = "0x6612C0", VA = "0x10661EC0")]
		internal static Type ToArrayType(InternalPrimitiveTypeE code)
		{
			return null;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600222E")]
		[Address(RVA = "0x660F20", Offset = "0x660320", VA = "0x10660F20")]
		private static void InitTypeA()
		{
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600222F")]
		[Address(RVA = "0x660740", Offset = "0x65FB40", VA = "0x10660740")]
		private static void InitArrayTypeA()
		{
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002230")]
		[Address(RVA = "0x6623F0", Offset = "0x6617F0", VA = "0x106623F0")]
		internal static Type ToType(InternalPrimitiveTypeE code)
		{
			return null;
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002231")]
		[Address(RVA = "0x660410", Offset = "0x65F810", VA = "0x10660410")]
		internal static Array CreatePrimitiveArray(InternalPrimitiveTypeE code, int length)
		{
			return null;
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x00014730 File Offset: 0x00012930
		[Token(Token = "0x6002232")]
		[Address(RVA = "0x661BA0", Offset = "0x660FA0", VA = "0x10661BA0")]
		internal static bool IsPrimitiveArray(Type type, out object typeInformation)
		{
			return default(bool);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002233")]
		[Address(RVA = "0x661680", Offset = "0x660A80", VA = "0x10661680")]
		private static void InitValueA()
		{
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002234")]
		[Address(RVA = "0x662180", Offset = "0x661580", VA = "0x10662180")]
		internal static string ToComType(InternalPrimitiveTypeE code)
		{
			return null;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002235")]
		[Address(RVA = "0x661430", Offset = "0x660830", VA = "0x10661430")]
		private static void InitTypeCodeA()
		{
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x00014748 File Offset: 0x00012948
		[Token(Token = "0x6002236")]
		[Address(RVA = "0x662320", Offset = "0x661720", VA = "0x10662320")]
		internal static TypeCode ToTypeCode(InternalPrimitiveTypeE code)
		{
			return TypeCode.Empty;
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002237")]
		[Address(RVA = "0x660C80", Offset = "0x660080", VA = "0x10660C80")]
		private static void InitCodeA()
		{
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x00014760 File Offset: 0x00012960
		[Token(Token = "0x6002238")]
		[Address(RVA = "0x662250", Offset = "0x661650", VA = "0x10662250")]
		internal static InternalPrimitiveTypeE ToPrimitiveTypeEnum(TypeCode typeCode)
		{
			return InternalPrimitiveTypeE.Invalid;
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002239")]
		[Address(RVA = "0x6605D0", Offset = "0x65F9D0", VA = "0x106605D0")]
		internal static object FromString(string value, InternalPrimitiveTypeE code)
		{
			return null;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600223A")]
		[Address(RVA = "0x662540", Offset = "0x661940", VA = "0x10662540")]
		static Converter()
		{
		}

		// Token: 0x0400135C RID: 4956
		[Token(Token = "0x400135C")]
		private static int primitiveTypeEnumLength;

		// Token: 0x0400135D RID: 4957
		[Token(Token = "0x400135D")]
		private static Type[] typeA;

		// Token: 0x0400135E RID: 4958
		[Token(Token = "0x400135E")]
		private static Type[] arrayTypeA;

		// Token: 0x0400135F RID: 4959
		[Token(Token = "0x400135F")]
		private static string[] valueA;

		// Token: 0x04001360 RID: 4960
		[Token(Token = "0x4001360")]
		private static TypeCode[] typeCodeA;

		// Token: 0x04001361 RID: 4961
		[Token(Token = "0x4001361")]
		private static InternalPrimitiveTypeE[] codeA;

		// Token: 0x04001362 RID: 4962
		[Token(Token = "0x4001362")]
		internal static Type typeofISerializable;

		// Token: 0x04001363 RID: 4963
		[Token(Token = "0x4001363")]
		internal static Type typeofString;

		// Token: 0x04001364 RID: 4964
		[Token(Token = "0x4001364")]
		internal static Type typeofConverter;

		// Token: 0x04001365 RID: 4965
		[Token(Token = "0x4001365")]
		internal static Type typeofBoolean;

		// Token: 0x04001366 RID: 4966
		[Token(Token = "0x4001366")]
		internal static Type typeofByte;

		// Token: 0x04001367 RID: 4967
		[Token(Token = "0x4001367")]
		internal static Type typeofChar;

		// Token: 0x04001368 RID: 4968
		[Token(Token = "0x4001368")]
		internal static Type typeofDecimal;

		// Token: 0x04001369 RID: 4969
		[Token(Token = "0x4001369")]
		internal static Type typeofDouble;

		// Token: 0x0400136A RID: 4970
		[Token(Token = "0x400136A")]
		internal static Type typeofInt16;

		// Token: 0x0400136B RID: 4971
		[Token(Token = "0x400136B")]
		internal static Type typeofInt32;

		// Token: 0x0400136C RID: 4972
		[Token(Token = "0x400136C")]
		internal static Type typeofInt64;

		// Token: 0x0400136D RID: 4973
		[Token(Token = "0x400136D")]
		internal static Type typeofSByte;

		// Token: 0x0400136E RID: 4974
		[Token(Token = "0x400136E")]
		internal static Type typeofSingle;

		// Token: 0x0400136F RID: 4975
		[Token(Token = "0x400136F")]
		internal static Type typeofTimeSpan;

		// Token: 0x04001370 RID: 4976
		[Token(Token = "0x4001370")]
		internal static Type typeofDateTime;

		// Token: 0x04001371 RID: 4977
		[Token(Token = "0x4001371")]
		internal static Type typeofUInt16;

		// Token: 0x04001372 RID: 4978
		[Token(Token = "0x4001372")]
		internal static Type typeofUInt32;

		// Token: 0x04001373 RID: 4979
		[Token(Token = "0x4001373")]
		internal static Type typeofUInt64;

		// Token: 0x04001374 RID: 4980
		[Token(Token = "0x4001374")]
		internal static Type typeofObject;

		// Token: 0x04001375 RID: 4981
		[Token(Token = "0x4001375")]
		internal static Type typeofSystemVoid;

		// Token: 0x04001376 RID: 4982
		[Token(Token = "0x4001376")]
		internal static Assembly urtAssembly;

		// Token: 0x04001377 RID: 4983
		[Token(Token = "0x4001377")]
		internal static string urtAssemblyString;

		// Token: 0x04001378 RID: 4984
		[Token(Token = "0x4001378")]
		internal static Type typeofTypeArray;

		// Token: 0x04001379 RID: 4985
		[Token(Token = "0x4001379")]
		internal static Type typeofObjectArray;

		// Token: 0x0400137A RID: 4986
		[Token(Token = "0x400137A")]
		internal static Type typeofStringArray;

		// Token: 0x0400137B RID: 4987
		[Token(Token = "0x400137B")]
		internal static Type typeofBooleanArray;

		// Token: 0x0400137C RID: 4988
		[Token(Token = "0x400137C")]
		internal static Type typeofByteArray;

		// Token: 0x0400137D RID: 4989
		[Token(Token = "0x400137D")]
		internal static Type typeofCharArray;

		// Token: 0x0400137E RID: 4990
		[Token(Token = "0x400137E")]
		internal static Type typeofDecimalArray;

		// Token: 0x0400137F RID: 4991
		[Token(Token = "0x400137F")]
		internal static Type typeofDoubleArray;

		// Token: 0x04001380 RID: 4992
		[Token(Token = "0x4001380")]
		internal static Type typeofInt16Array;

		// Token: 0x04001381 RID: 4993
		[Token(Token = "0x4001381")]
		internal static Type typeofInt32Array;

		// Token: 0x04001382 RID: 4994
		[Token(Token = "0x4001382")]
		internal static Type typeofInt64Array;

		// Token: 0x04001383 RID: 4995
		[Token(Token = "0x4001383")]
		internal static Type typeofSByteArray;

		// Token: 0x04001384 RID: 4996
		[Token(Token = "0x4001384")]
		internal static Type typeofSingleArray;

		// Token: 0x04001385 RID: 4997
		[Token(Token = "0x4001385")]
		internal static Type typeofTimeSpanArray;

		// Token: 0x04001386 RID: 4998
		[Token(Token = "0x4001386")]
		internal static Type typeofDateTimeArray;

		// Token: 0x04001387 RID: 4999
		[Token(Token = "0x4001387")]
		internal static Type typeofUInt16Array;

		// Token: 0x04001388 RID: 5000
		[Token(Token = "0x4001388")]
		internal static Type typeofUInt32Array;

		// Token: 0x04001389 RID: 5001
		[Token(Token = "0x4001389")]
		internal static Type typeofUInt64Array;

		// Token: 0x0400138A RID: 5002
		[Token(Token = "0x400138A")]
		internal static Type typeofMarshalByRefObject;
	}
}
