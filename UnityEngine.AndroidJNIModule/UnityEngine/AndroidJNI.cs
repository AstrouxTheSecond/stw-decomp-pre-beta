using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x6D30", Offset = "0x6130")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x6D30", Offset = "0x6130")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x6D30", Offset = "0x6130")]
	public static class AndroidJNI
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x10375A0", Offset = "0x10369A0", VA = "0x110375A0")]
		[ThreadSafe]
		public static IntPtr FindClass(string name)
		{
			return 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x1037720", Offset = "0x1036B20", VA = "0x11037720")]
		[ThreadSafe]
		public static IntPtr FromReflectedMethod(IntPtr refMethod)
		{
			return 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x1037580", Offset = "0x1036980", VA = "0x11037580")]
		[ThreadSafe]
		public static IntPtr ExceptionOccurred()
		{
			return 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x1037560", Offset = "0x1036960", VA = "0x11037560")]
		[ThreadSafe]
		public static void ExceptionClear()
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x10378D0", Offset = "0x1036CD0", VA = "0x110378D0")]
		[ThreadSafe]
		public static IntPtr NewGlobalRef(IntPtr obj)
		{
			return 0;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x10374D0", Offset = "0x10368D0", VA = "0x110374D0")]
		[ThreadSafe]
		public static void DeleteGlobalRef(IntPtr obj)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x10379C0", Offset = "0x1036DC0", VA = "0x110379C0")]
		[ThreadSafe]
		public static IntPtr NewWeakGlobalRef(IntPtr obj)
		{
			return 0;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1037530", Offset = "0x1036930", VA = "0x11037530")]
		[ThreadSafe]
		public static void DeleteWeakGlobalRef(IntPtr obj)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x1037900", Offset = "0x1036D00", VA = "0x11037900")]
		[ThreadSafe]
		public static IntPtr NewLocalRef(IntPtr obj)
		{
			return 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1037500", Offset = "0x1036900", VA = "0x11037500")]
		[ThreadSafe]
		public static void DeleteLocalRef(IntPtr obj)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x1037960", Offset = "0x1036D60", VA = "0x11037960")]
		[ThreadSafe]
		public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x1037840", Offset = "0x1036C40", VA = "0x11037840")]
		[ThreadSafe]
		public static IntPtr GetObjectClass(IntPtr obj)
		{
			return 0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x10377E0", Offset = "0x1036BE0", VA = "0x110377E0")]
		[ThreadSafe]
		public static IntPtr GetMethodID(IntPtr clazz, string name, string sig)
		{
			return 0;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x1037870", Offset = "0x1036C70", VA = "0x11037870")]
		[ThreadSafe]
		public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig)
		{
			return 0;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x1037990", Offset = "0x1036D90", VA = "0x11037990")]
		public static IntPtr NewString(string chars)
		{
			return 0;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x1037990", Offset = "0x1036D90", VA = "0x11037990")]
		[ThreadSafe]
		private static IntPtr NewStringFromStr(string chars)
		{
			return 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x10378A0", Offset = "0x1036CA0", VA = "0x110378A0")]
		[ThreadSafe]
		public static string GetStringChars(IntPtr str)
		{
			return null;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x10374A0", Offset = "0x10368A0", VA = "0x110374A0")]
		[ThreadSafe]
		public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return null;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x10371E0", Offset = "0x10365E0", VA = "0x110371E0")]
		[ThreadSafe]
		public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1037180", Offset = "0x1036580", VA = "0x11037180")]
		[ThreadSafe]
		public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x10370A0", Offset = "0x10364A0", VA = "0x110370A0")]
		[ThreadSafe]
		public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return default(bool);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x1037240", Offset = "0x1036640", VA = "0x11037240")]
		[ThreadSafe]
		public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x1037210", Offset = "0x1036610", VA = "0x11037210")]
		[ThreadSafe]
		public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x10370D0", Offset = "0x10364D0", VA = "0x110370D0")]
		[ThreadSafe]
		public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return '\0';
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x1037140", Offset = "0x1036540", VA = "0x11037140")]
		[ThreadSafe]
		public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0f;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x1037100", Offset = "0x1036500", VA = "0x11037100")]
		[ThreadSafe]
		public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0.0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x10371B0", Offset = "0x10365B0", VA = "0x110371B0")]
		[ThreadSafe]
		public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return 0L;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x1037440", Offset = "0x1036840", VA = "0x11037440")]
		[ThreadSafe]
		public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return null;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x10373B0", Offset = "0x10367B0", VA = "0x110373B0")]
		[ThreadSafe]
		public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x1037350", Offset = "0x1036750", VA = "0x11037350")]
		[ThreadSafe]
		public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x1037270", Offset = "0x1036670", VA = "0x11037270")]
		[ThreadSafe]
		public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return default(bool);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1037410", Offset = "0x1036810", VA = "0x11037410")]
		[ThreadSafe]
		public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x10373E0", Offset = "0x10367E0", VA = "0x110373E0")]
		[ThreadSafe]
		public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x10372A0", Offset = "0x10366A0", VA = "0x110372A0")]
		[ThreadSafe]
		public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return '\0';
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x1037310", Offset = "0x1036710", VA = "0x11037310")]
		[ThreadSafe]
		public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0f;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x10372D0", Offset = "0x10366D0", VA = "0x110372D0")]
		[ThreadSafe]
		public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0.0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x1037380", Offset = "0x1036780", VA = "0x11037380")]
		[ThreadSafe]
		public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return 0L;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x1037470", Offset = "0x1036870", VA = "0x11037470")]
		[ThreadSafe]
		public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x1037A20", Offset = "0x1036E20", VA = "0x11037A20")]
		[ThreadSafe]
		public static IntPtr ToBooleanArray(bool[] array)
		{
			return 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1037A50", Offset = "0x1036E50", VA = "0x11037A50")]
		[Obsolete]
		[ThreadSafe]
		public static IntPtr ToByteArray(byte[] array)
		{
			return 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x1037BA0", Offset = "0x1036FA0", VA = "0x11037BA0")]
		[ThreadSafe]
		public static IntPtr ToSByteArray(sbyte[] array)
		{
			return 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x1037A80", Offset = "0x1036E80", VA = "0x11037A80")]
		[ThreadSafe]
		public static IntPtr ToCharArray(char[] array)
		{
			return 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x1037BD0", Offset = "0x1036FD0", VA = "0x11037BD0")]
		[ThreadSafe]
		public static IntPtr ToShortArray(short[] array)
		{
			return 0;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x1037B10", Offset = "0x1036F10", VA = "0x11037B10")]
		[ThreadSafe]
		public static IntPtr ToIntArray(int[] array)
		{
			return 0;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x1037B40", Offset = "0x1036F40", VA = "0x11037B40")]
		[ThreadSafe]
		public static IntPtr ToLongArray(long[] array)
		{
			return 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x1037AE0", Offset = "0x1036EE0", VA = "0x11037AE0")]
		[ThreadSafe]
		public static IntPtr ToFloatArray(float[] array)
		{
			return 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x1037AB0", Offset = "0x1036EB0", VA = "0x11037AB0")]
		[ThreadSafe]
		public static IntPtr ToDoubleArray(double[] array)
		{
			return 0;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1037B70", Offset = "0x1036F70", VA = "0x11037B70")]
		[ThreadSafe]
		public static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass)
		{
			return 0;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x10375D0", Offset = "0x10369D0", VA = "0x110375D0")]
		[ThreadSafe]
		public static bool[] FromBooleanArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x1037600", Offset = "0x1036A00", VA = "0x11037600")]
		[ThreadSafe]
		[Obsolete]
		public static byte[] FromByteArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x1037750", Offset = "0x1036B50", VA = "0x11037750")]
		[ThreadSafe]
		public static sbyte[] FromSByteArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1037630", Offset = "0x1036A30", VA = "0x11037630")]
		[ThreadSafe]
		public static char[] FromCharArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1037780", Offset = "0x1036B80", VA = "0x11037780")]
		[ThreadSafe]
		public static short[] FromShortArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x10376C0", Offset = "0x1036AC0", VA = "0x110376C0")]
		[ThreadSafe]
		public static int[] FromIntArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x10376F0", Offset = "0x1036AF0", VA = "0x110376F0")]
		[ThreadSafe]
		public static long[] FromLongArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x1037690", Offset = "0x1036A90", VA = "0x11037690")]
		[ThreadSafe]
		public static float[] FromFloatArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x1037660", Offset = "0x1036A60", VA = "0x11037660")]
		[ThreadSafe]
		public static double[] FromDoubleArray(IntPtr array)
		{
			return null;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x10377B0", Offset = "0x1036BB0", VA = "0x110377B0")]
		[ThreadSafe]
		public static int GetArrayLength(IntPtr array)
		{
			return 0;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1037930", Offset = "0x1036D30", VA = "0x11037930")]
		[ThreadSafe]
		public static IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj)
		{
			return 0;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x1037810", Offset = "0x1036C10", VA = "0x11037810")]
		[ThreadSafe]
		public static IntPtr GetObjectArrayElement(IntPtr array, int index)
		{
			return 0;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x10379F0", Offset = "0x1036DF0", VA = "0x110379F0")]
		[ThreadSafe]
		public static void SetObjectArrayElement(IntPtr array, int index, IntPtr obj)
		{
		}
	}
}
