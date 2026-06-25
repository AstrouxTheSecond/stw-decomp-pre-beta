using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x200003B")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x45F10", Offset = "0x45310")]
	public class Debug
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000039")]
		public static ILogger unityLogger
		{
			[Token(Token = "0x60000EC")]
			[Address(RVA = "0xA92120", Offset = "0xA91520", VA = "0x10A92120")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0xA912B0", Offset = "0xA906B0", VA = "0x10A912B0")]
		[ExcludeFromDocs]
		public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0xA91340", Offset = "0xA90740", VA = "0x10A91340")]
		[FreeFunction]
		public static void DrawLine(Vector3 start, Vector3 end, [Attribute(Name = "DefaultValueAttribute", RVA = "0x46150", Offset = "0x45550")] Color color, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2C6A0", Offset = "0x2BAA0")] float duration, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool depthTest)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0xA914B0", Offset = "0xA908B0", VA = "0x10A914B0")]
		[ExcludeFromDocs]
		public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0xA913C0", Offset = "0xA907C0", VA = "0x10A913C0")]
		public static void DrawRay(Vector3 start, Vector3 dir, [Attribute(Name = "DefaultValueAttribute", RVA = "0x46150", Offset = "0x45550")] Color color, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2C6A0", Offset = "0x2BAA0")] float duration, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool depthTest)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0xA915E0", Offset = "0xA909E0", VA = "0x10A915E0")]
		[ThreadSafe]
		public unsafe static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder)
		{
			return 0;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0xA91F00", Offset = "0xA91300", VA = "0x10A91F00")]
		public static void Log(object message)
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0xA91FC0", Offset = "0xA913C0", VA = "0x10A91FC0")]
		public static void Log(object message, Object context)
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0xA91980", Offset = "0xA90D80", VA = "0x10A91980")]
		public static void LogError(object message)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0xA91A30", Offset = "0xA90E30", VA = "0x10A91A30")]
		public static void LogError(object message, Object context)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0xA918D0", Offset = "0xA90CD0", VA = "0x10A918D0")]
		public static void LogErrorFormat(string format, params object[] args)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0xA91820", Offset = "0xA90C20", VA = "0x10A91820")]
		public static void LogErrorFormat(Object context, string format, params object[] args)
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0xA91B90", Offset = "0xA90F90", VA = "0x10A91B90")]
		public static void LogException(Exception exception)
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0xA91AE0", Offset = "0xA90EE0", VA = "0x10A91AE0")]
		public static void LogException(Exception exception, Object context)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0xA91DA0", Offset = "0xA911A0", VA = "0x10A91DA0")]
		public static void LogWarning(object message)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0xA91E50", Offset = "0xA91250", VA = "0x10A91E50")]
		public static void LogWarning(object message, Object context)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0xA91C40", Offset = "0xA91040", VA = "0x10A91C40")]
		public static void LogWarningFormat(string format, params object[] args)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0xA91CF0", Offset = "0xA910F0", VA = "0x10A91CF0")]
		public static void LogWarningFormat(Object context, string format, params object[] args)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0xA90E80", Offset = "0xA90280", VA = "0x10A90E80")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void Assert(bool condition)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0xA90F40", Offset = "0xA90340", VA = "0x10A90F40")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void Assert(bool condition, string message)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0xA91770", Offset = "0xA90B70", VA = "0x10A91770")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		public static void LogAssertion(object message)
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x6000101")]
		[Address(RVA = "0xA91000", Offset = "0xA90400", VA = "0x10A91000")]
		[RequiredByNativeCode]
		internal static bool CallOverridenDebugHandler(Exception exception, Object obj)
		{
			return default(bool);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x6000102")]
		[Address(RVA = "0xA91610", Offset = "0xA90A10", VA = "0x10A91610")]
		[RequiredByNativeCode]
		internal static bool IsLoggingEnabled()
		{
			return default(bool);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000103")]
		[Address(RVA = "0xA92070", Offset = "0xA91470", VA = "0x10A92070")]
		static Debug()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000104")]
		[Address(RVA = "0xA91270", Offset = "0xA90670", VA = "0x10A91270")]
		private static void DrawLine_Injected(ref Vector3 start, ref Vector3 end, [Attribute(Name = "DefaultValueAttribute", RVA = "0x46150", Offset = "0x45550")] ref Color color, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2C6A0", Offset = "0x2BAA0")] float duration, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool depthTest)
		{
		}

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		internal static readonly ILogger s_DefaultLogger;

		// Token: 0x04000080 RID: 128
		[Token(Token = "0x4000080")]
		internal static ILogger s_Logger;
	}
}
