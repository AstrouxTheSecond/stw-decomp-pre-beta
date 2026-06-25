using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41270", Offset = "0x40670")]
	public class Application
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xA8AA10", Offset = "0xA89E10", VA = "0x10A8AA10")]
		[FreeFunction]
		public static void Quit(int exitCode)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xA8AA40", Offset = "0xA89E40", VA = "0x10A8AA40")]
		public static void Quit()
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x17000009")]
		public static bool isPlaying
		{
			[Token(Token = "0x6000050")]
			[Address(RVA = "0xA8ABC0", Offset = "0xA89FC0", VA = "0x10A8ABC0")]
			[FreeFunction]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x1700000A")]
		public static bool isFocused
		{
			[Token(Token = "0x6000051")]
			[Address(RVA = "0xA8AB50", Offset = "0xA89F50", VA = "0x10A8AB50")]
			[FreeFunction]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000B")]
		public static bool runInBackground
		{
			[Token(Token = "0x6000052")]
			[Address(RVA = "0xA8AD70", Offset = "0xA8A170", VA = "0x10A8AD70")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000C")]
		public static string dataPath
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0xA8AB30", Offset = "0xA89F30", VA = "0x10A8AB30")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000D")]
		public static string version
		{
			[Token(Token = "0x6000054")]
			[Address(RVA = "0xA8ACE0", Offset = "0xA8A0E0", VA = "0x10A8ACE0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xA8A9E0", Offset = "0xA89DE0", VA = "0x10A8A9E0")]
		[FreeFunction]
		public static void OpenURL(string url)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		public static int targetFrameRate
		{
			[Token(Token = "0x6000056")]
			[Address(RVA = "0xA8ACC0", Offset = "0xA8A0C0", VA = "0x10A8ACC0")]
			[FreeFunction]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000057")]
			[Address(RVA = "0xA8ADA0", Offset = "0xA8A1A0", VA = "0x10A8ADA0")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xA8AA70", Offset = "0xA89E70", VA = "0x10A8AA70")]
		[FreeFunction]
		private static void SetLogCallbackDefined(bool defined)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x1700000F")]
		public static RuntimePlatform platform
		{
			[Token(Token = "0x6000059")]
			[Address(RVA = "0xA8ACA0", Offset = "0xA8A0A0", VA = "0x10A8ACA0")]
			[FreeFunction]
			get
			{
				return RuntimePlatform.OSXEditor;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x17000010")]
		public static bool isMobilePlatform
		{
			[Token(Token = "0x600005A")]
			[Address(RVA = "0xA8AB70", Offset = "0xA89F70", VA = "0x10A8AB70")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xA8A4E0", Offset = "0xA898E0", VA = "0x10A8A4E0")]
		[RequiredByNativeCode]
		internal static void CallLowMemory()
		{
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public static event Application.LogCallback logMessageReceived
		{
			[Token(Token = "0x600005C")]
			[Address(RVA = "0xA8AAA0", Offset = "0xA89EA0", VA = "0x10A8AAA0")]
			add
			{
			}
			[Token(Token = "0x600005D")]
			[Address(RVA = "0xA8AD00", Offset = "0xA8A100", VA = "0x10A8AD00")]
			remove
			{
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xA8A470", Offset = "0xA89870", VA = "0x10A8A470")]
		[RequiredByNativeCode]
		private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xA8A6B0", Offset = "0xA89AB0", VA = "0x10A8A6B0")]
		[RequiredByNativeCode]
		private static bool Internal_ApplicationWantsToQuit()
		{
			return default(bool);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xA8A670", Offset = "0xA89A70", VA = "0x10A8A670")]
		[RequiredByNativeCode]
		private static void Internal_ApplicationQuit()
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xA8A8F0", Offset = "0xA89CF0", VA = "0x10A8A8F0")]
		[RequiredByNativeCode]
		internal static void InvokeOnBeforeRender()
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xA8A8A0", Offset = "0xA89CA0", VA = "0x10A8A8A0")]
		[RequiredByNativeCode]
		internal static void InvokeFocusChanged(bool focus)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xA8A850", Offset = "0xA89C50", VA = "0x10A8A850")]
		[RequiredByNativeCode]
		internal static void InvokeDeepLinkActivated(string url)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000011")]
		[Obsolete]
		public static int loadedLevel
		{
			[Token(Token = "0x6000064")]
			[Address(RVA = "0xA8AC40", Offset = "0xA8A040", VA = "0x10A8AC40")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000012")]
		[Obsolete]
		public static string loadedLevelName
		{
			[Token(Token = "0x6000065")]
			[Address(RVA = "0xA8ABE0", Offset = "0xA89FE0", VA = "0x10A8ABE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xA8A940", Offset = "0xA89D40", VA = "0x10A8A940")]
		[Obsolete]
		public static void LoadLevel(int index)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xA8A990", Offset = "0xA89D90", VA = "0x10A8A990")]
		[Obsolete]
		public static void LoadLevel(string name)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x17000013")]
		public static bool isEditor
		{
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000063")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Application.LowMemoryCallback lowMemory;

		// Token: 0x04000064 RID: 100
		[Token(Token = "0x4000064")]
		private static Application.LogCallback s_LogCallbackHandler;

		// Token: 0x04000065 RID: 101
		[Token(Token = "0x4000065")]
		private static Application.LogCallback s_LogCallbackHandlerThreaded;

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x4000066")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<bool> focusChanged;

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x4000067")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<string> deepLinkActivated;

		// Token: 0x04000068 RID: 104
		[Token(Token = "0x4000068")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Func<bool> wantsToQuit;

		// Token: 0x04000069 RID: 105
		[Token(Token = "0x4000069")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action quitting;

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x0600006A RID: 106
		[Token(Token = "0x200002D")]
		public delegate void LowMemoryCallback();

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x0600006E RID: 110
		[Token(Token = "0x200002E")]
		public delegate void LogCallback(string condition, string stackTrace, LogType type);
	}
}
