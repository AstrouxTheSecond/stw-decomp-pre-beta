using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000CD RID: 205
	[Token(Token = "0x20000CD")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x177C0", Offset = "0x16BC0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x177C0", Offset = "0x16BC0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x177C0", Offset = "0x16BC0")]
	[StructLayout(0)]
	public class Object
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00005358 File Offset: 0x00003558
		[Token(Token = "0x600058A")]
		[Address(RVA = "0xA248C0", Offset = "0xA23CC0", VA = "0x10A248C0")]
		public int GetInstanceID()
		{
			return 0;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00005370 File Offset: 0x00003570
		[Token(Token = "0x600058B")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00005388 File Offset: 0x00003588
		[Token(Token = "0x600058C")]
		[Address(RVA = "0xA24560", Offset = "0xA23960", VA = "0x10A24560", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000053A0 File Offset: 0x000035A0
		[Token(Token = "0x600058D")]
		[Address(RVA = "0xA256B0", Offset = "0xA24AB0", VA = "0x10A256B0")]
		public static implicit operator bool(Object exists)
		{
			return default(bool);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000053B8 File Offset: 0x000035B8
		[Token(Token = "0x600058E")]
		[Address(RVA = "0xA242D0", Offset = "0xA236D0", VA = "0x10A242D0")]
		private static bool CompareBaseObjects(Object lhs, Object rhs)
		{
			return default(bool);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000053D0 File Offset: 0x000035D0
		[Token(Token = "0x600058F")]
		[Address(RVA = "0xA25390", Offset = "0xA24790", VA = "0x10A25390")]
		private static bool IsNativeObjectAlive(Object o)
		{
			return default(bool);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000053E8 File Offset: 0x000035E8
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		private IntPtr GetCachedPtr()
		{
			return 0;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012C")]
		public string name
		{
			[Token(Token = "0x6000591")]
			[Address(RVA = "0xA25500", Offset = "0xA24900", VA = "0x10A25500")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000592")]
			[Address(RVA = "0xA258E0", Offset = "0xA24CE0", VA = "0x10A258E0")]
			set
			{
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000593")]
		[Address(RVA = "0xA25010", Offset = "0xA24410", VA = "0x10A25010")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x17950", Offset = "0x16D50")]
		public static Object Instantiate(Object original, Vector3 position, Quaternion rotation)
		{
			return null;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000594")]
		[Address(RVA = "0xA24A30", Offset = "0xA23E30", VA = "0x10A24A30")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x17950", Offset = "0x16D50")]
		public static Object Instantiate(Object original)
		{
			return null;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000595")]
		[Address(RVA = "0xA24BD0", Offset = "0xA23FD0", VA = "0x10A24BD0")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x17950", Offset = "0x16D50")]
		public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace)
		{
			return null;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000596")]
		[Address(RVA = "0xBE1C80", Offset = "0xBE1080", VA = "0x10BE1C80")]
		public static T Instantiate<T>(T original) where T : Object
		{
			return null;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000597")]
		[Address(RVA = "0xBE1AD0", Offset = "0xBE0ED0", VA = "0x10BE1AD0")]
		public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object
		{
			return null;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000598")]
		[Address(RVA = "0xBE1B80", Offset = "0xBE0F80", VA = "0x10BE1B80")]
		public static T Instantiate<T>(T original, Transform parent) where T : Object
		{
			return null;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000599")]
		[Address(RVA = "0xBE1BE0", Offset = "0xBE0FE0", VA = "0x10BE1BE0")]
		public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object
		{
			return null;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059A")]
		[Address(RVA = "0xA24480", Offset = "0xA23880", VA = "0x10A24480")]
		[NativeMethod]
		public static void Destroy(Object obj, [Attribute(Name = "DefaultValueAttribute", RVA = "0x17AB0", Offset = "0x16EB0")] float t)
		{
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059B")]
		[Address(RVA = "0xA244C0", Offset = "0xA238C0", VA = "0x10A244C0")]
		[ExcludeFromDocs]
		public static void Destroy(Object obj)
		{
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059C")]
		[Address(RVA = "0xA24450", Offset = "0xA23850", VA = "0x10A24450")]
		[NativeMethod]
		public static void DestroyImmediate(Object obj, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool allowDestroyingAssets)
		{
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059D")]
		[Address(RVA = "0xA243E0", Offset = "0xA237E0", VA = "0x10A243E0")]
		[ExcludeFromDocs]
		public static void DestroyImmediate(Object obj)
		{
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600059E")]
		[Address(RVA = "0xA24890", Offset = "0xA23C90", VA = "0x10A24890")]
		[FreeFunction]
		[Attribute(Name = "FreeFunctionAttribute", RVA = "0x18F80", Offset = "0x18380")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x18F80", Offset = "0x18380")]
		public static Object[] FindObjectsOfType(Type type)
		{
			return null;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059F")]
		[Address(RVA = "0xA24530", Offset = "0xA23930", VA = "0x10A24530")]
		[FreeFunction]
		public static void DontDestroyOnLoad(Object target)
		{
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00005400 File Offset: 0x00003600
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012D")]
		public HideFlags hideFlags
		{
			[Token(Token = "0x60005A0")]
			[Address(RVA = "0xA254D0", Offset = "0xA248D0", VA = "0x10A254D0")]
			get
			{
				return HideFlags.None;
			}
			[Token(Token = "0x60005A1")]
			[Address(RVA = "0xA258B0", Offset = "0xA24CB0", VA = "0x10A258B0")]
			set
			{
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0xBE1A40", Offset = "0xBE0E40", VA = "0x10BE1A40")]
		public static T[] FindObjectsOfType<T>() where T : Object
		{
			return null;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0xBE1980", Offset = "0xBE0D80", VA = "0x10BE1980")]
		public static T FindObjectOfType<T>() where T : Object
		{
			return null;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0xA24270", Offset = "0xA23670", VA = "0x10A24270")]
		private static void CheckNullArgument(object arg, string message)
		{
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0xA24810", Offset = "0xA23C10", VA = "0x10A24810")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x12780", Offset = "0x11B80")]
		public static Object FindObjectOfType(Type type)
		{
			return null;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005A6")]
		[Address(RVA = "0xA25400", Offset = "0xA24800", VA = "0x10A25400", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00005418 File Offset: 0x00003618
		[Token(Token = "0x60005A7")]
		[Address(RVA = "0xA25570", Offset = "0xA24970", VA = "0x10A25570")]
		public static bool operator ==(Object x, Object y)
		{
			return default(bool);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00005430 File Offset: 0x00003630
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0xA25770", Offset = "0xA24B70", VA = "0x10A25770")]
		public static bool operator !=(Object x, Object y)
		{
			return default(bool);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00005448 File Offset: 0x00003648
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0xA24A10", Offset = "0xA23E10", VA = "0x10A24A10")]
		[NativeMethod]
		private static int GetOffsetOfInstanceIDInCPlusPlusObject()
		{
			return 0;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0xA252C0", Offset = "0xA246C0", VA = "0x10A252C0")]
		[FreeFunction]
		private static Object Internal_CloneSingle(Object data)
		{
			return null;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0xA25290", Offset = "0xA24690", VA = "0x10A25290")]
		[FreeFunction]
		private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays)
		{
			return null;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0xA25320", Offset = "0xA24720", VA = "0x10A25320")]
		[FreeFunction]
		private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0xA25470", Offset = "0xA24870", VA = "0x10A25470")]
		[FreeFunction]
		private static string ToString(Object obj)
		{
			return null;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0xA249E0", Offset = "0xA23DE0", VA = "0x10A249E0")]
		[FreeFunction]
		private static string GetName(Object obj)
		{
			return null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0xA253D0", Offset = "0xA247D0", VA = "0x10A253D0")]
		[FreeFunction]
		private static void SetName(Object obj, string name)
		{
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005B0")]
		[Address(RVA = "0xA247E0", Offset = "0xA23BE0", VA = "0x10A247E0")]
		[FreeFunction]
		[VisibleToOtherModules]
		internal static Object FindObjectFromInstanceID(int instanceID)
		{
			return null;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B1")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Object()
		{
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005B2")]
		[Address(RVA = "0xA254A0", Offset = "0xA248A0", VA = "0x10A254A0")]
		static Object()
		{
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0xA252F0", Offset = "0xA246F0", VA = "0x10A252F0")]
		private static Object Internal_InstantiateSingle_Injected(Object data, ref Vector3 pos, ref Quaternion rot)
		{
			return null;
		}

		// Token: 0x0400038A RID: 906
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400038A")]
		private IntPtr m_CachedPtr;

		// Token: 0x0400038B RID: 907
		[Token(Token = "0x400038B")]
		internal static int OffsetOfInstanceIDInCPlusPlusObject;

		// Token: 0x0400038C RID: 908
		[Token(Token = "0x400038C")]
		private const string objectIsNullMessage = "The Object you want to instantiate is null.";

		// Token: 0x0400038D RID: 909
		[Token(Token = "0x400038D")]
		private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";
	}
}
