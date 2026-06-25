using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	internal class AndroidJNISafe
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x10357C0", Offset = "0x1034BC0", VA = "0x110357C0")]
		public static void CheckException()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1035990", Offset = "0x1034D90", VA = "0x11035990")]
		public static void DeleteGlobalRef(IntPtr globalref)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x1035A50", Offset = "0x1034E50", VA = "0x11035A50")]
		public static void DeleteWeakGlobalRef(IntPtr globalref)
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x10359F0", Offset = "0x1034DF0", VA = "0x110359F0")]
		public static void DeleteLocalRef(IntPtr localref)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x1036860", Offset = "0x1035C60", VA = "0x11036860")]
		public static IntPtr NewString(string chars)
		{
			return 0;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x10366D0", Offset = "0x1035AD0", VA = "0x110366D0")]
		public static string GetStringChars(IntPtr str)
		{
			return null;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x1036540", Offset = "0x1035940", VA = "0x11036540")]
		public static IntPtr GetObjectClass(IntPtr ptr)
		{
			return 0;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x1036600", Offset = "0x1035A00", VA = "0x11036600")]
		public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig)
		{
			return 0;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x10363B0", Offset = "0x10357B0", VA = "0x110363B0")]
		public static IntPtr GetMethodID(IntPtr obj, string name, string sig)
		{
			return 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x10360B0", Offset = "0x10354B0", VA = "0x110360B0")]
		public static IntPtr FromReflectedMethod(IntPtr refMethod)
		{
			return 0;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x1035AB0", Offset = "0x1034EB0", VA = "0x11035AB0")]
		public static IntPtr FindClass(string name)
		{
			return 0;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x1036790", Offset = "0x1035B90", VA = "0x11036790")]
		public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x1035630", Offset = "0x1034A30", VA = "0x11035630")]
		public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x10352F0", Offset = "0x10346F0", VA = "0x110352F0")]
		public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x1035560", Offset = "0x1034960", VA = "0x11035560")]
		public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return null;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1034E90", Offset = "0x1034290", VA = "0x11034E90")]
		public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return '\0';
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x1034F60", Offset = "0x1034360", VA = "0x11034F60")]
		public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0.0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x1035050", Offset = "0x1034450", VA = "0x11035050")]
		public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0f;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x1035210", Offset = "0x1034610", VA = "0x11035210")]
		public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0L;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x1035490", Offset = "0x1034890", VA = "0x11035490")]
		public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x10353C0", Offset = "0x10347C0", VA = "0x110353C0")]
		public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x1034DC0", Offset = "0x10341C0", VA = "0x11034DC0")]
		public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return default(bool);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1035140", Offset = "0x1034540", VA = "0x11035140")]
		public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x1034B50", Offset = "0x1033F50", VA = "0x11034B50")]
		public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x10356F0", Offset = "0x1034AF0", VA = "0x110356F0")]
		public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return null;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x10346F0", Offset = "0x1033AF0", VA = "0x110346F0")]
		public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return '\0';
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x10347C0", Offset = "0x1033BC0", VA = "0x110347C0")]
		public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0.0;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x10348B0", Offset = "0x1033CB0", VA = "0x110348B0")]
		public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0f;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x1034A70", Offset = "0x1033E70", VA = "0x11034A70")]
		public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0L;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x1034CF0", Offset = "0x10340F0", VA = "0x11034CF0")]
		public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x1034C20", Offset = "0x1034020", VA = "0x11034C20")]
		public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x1034620", Offset = "0x1033A20", VA = "0x11034620")]
		public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return default(bool);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x10349A0", Offset = "0x1033DA0", VA = "0x110349A0")]
		public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x1035CF0", Offset = "0x10350F0", VA = "0x11035CF0")]
		public static char[] FromCharArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x1035DB0", Offset = "0x10351B0", VA = "0x11035DB0")]
		public static double[] FromDoubleArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x1035E70", Offset = "0x1035270", VA = "0x11035E70")]
		public static float[] FromFloatArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x1035FF0", Offset = "0x10353F0", VA = "0x11035FF0")]
		public static long[] FromLongArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x1036230", Offset = "0x1035630", VA = "0x11036230")]
		public static short[] FromShortArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x1035C30", Offset = "0x1035030", VA = "0x11035C30")]
		public static byte[] FromByteArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x1036170", Offset = "0x1035570", VA = "0x11036170")]
		public static sbyte[] FromSByteArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x1035B70", Offset = "0x1034F70", VA = "0x11035B70")]
		public static bool[] FromBooleanArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x1035F30", Offset = "0x1035330", VA = "0x11035F30")]
		public static int[] FromIntArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x1036E60", Offset = "0x1036260", VA = "0x11036E60")]
		public static IntPtr ToObjectArray(IntPtr[] array, IntPtr type)
		{
			return 0;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x1036AA0", Offset = "0x1035EA0", VA = "0x11036AA0")]
		public static IntPtr ToCharArray(char[] array)
		{
			return 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x1036B60", Offset = "0x1035F60", VA = "0x11036B60")]
		public static IntPtr ToDoubleArray(double[] array)
		{
			return 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x1036C20", Offset = "0x1036020", VA = "0x11036C20")]
		public static IntPtr ToFloatArray(float[] array)
		{
			return 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x1036DA0", Offset = "0x10361A0", VA = "0x11036DA0")]
		public static IntPtr ToLongArray(long[] array)
		{
			return 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x1036FE0", Offset = "0x10363E0", VA = "0x11036FE0")]
		public static IntPtr ToShortArray(short[] array)
		{
			return 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x10369E0", Offset = "0x1035DE0", VA = "0x110369E0")]
		public static IntPtr ToByteArray(byte[] array)
		{
			return 0;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x1036F20", Offset = "0x1036320", VA = "0x11036F20")]
		public static IntPtr ToSByteArray(sbyte[] array)
		{
			return 0;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x1036920", Offset = "0x1035D20", VA = "0x11036920")]
		public static IntPtr ToBooleanArray(bool[] array)
		{
			return 0;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x1036CE0", Offset = "0x10360E0", VA = "0x11036CE0")]
		public static IntPtr ToIntArray(int[] array)
		{
			return 0;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x1036480", Offset = "0x1035880", VA = "0x11036480")]
		public static IntPtr GetObjectArrayElement(IntPtr array, int index)
		{
			return 0;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x10362F0", Offset = "0x10356F0", VA = "0x110362F0")]
		public static int GetArrayLength(IntPtr array)
		{
			return 0;
		}
	}
}
