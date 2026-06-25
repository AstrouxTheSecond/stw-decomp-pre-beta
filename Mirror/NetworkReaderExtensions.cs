using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200004F RID: 79
	[Token(Token = "0x2000040")]
	public static class NetworkReaderExtensions
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x619D70", Offset = "0x619170", VA = "0x10619D70")]
		public static byte ReadByte(this NetworkReader reader)
		{
			return 0;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x619CC0", Offset = "0x6190C0", VA = "0x10619CC0")]
		public static byte? ReadByteNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x61BFD0", Offset = "0x61B3D0", VA = "0x1061BFD0")]
		public static sbyte ReadSByte(this NetworkReader reader)
		{
			return 0;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x61BF20", Offset = "0x61B320", VA = "0x1061BF20")]
		public static sbyte? ReadSByteNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x61A170", Offset = "0x619570", VA = "0x1061A170")]
		public static char ReadChar(this NetworkReader reader)
		{
			return '\0';
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x61A0A0", Offset = "0x6194A0", VA = "0x1061A0A0")]
		public static char? ReadCharNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x619C70", Offset = "0x619070", VA = "0x10619C70")]
		public static bool ReadBool(this NetworkReader reader)
		{
			return default(bool);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x619B70", Offset = "0x618F70", VA = "0x10619B70")]
		public static bool? ReadBoolNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x61C1C0", Offset = "0x61B5C0", VA = "0x1061C1C0")]
		public static short ReadShort(this NetworkReader reader)
		{
			return 0;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x61C120", Offset = "0x61B520", VA = "0x1061C120")]
		public static short? ReadShortNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x61C1C0", Offset = "0x61B5C0", VA = "0x1061C1C0")]
		public static ushort ReadUShort(this NetworkReader reader)
		{
			return 0;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x61CC70", Offset = "0x61C070", VA = "0x1061CC70")]
		public static ushort? ReadUShortNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x61AEA0", Offset = "0x61A2A0", VA = "0x1061AEA0")]
		public static int ReadInt(this NetworkReader reader)
		{
			return 0;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x61ADF0", Offset = "0x61A1F0", VA = "0x1061ADF0")]
		public static int? ReadIntNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x61C920", Offset = "0x61BD20", VA = "0x1061C920")]
		public static uint ReadUInt(this NetworkReader reader)
		{
			return 0U;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x61C870", Offset = "0x61BC70", VA = "0x1061C870")]
		public static uint? ReadUIntNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x61B0A0", Offset = "0x61A4A0", VA = "0x1061B0A0")]
		public static long ReadLong(this NetworkReader reader)
		{
			return 0L;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x61AFF0", Offset = "0x61A3F0", VA = "0x1061AFF0")]
		public static long? ReadLongNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x61CB20", Offset = "0x61BF20", VA = "0x1061CB20")]
		public static ulong ReadULong(this NetworkReader reader)
		{
			return 0UL;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x61CA70", Offset = "0x61BE70", VA = "0x1061CA70")]
		public static ulong? ReadULongNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x61AB00", Offset = "0x619F00", VA = "0x1061AB00")]
		public static float ReadFloat(this NetworkReader reader)
		{
			return 0f;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x61AA30", Offset = "0x619E30", VA = "0x1061AA30")]
		public static float? ReadFloatNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x61A8E0", Offset = "0x619CE0", VA = "0x1061A8E0")]
		public static double ReadDouble(this NetworkReader reader)
		{
			return 0.0;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x61A810", Offset = "0x619C10", VA = "0x1061A810")]
		public static double? ReadDoubleNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x61A6C0", Offset = "0x619AC0", VA = "0x1061A6C0")]
		public static decimal ReadDecimal(this NetworkReader reader)
		{
			return 0m;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x61A5E0", Offset = "0x6199E0", VA = "0x1061A5E0")]
		public static decimal? ReadDecimalNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x61C5D0", Offset = "0x61B9D0", VA = "0x1061C5D0")]
		public static string ReadString(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x619E60", Offset = "0x619260", VA = "0x10619E60")]
		public static byte[] ReadBytesAndSize(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x619EF0", Offset = "0x6192F0", VA = "0x10619EF0")]
		public static byte[] ReadBytes(this NetworkReader reader, int count)
		{
			return null;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x619DB0", Offset = "0x6191B0", VA = "0x10619DB0")]
		public static ArraySegment<byte> ReadBytesAndSizeSegment(this NetworkReader reader)
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x61D180", Offset = "0x61C580", VA = "0x1061D180")]
		public static Vector2 ReadVector2(this NetworkReader reader)
		{
			return default(Vector2);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x61D0B0", Offset = "0x61C4B0", VA = "0x1061D0B0")]
		public static Vector2? ReadVector2Nullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x61D5E0", Offset = "0x61C9E0", VA = "0x1061D5E0")]
		public static Vector3 ReadVector3(this NetworkReader reader)
		{
			return default(Vector3);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x61D510", Offset = "0x61C910", VA = "0x1061D510")]
		public static Vector3? ReadVector3Nullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x61D820", Offset = "0x61CC20", VA = "0x1061D820")]
		public static Vector4 ReadVector4(this NetworkReader reader)
		{
			return default(Vector4);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x61D740", Offset = "0x61CB40", VA = "0x1061D740")]
		public static Vector4? ReadVector4Nullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x61CF60", Offset = "0x61C360", VA = "0x1061CF60")]
		public static Vector2Int ReadVector2Int(this NetworkReader reader)
		{
			return default(Vector2Int);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x61CE90", Offset = "0x61C290", VA = "0x1061CE90")]
		public static Vector2Int? ReadVector2IntNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x61D3B0", Offset = "0x61C7B0", VA = "0x1061D3B0")]
		public static Vector3Int ReadVector3Int(this NetworkReader reader)
		{
			return default(Vector3Int);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x61D2E0", Offset = "0x61C6E0", VA = "0x1061D2E0")]
		public static Vector3Int? ReadVector3IntNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x61A490", Offset = "0x619890", VA = "0x1061A490")]
		public static Color ReadColor(this NetworkReader reader)
		{
			return default(Color);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x61A3B0", Offset = "0x6197B0", VA = "0x1061A3B0")]
		public static Color? ReadColorNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x61A260", Offset = "0x619660", VA = "0x1061A260")]
		public static Color32 ReadColor32(this NetworkReader reader)
		{
			return default(Color32);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x61A1B0", Offset = "0x6195B0", VA = "0x1061A1B0")]
		public static Color32? ReadColor32Nullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x61B940", Offset = "0x61AD40", VA = "0x1061B940")]
		public static Quaternion ReadQuaternion(this NetworkReader reader)
		{
			return default(Quaternion);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x61B860", Offset = "0x61AC60", VA = "0x1061B860")]
		public static Quaternion? ReadQuaternionNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x61BDD0", Offset = "0x61B1D0", VA = "0x1061BDD0")]
		public static Rect ReadRect(this NetworkReader reader)
		{
			return default(Rect);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x61BCF0", Offset = "0x61B0F0", VA = "0x1061BCF0")]
		public static Rect? ReadRectNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x61B710", Offset = "0x61AB10", VA = "0x1061B710")]
		public static Plane ReadPlane(this NetworkReader reader)
		{
			return default(Plane);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x61B630", Offset = "0x61AA30", VA = "0x1061B630")]
		public static Plane? ReadPlaneNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x61BB90", Offset = "0x61AF90", VA = "0x1061BB90")]
		public static Ray ReadRay(this NetworkReader reader)
		{
			return default(Ray);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002E20 File Offset: 0x00001020
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x61BA90", Offset = "0x61AE90", VA = "0x1061BA90")]
		public static Ray? ReadRayNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x6000200")]
		[Address(RVA = "0x61B320", Offset = "0x61A720", VA = "0x1061B320")]
		public static Matrix4x4 ReadMatrix4x4(this NetworkReader reader)
		{
			return default(Matrix4x4);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x6000201")]
		[Address(RVA = "0x61B1F0", Offset = "0x61A5F0", VA = "0x1061B1F0")]
		public static Matrix4x4? ReadMatrix4x4Nullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x6000202")]
		[Address(RVA = "0x61ADC0", Offset = "0x61A1C0", VA = "0x1061ADC0")]
		public static Guid ReadGuid(this NetworkReader reader)
		{
			return default(Guid);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x6000203")]
		[Address(RVA = "0x61ACE0", Offset = "0x61A0E0", VA = "0x1061ACE0")]
		public static Guid? ReadGuidNullable(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000204")]
		[Address(RVA = "0x61B600", Offset = "0x61AA00", VA = "0x1061B600")]
		public static NetworkIdentity ReadNetworkIdentity(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x61B510", Offset = "0x61A910", VA = "0x1061B510")]
		public static NetworkBehaviour ReadNetworkBehaviour(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x271AC0", Offset = "0x270EC0", VA = "0x10271AC0")]
		public static T ReadNetworkBehaviour<T>(this NetworkReader reader) where T : NetworkBehaviour
		{
			return null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x61B490", Offset = "0x61A890", VA = "0x1061B490")]
		public static NetworkBehaviourSyncVar ReadNetworkBehaviourSyncVar(this NetworkReader reader)
		{
			return default(NetworkBehaviourSyncVar);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x61C7E0", Offset = "0x61BBE0", VA = "0x1061C7E0")]
		public static Transform ReadTransform(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x61AC50", Offset = "0x61A050", VA = "0x1061AC50")]
		public static GameObject ReadGameObject(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x308A90", Offset = "0x307E90", VA = "0x10308A90")]
		public static List<T> ReadList<T>(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xBE1860", Offset = "0xBE0C60", VA = "0x10BE1860")]
		public static T[] ReadArray<T>(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x61CD10", Offset = "0x61C110", VA = "0x1061CD10")]
		public static Uri ReadUri(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x61C6F0", Offset = "0x61BAF0", VA = "0x1061C6F0")]
		public static Texture2D ReadTexture2D(this NetworkReader reader)
		{
			return null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x61C200", Offset = "0x61B600", VA = "0x1061C200")]
		public static Sprite ReadSprite(this NetworkReader reader)
		{
			return null;
		}
	}
}
