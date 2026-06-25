using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Storage
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	public static class ObscuredPrefs
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0xFC9580", Offset = "0xFC8980", VA = "0x10FC9580")]
		internal static char[] GetCryptoKey([Optional] string dynamicSuffix)
		{
			return null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0xFC8AE0", Offset = "0xFC7EE0", VA = "0x10FC8AE0")]
		internal static string EncryptKey(string key)
		{
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xFC8660", Offset = "0xFC7A60", VA = "0x10FC8660")]
		internal static string EncryptData(string key, byte[] cleanBytes, ObscuredPrefs.DataType type)
		{
			return null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xFC79A0", Offset = "0xFC6DA0", VA = "0x10FC79A0")]
		internal static byte[] DecryptData(string key, string encryptedInput)
		{
			return null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x600003B")]
		[Address(RVA = "0xFCA260", Offset = "0xFC9660", VA = "0x10FCA260")]
		internal static ObscuredPrefs.DataType GetRawValueType(string value)
		{
			return ObscuredPrefs.DataType.Unknown;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x5A5D10", Offset = "0x5A5110", VA = "0x105A5D10")]
		internal static string EncryptValue<T>(string key, T value) where T : IConvertible
		{
			return null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x274AE0", Offset = "0x273EE0", VA = "0x10274AE0")]
		internal static T DecryptValue<T>(string key, string encryptedKey, T defaultValue, [Optional] string encryptedInput)
		{
			return null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xFC8A10", Offset = "0xFC7E10", VA = "0x10FC8A10")]
		private static byte[] EncryptDecryptBytes(byte[] bytes, int dataLength, char[] key)
		{
			return null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xFC77C0", Offset = "0xFC6BC0", VA = "0x10FC77C0")]
		private static byte[] DecimalToBytes(decimal dec)
		{
			return null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xFC7510", Offset = "0xFC6910", VA = "0x10FC7510")]
		private static decimal BytesToDecimal(byte[] bytes)
		{
			return 0m;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xFC9A30", Offset = "0xFC8E30", VA = "0x10FC9A30")]
		private static string GetEncryptedPrefsString(string key, string encryptedKey)
		{
			return null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xFC7600", Offset = "0xFC6A00", VA = "0x10FC7600")]
		private static uint CalculateChecksum(string input)
		{
			return 0U;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xFC78D0", Offset = "0xFC6CD0", VA = "0x10FC78D0")]
		private static Color32 DecodeColor(uint encodedColor)
		{
			return default(Color32);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xFCB1B0", Offset = "0xFCA5B0", VA = "0x10FCB1B0")]
		private static bool MigrateFromACTkV1Internal(string key, string cryptoKey)
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xFCCA30", Offset = "0xFCBE30", VA = "0x10FCCA30")]
		private static void SetMigrationMode(bool enabled)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xFC8950", Offset = "0xFC7D50", VA = "0x10FC8950")]
		private static byte[] EncryptDecryptBytesObsolete(byte[] bytes, int dataLength, string key)
		{
			return null;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000047 RID: 71 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000007")]
		[Obsolete]
		public static string CryptoKey
		{
			[Token(Token = "0x6000048")]
			[Address(RVA = "0xFCD740", Offset = "0xFCCB40", VA = "0x10FCD740")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000047")]
			[Address(RVA = "0xFCDBA0", Offset = "0xFCCFA0", VA = "0x10FCDBA0")]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000008")]
		public static string DeviceId
		{
			[Token(Token = "0x6000049")]
			[Address(RVA = "0xFCD930", Offset = "0xFCCD30", VA = "0x10FCD930")]
			get
			{
				return null;
			}
			[Token(Token = "0x600004A")]
			[Address(RVA = "0xFCDC00", Offset = "0xFCD000", VA = "0x10FCDC00")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x17000009")]
		internal static uint DeviceIdHash
		{
			[Token(Token = "0x600004B")]
			[Address(RVA = "0xFCD790", Offset = "0xFCCB90", VA = "0x10FCD790")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600004C RID: 76 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x0600004D RID: 77 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000001")]
		public static event Action OnAlterationDetected
		{
			[Token(Token = "0x600004C")]
			[Address(RVA = "0xFCD5C0", Offset = "0xFCC9C0", VA = "0x10FCD5C0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600004D")]
			[Address(RVA = "0xFCDA20", Offset = "0xFCCE20", VA = "0x10FCDA20")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600004E RID: 78 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x0600004F RID: 79 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000002")]
		public static event Action OnPossibleForeignSavesDetected
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0xFCD680", Offset = "0xFCCA80", VA = "0x10FCD680")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600004F")]
			[Address(RVA = "0xFCDAE0", Offset = "0xFCCEE0", VA = "0x10FCDAE0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000050")]
		[Address(RVA = "0xFC8F90", Offset = "0xFC8390", VA = "0x10FC8F90")]
		public static void ForceLockToDeviceInit()
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xFCCC70", Offset = "0xFCC070", VA = "0x10FCCC70")]
		public static void SetRawValue(string encryptedKey, string encryptedValue)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000233C File Offset: 0x0000053C
		[Token(Token = "0x6000052")]
		[Address(RVA = "0xFCA3A0", Offset = "0xFC97A0", VA = "0x10FCA3A0")]
		public static bool GetRawValue(string key, out string encryptedKey, out string encryptedValue)
		{
			return default(bool);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002354 File Offset: 0x00000554
		[Token(Token = "0x6000053")]
		[Address(RVA = "0xFCB0F0", Offset = "0xFCA4F0", VA = "0x10FCB0F0")]
		public static bool HasKey(string key)
		{
			return default(bool);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000054")]
		[Address(RVA = "0xFC84A0", Offset = "0xFC78A0", VA = "0x10FC84A0")]
		public static void DeleteKey(string key)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xFC8430", Offset = "0xFC7830", VA = "0x10FC8430")]
		public static void DeleteCryptoKey()
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xFC83C0", Offset = "0xFC77C0", VA = "0x10FC83C0")]
		public static void DeleteAll()
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000057")]
		[Address(RVA = "0xFCC190", Offset = "0xFCB590", VA = "0x10FCC190")]
		public static void Save()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xFCC870", Offset = "0xFCBC70", VA = "0x10FCC870")]
		public static void SetInt(string key, int value)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000236C File Offset: 0x0000056C
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xFC9D00", Offset = "0xFC9100", VA = "0x10FC9D00")]
		public static int GetInt(string key, int defaultValue = 0)
		{
			return 0;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xFCCF50", Offset = "0xFCC350", VA = "0x10FCCF50")]
		public static void SetUInt(string key, uint value)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002384 File Offset: 0x00000584
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xFCA9A0", Offset = "0xFC9DA0", VA = "0x10FCA9A0")]
		public static uint GetUInt(string key, uint defaultValue = 0U)
		{
			return 0U;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xFCCEA0", Offset = "0xFCC2A0", VA = "0x10FCCEA0")]
		public static void SetString(string key, string value)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xFCA770", Offset = "0xFC9B70", VA = "0x10FCA770")]
		public static string GetString(string key, string defaultValue = "")
		{
			return null;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xFCC790", Offset = "0xFCBB90", VA = "0x10FCC790")]
		public static void SetFloat(string key, float value)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000239C File Offset: 0x0000059C
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xFC9B30", Offset = "0xFC8F30", VA = "0x10FC9B30")]
		public static float GetFloat(string key, float defaultValue = 0f)
		{
			return 0f;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xFCC6B0", Offset = "0xFCBAB0", VA = "0x10FCC6B0")]
		public static void SetDouble(string key, double value)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000023B4 File Offset: 0x000005B4
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xFC9950", Offset = "0xFC8D50", VA = "0x10FC9950")]
		public static double GetDouble(string key, double defaultValue = 0.0)
		{
			return 0.0;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xFCC5D0", Offset = "0xFCB9D0", VA = "0x10FCC5D0")]
		public static void SetDecimal(string key, decimal value)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000023CC File Offset: 0x000005CC
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xFC9810", Offset = "0xFC8C10", VA = "0x10FC9810")]
		public static decimal GetDecimal(string key, [Attribute(Name = "DecimalConstantAttribute", RVA = "0x419F0", Offset = "0x40DF0")] [Optional] decimal defaultValue)
		{
			return 0m;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xFCC950", Offset = "0xFCBD50", VA = "0x10FCC950")]
		public static void SetLong(string key, long value)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000023E4 File Offset: 0x000005E4
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xFC9EB0", Offset = "0xFC92B0", VA = "0x10FC9EB0")]
		public static long GetLong(string key, long defaultValue = 0L)
		{
			return 0L;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xFCD030", Offset = "0xFCC430", VA = "0x10FCD030")]
		public static void SetULong(string key, ulong value)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000023FC File Offset: 0x000005FC
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xFCAA70", Offset = "0xFC9E70", VA = "0x10FCAA70")]
		public static ulong GetULong(string key, ulong defaultValue = 0UL)
		{
			return 0UL;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xFCC260", Offset = "0xFCB660", VA = "0x10FCC260")]
		public static void SetBool(string key, bool value)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002414 File Offset: 0x00000614
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xFC9090", Offset = "0xFC8490", VA = "0x10FC9090")]
		public static bool GetBool(string key, bool defaultValue = false)
		{
			return default(bool);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xFCC340", Offset = "0xFCB740", VA = "0x10FCC340")]
		public static void SetByteArray(string key, byte[] value)
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006B")]
		[Address(RVA = "0xFC9160", Offset = "0xFC8560", VA = "0x10FC9160")]
		public static byte[] GetByteArray(string key, byte defaultValue = 0, int defaultLength = 0)
		{
			return null;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0xFC8580", Offset = "0xFC7980", VA = "0x10FC8580")]
		private static string EncryptByteArrayValue(string key, byte[] value)
		{
			return null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006D")]
		[Address(RVA = "0xFC7910", Offset = "0xFC6D10", VA = "0x10FC7910")]
		private static byte[] DecryptByteArrayValue(string key, string encryptedInput, byte defaultValue, int defaultLength)
		{
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006E")]
		[Address(RVA = "0xFC7750", Offset = "0xFC6B50", VA = "0x10FC7750")]
		private static byte[] ConstructByteArray(byte value, int length)
		{
			return null;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600006F")]
		[Address(RVA = "0xFCD110", Offset = "0xFCC510", VA = "0x10FCD110")]
		public static void SetVector2(string key, Vector2 value)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x6000070")]
		[Address(RVA = "0xFCAC60", Offset = "0xFCA060", VA = "0x10FCAC60")]
		public static Vector2 GetVector2(string key)
		{
			return default(Vector2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x6000071")]
		[Address(RVA = "0xFCAB40", Offset = "0xFC9F40", VA = "0x10FCAB40")]
		public static Vector2 GetVector2(string key, Vector2 defaultValue)
		{
			return default(Vector2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0xFC8DD0", Offset = "0xFC81D0", VA = "0x10FC8DD0")]
		private static string EncryptVector2Value(string key, Vector2 value)
		{
			return null;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x6000073")]
		[Address(RVA = "0xFC8230", Offset = "0xFC7630", VA = "0x10FC8230")]
		private static Vector2 DecryptVector2Value(string key, string encryptedInput, Vector2 defaultValue)
		{
			return default(Vector2);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000074")]
		[Address(RVA = "0xFCD2A0", Offset = "0xFCC6A0", VA = "0x10FCD2A0")]
		public static void SetVector3(string key, Vector3 value)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x6000075")]
		[Address(RVA = "0xFCADE0", Offset = "0xFCA1E0", VA = "0x10FCADE0")]
		public static Vector3 GetVector3(string key)
		{
			return default(Vector3);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x6000076")]
		[Address(RVA = "0xFCAFA0", Offset = "0xFCA3A0", VA = "0x10FCAFA0")]
		public static Vector3 GetVector3(string key, Vector3 defaultValue)
		{
			return default(Vector3);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0xFC8EA0", Offset = "0xFC82A0", VA = "0x10FC8EA0")]
		private static string EncryptVector3Value(string key, Vector3 value)
		{
			return null;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x6000078")]
		[Address(RVA = "0xFC82F0", Offset = "0xFC76F0", VA = "0x10FC82F0")]
		private static Vector3 DecryptVector3Value(string key, string encryptedInput, Vector3 defaultValue)
		{
			return default(Vector3);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000079")]
		[Address(RVA = "0xFCCA90", Offset = "0xFCBE90", VA = "0x10FCCA90")]
		public static void SetQuaternion(string key, Quaternion value)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x600007A")]
		[Address(RVA = "0xFCA0B0", Offset = "0xFC94B0", VA = "0x10FCA0B0")]
		public static Quaternion GetQuaternion(string key)
		{
			return default(Quaternion);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x600007B")]
		[Address(RVA = "0xFC9F80", Offset = "0xFC9380", VA = "0x10FC9F80")]
		public static Quaternion GetQuaternion(string key, Quaternion defaultValue)
		{
			return default(Quaternion);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007C")]
		[Address(RVA = "0xFC8B60", Offset = "0xFC7F60", VA = "0x10FC8B60")]
		private static string EncryptQuaternionValue(string key, Quaternion value)
		{
			return null;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000024EC File Offset: 0x000006EC
		[Token(Token = "0x600007D")]
		[Address(RVA = "0xFC8020", Offset = "0xFC7420", VA = "0x10FC8020")]
		private static Quaternion DecryptQuaternionValue(string key, string encryptedInput, Quaternion defaultValue)
		{
			return default(Quaternion);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600007E")]
		[Address(RVA = "0xFCC460", Offset = "0xFCB860", VA = "0x10FCC460")]
		public static void SetColor(string key, Color32 value)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002504 File Offset: 0x00000704
		[Token(Token = "0x600007F")]
		[Address(RVA = "0xFC93E0", Offset = "0xFC87E0", VA = "0x10FC93E0")]
		public static Color32 GetColor(string key)
		{
			return default(Color32);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000251C File Offset: 0x0000071C
		[Token(Token = "0x6000080")]
		[Address(RVA = "0xFC92A0", Offset = "0xFC86A0", VA = "0x10FC92A0")]
		public static Color32 GetColor(string key, Color32 defaultValue)
		{
			return default(Color32);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000081")]
		[Address(RVA = "0xFC85E0", Offset = "0xFC79E0", VA = "0x10FC85E0")]
		private static string EncryptColorValue(string key, uint value)
		{
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000082")]
		[Address(RVA = "0xFCCC80", Offset = "0xFCC080", VA = "0x10FCCC80")]
		public static void SetRect(string key, Rect value)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002534 File Offset: 0x00000734
		[Token(Token = "0x6000083")]
		[Address(RVA = "0xFCA490", Offset = "0xFC9890", VA = "0x10FCA490")]
		public static Rect GetRect(string key)
		{
			return default(Rect);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000254C File Offset: 0x0000074C
		[Token(Token = "0x6000084")]
		[Address(RVA = "0xFCA640", Offset = "0xFC9A40", VA = "0x10FCA640")]
		public static Rect GetRect(string key, Rect defaultValue)
		{
			return default(Rect);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0xFC8C80", Offset = "0xFC8080", VA = "0x10FC8C80")]
		private static string EncryptRectValue(string key, Rect value)
		{
			return null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002564 File Offset: 0x00000764
		[Token(Token = "0x6000086")]
		[Address(RVA = "0xFC80F0", Offset = "0xFC74F0", VA = "0x10FC80F0")]
		private static Rect DecryptRectValue(string key, string encryptedInput, Rect defaultValue)
		{
			return default(Rect);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000257C File Offset: 0x0000077C
		[Token(Token = "0x6000087")]
		[Address(RVA = "0xFCC080", Offset = "0xFCB480", VA = "0x10FCC080")]
		public static bool MigrateFromACTkV1(string key, string cryptoKey = "e806f6")
		{
			return default(bool);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0xFC8AC0", Offset = "0xFC7EC0", VA = "0x10FC8AC0")]
		public static string EncryptKeyWithACTkV1Algorithm(string key, string cryptoKey = "e806f6")
		{
			return null;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000089")]
		[Address(RVA = "0xFCC1A0", Offset = "0xFCB5A0", VA = "0x10FCC1A0")]
		private static void SavesTampered()
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600008A")]
		[Address(RVA = "0xFCC0D0", Offset = "0xFCB4D0", VA = "0x10FCC0D0")]
		private static void PossibleForeignSavesDetected()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008B")]
		[Address(RVA = "0xFC9900", Offset = "0xFC8D00", VA = "0x10FC9900")]
		private static string GetDeviceId()
		{
			return null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600008C")]
		[Address(RVA = "0xFCD450", Offset = "0xFCC850", VA = "0x10FCD450")]
		static ObscuredPrefs()
		{
		}

		// Token: 0x04000016 RID: 22
		[Token(Token = "0x4000016")]
		private static readonly Type IntType;

		// Token: 0x04000017 RID: 23
		[Token(Token = "0x4000017")]
		private static readonly Type UIntType;

		// Token: 0x04000018 RID: 24
		[Token(Token = "0x4000018")]
		private static readonly Type StringType;

		// Token: 0x04000019 RID: 25
		[Token(Token = "0x4000019")]
		private static readonly Type FloatType;

		// Token: 0x0400001A RID: 26
		[Token(Token = "0x400001A")]
		private static readonly Type DoubleType;

		// Token: 0x0400001B RID: 27
		[Token(Token = "0x400001B")]
		private static readonly Type DecimalType;

		// Token: 0x0400001C RID: 28
		[Token(Token = "0x400001C")]
		private static readonly Type LongType;

		// Token: 0x0400001D RID: 29
		[Token(Token = "0x400001D")]
		private static readonly Type ULongType;

		// Token: 0x0400001E RID: 30
		[Token(Token = "0x400001E")]
		private static readonly Type BoolType;

		// Token: 0x0400001F RID: 31
		[Token(Token = "0x400001F")]
		private static char[] generatedCryptoKey;

		// Token: 0x04000020 RID: 32
		[Token(Token = "0x4000020")]
		private static bool migratingFromACTkV1;

		// Token: 0x04000021 RID: 33
		[Token(Token = "0x4000021")]
		internal const string PrefsKey = "9978e9f39c218d674463dab9dc728bd6";

		// Token: 0x04000022 RID: 34
		[Token(Token = "0x4000022")]
		private const string RawNotFound = "{not_found}";

		// Token: 0x04000023 RID: 35
		[Token(Token = "0x4000023")]
		private const string FinalLogPrefix = "[ACTk] ObscuredPrefs: ";

		// Token: 0x04000024 RID: 36
		[Token(Token = "0x4000024")]
		private const byte Version = 3;

		// Token: 0x04000025 RID: 37
		[Token(Token = "0x4000025")]
		private static bool alterationReported;

		// Token: 0x04000026 RID: 38
		[Token(Token = "0x4000026")]
		private static bool foreignSavesReported;

		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		private static string deviceId;

		// Token: 0x04000028 RID: 40
		[Token(Token = "0x4000028")]
		private static string cryptoKeyObsolete;

		// Token: 0x04000029 RID: 41
		[Token(Token = "0x4000029")]
		private static string cryptoKeyObsoleteForMigration;

		// Token: 0x0400002A RID: 42
		[Token(Token = "0x400002A")]
		internal static uint deviceIdHash;

		// Token: 0x0400002B RID: 43
		[Token(Token = "0x400002B")]
		[CompilerGenerated]
		private static Action OnAlterationDetected;

		// Token: 0x0400002C RID: 44
		[Token(Token = "0x400002C")]
		[CompilerGenerated]
		private static Action OnPossibleForeignSavesDetected;

		// Token: 0x0400002D RID: 45
		[Token(Token = "0x400002D")]
		public static bool preservePlayerPrefs;

		// Token: 0x0400002E RID: 46
		[Token(Token = "0x400002E")]
		public static ObscuredPrefs.DeviceLockLevel lockToDevice;

		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002F")]
		public static bool readForeignSaves;

		// Token: 0x04000030 RID: 48
		[Token(Token = "0x4000030")]
		public static bool emergencyMode;

		// Token: 0x0200000A RID: 10
		[Token(Token = "0x2000035")]
		internal enum DataType : byte
		{
			// Token: 0x04000032 RID: 50
			[Token(Token = "0x4000137")]
			Unknown,
			// Token: 0x04000033 RID: 51
			[Token(Token = "0x4000138")]
			Int = 5,
			// Token: 0x04000034 RID: 52
			[Token(Token = "0x4000139")]
			UInt = 10,
			// Token: 0x04000035 RID: 53
			[Token(Token = "0x400013A")]
			String = 15,
			// Token: 0x04000036 RID: 54
			[Token(Token = "0x400013B")]
			Float = 20,
			// Token: 0x04000037 RID: 55
			[Token(Token = "0x400013C")]
			Double = 25,
			// Token: 0x04000038 RID: 56
			[Token(Token = "0x400013D")]
			Decimal = 27,
			// Token: 0x04000039 RID: 57
			[Token(Token = "0x400013E")]
			Long = 30,
			// Token: 0x0400003A RID: 58
			[Token(Token = "0x400013F")]
			ULong = 32,
			// Token: 0x0400003B RID: 59
			[Token(Token = "0x4000140")]
			Bool = 35,
			// Token: 0x0400003C RID: 60
			[Token(Token = "0x4000141")]
			ByteArray = 40,
			// Token: 0x0400003D RID: 61
			[Token(Token = "0x4000142")]
			Vector2 = 45,
			// Token: 0x0400003E RID: 62
			[Token(Token = "0x4000143")]
			Vector3 = 50,
			// Token: 0x0400003F RID: 63
			[Token(Token = "0x4000144")]
			Quaternion = 55,
			// Token: 0x04000040 RID: 64
			[Token(Token = "0x4000145")]
			Color = 60,
			// Token: 0x04000041 RID: 65
			[Token(Token = "0x4000146")]
			Rect = 65
		}

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x2000036")]
		public enum DeviceLockLevel : byte
		{
			// Token: 0x04000043 RID: 67
			[Token(Token = "0x4000148")]
			None,
			// Token: 0x04000044 RID: 68
			[Token(Token = "0x4000149")]
			Soft,
			// Token: 0x04000045 RID: 69
			[Token(Token = "0x400014A")]
			Strict
		}
	}
}
