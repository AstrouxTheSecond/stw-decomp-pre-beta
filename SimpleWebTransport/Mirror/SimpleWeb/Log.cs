using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000011")]
	public static class Log
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xFEAF30", Offset = "0xFEA330", VA = "0x10FEAF30")]
		public static string BufferToString(byte[] buffer, int offset = 0, [Optional] int? length)
		{
			return null;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004B")]
		[Address(RVA = "0xFEAFA0", Offset = "0xFEA3A0", VA = "0x10FEAFA0")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x558D0", Offset = "0x54CD0")]
		public static void DumpBuffer(string label, byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xFEB260", Offset = "0xFEA660", VA = "0x10FEB260")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x558D0", Offset = "0x54CD0")]
		public static void DumpBuffer(string label, ArrayBuffer arrayBuffer)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xFEBD30", Offset = "0xFEB130", VA = "0x10FEBD30")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x558D0", Offset = "0x54CD0")]
		public static void Verbose(string msg, bool showColor = true)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xFEBC40", Offset = "0xFEB040", VA = "0x10FEBC40")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x558D0", Offset = "0x54CD0")]
		public static void Info(string msg, bool showColor = true)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xFEB920", Offset = "0xFEAD20", VA = "0x10FEB920")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x558D0", Offset = "0x54CD0")]
		public static void InfoException(Exception e)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000050")]
		[Address(RVA = "0xFEBE20", Offset = "0xFEB220", VA = "0x10FEBE20")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x2440", Offset = "0x1840")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x2440", Offset = "0x1840")]
		public static void Warn(string msg, bool showColor = true)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xFEB530", Offset = "0xFEA930", VA = "0x10FEB530")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x2440", Offset = "0x1840")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x2440", Offset = "0x1840")]
		public static void Error(string msg, bool showColor = true)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000052")]
		[Address(RVA = "0xFEB620", Offset = "0xFEAA20", VA = "0x10FEB620")]
		public static void Exception(Exception e)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000053")]
		[Address(RVA = "0xFEBF10", Offset = "0xFEB310", VA = "0x10FEBF10")]
		static Log()
		{
		}

		// Token: 0x0400003F RID: 63
		[Token(Token = "0x400003D")]
		private const string SIMPLEWEB_LOG_ENABLED = "SIMPLEWEB_LOG_ENABLED";

		// Token: 0x04000040 RID: 64
		[Token(Token = "0x400003E")]
		private const string DEBUG = "DEBUG";

		// Token: 0x04000041 RID: 65
		[Token(Token = "0x400003F")]
		public static ILogger logger;

		// Token: 0x04000042 RID: 66
		[Token(Token = "0x4000040")]
		public static Log.Levels level;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000025")]
		public enum Levels
		{
			// Token: 0x04000044 RID: 68
			[Token(Token = "0x4000084")]
			none,
			// Token: 0x04000045 RID: 69
			[Token(Token = "0x4000085")]
			error,
			// Token: 0x04000046 RID: 70
			[Token(Token = "0x4000086")]
			warn,
			// Token: 0x04000047 RID: 71
			[Token(Token = "0x4000087")]
			info,
			// Token: 0x04000048 RID: 72
			[Token(Token = "0x4000088")]
			verbose
		}
	}
}
