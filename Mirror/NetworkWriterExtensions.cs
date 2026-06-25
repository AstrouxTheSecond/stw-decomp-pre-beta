using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200005B RID: 91
	[Token(Token = "0x2000049")]
	public static class NetworkWriterExtensions
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x625EA0", Offset = "0x6252A0", VA = "0x10625EA0")]
		public static void WriteByte(this NetworkWriter writer, byte value)
		{
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x625E50", Offset = "0x625250", VA = "0x10625E50")]
		public static void WriteByteNullable(this NetworkWriter writer, byte? value)
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x627990", Offset = "0x626D90", VA = "0x10627990")]
		public static void WriteSByte(this NetworkWriter writer, sbyte value)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x6278C0", Offset = "0x626CC0", VA = "0x106278C0")]
		public static void WriteSByteNullable(this NetworkWriter writer, sbyte? value)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x626250", Offset = "0x625650", VA = "0x10626250")]
		public static void WriteChar(this NetworkWriter writer, char value)
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x6261E0", Offset = "0x6255E0", VA = "0x106261E0")]
		public static void WriteCharNullable(this NetworkWriter writer, char? value)
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x625DE0", Offset = "0x6251E0", VA = "0x10625DE0")]
		public static void WriteBool(this NetworkWriter writer, bool value)
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x625D50", Offset = "0x625150", VA = "0x10625D50")]
		public static void WriteBoolNullable(this NetworkWriter writer, bool? value)
		{
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x627AD0", Offset = "0x626ED0", VA = "0x10627AD0")]
		public static void WriteShort(this NetworkWriter writer, short value)
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x627A00", Offset = "0x626E00", VA = "0x10627A00")]
		public static void WriteShortNullable(this NetworkWriter writer, short? value)
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x6284D0", Offset = "0x6278D0", VA = "0x106284D0")]
		public static void WriteUShort(this NetworkWriter writer, ushort value)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x628480", Offset = "0x627880", VA = "0x10628480")]
		public static void WriteUShortNullable(this NetworkWriter writer, ushort? value)
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x626CC0", Offset = "0x6260C0", VA = "0x10626CC0")]
		public static void WriteInt(this NetworkWriter writer, int value)
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x626BF0", Offset = "0x625FF0", VA = "0x10626BF0")]
		public static void WriteIntNullable(this NetworkWriter writer, int? value)
		{
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x6282B0", Offset = "0x6276B0", VA = "0x106282B0")]
		public static void WriteUInt(this NetworkWriter writer, uint value)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x6281E0", Offset = "0x6275E0", VA = "0x106281E0")]
		public static void WriteUIntNullable(this NetworkWriter writer, uint? value)
		{
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x626E10", Offset = "0x626210", VA = "0x10626E10")]
		public static void WriteLong(this NetworkWriter writer, long value)
		{
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x626D30", Offset = "0x626130", VA = "0x10626D30")]
		public static void WriteLongNullable(this NetworkWriter writer, long? value)
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x628400", Offset = "0x627800", VA = "0x10628400")]
		public static void WriteULong(this NetworkWriter writer, ulong value)
		{
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x628320", Offset = "0x627720", VA = "0x10628320")]
		public static void WriteULongNullable(this NetworkWriter writer, ulong? value)
		{
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x6268E0", Offset = "0x625CE0", VA = "0x106268E0")]
		public static void WriteFloat(this NetworkWriter writer, float value)
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x626800", Offset = "0x625C00", VA = "0x10626800")]
		public static void WriteFloatNullable(this NetworkWriter writer, float? value)
		{
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x626790", Offset = "0x625B90", VA = "0x10626790")]
		public static void WriteDouble(this NetworkWriter writer, double value)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x6266A0", Offset = "0x625AA0", VA = "0x106266A0")]
		public static void WriteDoubleNullable(this NetworkWriter writer, double? value)
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x626630", Offset = "0x625A30", VA = "0x10626630")]
		public static void WriteDecimal(this NetworkWriter writer, decimal value)
		{
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x626550", Offset = "0x625950", VA = "0x10626550")]
		public static void WriteDecimalNullable(this NetworkWriter writer, decimal? value)
		{
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x627CD0", Offset = "0x6270D0", VA = "0x10627CD0")]
		public static void WriteString(this NetworkWriter writer, string value)
		{
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x625F10", Offset = "0x625310", VA = "0x10625F10")]
		public static void WriteBytesAndSizeSegment(this NetworkWriter writer, ArraySegment<byte> buffer)
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x626010", Offset = "0x625410", VA = "0x10626010")]
		public static void WriteBytesAndSize(this NetworkWriter writer, byte[] buffer)
		{
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x626100", Offset = "0x625500", VA = "0x10626100")]
		public static void WriteBytesAndSize(this NetworkWriter writer, byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x2EAD70", Offset = "0x2EA170", VA = "0x102EAD70")]
		public static void WriteArraySegment<T>(this NetworkWriter writer, ArraySegment<T> segment)
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x6287C0", Offset = "0x627BC0", VA = "0x106287C0")]
		public static void WriteVector2(this NetworkWriter writer, Vector2 value)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x6286E0", Offset = "0x627AE0", VA = "0x106286E0")]
		public static void WriteVector2Nullable(this NetworkWriter writer, Vector2? value)
		{
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x628AA0", Offset = "0x627EA0", VA = "0x10628AA0")]
		public static void WriteVector3(this NetworkWriter writer, Vector3 value)
		{
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x6289B0", Offset = "0x627DB0", VA = "0x106289B0")]
		public static void WriteVector3Nullable(this NetworkWriter writer, Vector3? value)
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x628C00", Offset = "0x628000", VA = "0x10628C00")]
		public static void WriteVector4(this NetworkWriter writer, Vector4 value)
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x628B20", Offset = "0x627F20", VA = "0x10628B20")]
		public static void WriteVector4Nullable(this NetworkWriter writer, Vector4? value)
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x628660", Offset = "0x627A60", VA = "0x10628660")]
		public static void WriteVector2Int(this NetworkWriter writer, Vector2Int value)
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x628580", Offset = "0x627980", VA = "0x10628580")]
		public static void WriteVector2IntNullable(this NetworkWriter writer, Vector2Int? value)
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x628930", Offset = "0x627D30", VA = "0x10628930")]
		public static void WriteVector3Int(this NetworkWriter writer, Vector3Int value)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x628840", Offset = "0x627C40", VA = "0x10628840")]
		public static void WriteVector3IntNullable(this NetworkWriter writer, Vector3Int? value)
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0x6264E0", Offset = "0x6258E0", VA = "0x106264E0")]
		public static void WriteColor(this NetworkWriter writer, Color value)
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x626400", Offset = "0x625800", VA = "0x10626400")]
		public static void WriteColorNullable(this NetworkWriter writer, Color? value)
		{
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x626390", Offset = "0x625790", VA = "0x10626390")]
		public static void WriteColor32(this NetworkWriter writer, Color32 value)
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x6262C0", Offset = "0x6256C0", VA = "0x106262C0")]
		public static void WriteColor32Nullable(this NetworkWriter writer, Color32? value)
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x627580", Offset = "0x626980", VA = "0x10627580")]
		public static void WriteQuaternion(this NetworkWriter writer, Quaternion value)
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x6274A0", Offset = "0x6268A0", VA = "0x106274A0")]
		public static void WriteQuaternionNullable(this NetworkWriter writer, Quaternion? value)
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x627850", Offset = "0x626C50", VA = "0x10627850")]
		public static void WriteRect(this NetworkWriter writer, Rect value)
		{
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x627770", Offset = "0x626B70", VA = "0x10627770")]
		public static void WriteRectNullable(this NetworkWriter writer, Rect? value)
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x627430", Offset = "0x626830", VA = "0x10627430")]
		public static void WritePlane(this NetworkWriter writer, Plane value)
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x627350", Offset = "0x626750", VA = "0x10627350")]
		public static void WritePlaneNullable(this NetworkWriter writer, Plane? value)
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x6276F0", Offset = "0x626AF0", VA = "0x106276F0")]
		public static void WriteRay(this NetworkWriter writer, Ray value)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x6275F0", Offset = "0x6269F0", VA = "0x106275F0")]
		public static void WriteRayNullable(this NetworkWriter writer, Ray? value)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x626FA0", Offset = "0x6263A0", VA = "0x10626FA0")]
		public static void WriteMatrix4x4(this NetworkWriter writer, Matrix4x4 value)
		{
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x626E90", Offset = "0x626290", VA = "0x10626E90")]
		public static void WriteMatrix4x4Nullable(this NetworkWriter writer, Matrix4x4? value)
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x626B90", Offset = "0x625F90", VA = "0x10626B90")]
		public static void WriteGuid(this NetworkWriter writer, Guid value)
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x626A90", Offset = "0x625E90", VA = "0x10626A90")]
		public static void WriteGuidNullable(this NetworkWriter writer, Guid? value)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x6271D0", Offset = "0x6265D0", VA = "0x106271D0")]
		public static void WriteNetworkIdentity(this NetworkWriter writer, NetworkIdentity value)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x627030", Offset = "0x626430", VA = "0x10627030")]
		public static void WriteNetworkBehaviour(this NetworkWriter writer, NetworkBehaviour value)
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x628080", Offset = "0x627480", VA = "0x10628080")]
		public static void WriteTransform(this NetworkWriter writer, Transform value)
		{
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C1")]
		[Address(RVA = "0x626950", Offset = "0x625D50", VA = "0x10626950")]
		public static void WriteGameObject(this NetworkWriter writer, GameObject value)
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x2EAE80", Offset = "0x2EA280", VA = "0x102EAE80")]
		public static void WriteList<T>(this NetworkWriter writer, List<T> list)
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x2EADF0", Offset = "0x2EA1F0", VA = "0x102EADF0")]
		public static void WriteArray<T>(this NetworkWriter writer, T[] array)
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x628540", Offset = "0x627940", VA = "0x10628540")]
		public static void WriteUri(this NetworkWriter writer, Uri uri)
		{
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x627EA0", Offset = "0x6272A0", VA = "0x10627EA0")]
		public static void WriteTexture2D(this NetworkWriter writer, Texture2D texture2D)
		{
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x627B40", Offset = "0x626F40", VA = "0x10627B40")]
		public static void WriteSprite(this NetworkWriter writer, Sprite sprite)
		{
		}

		// Token: 0x0200005C RID: 92
		[Token(Token = "0x200007F")]
		[StructLayout(2)]
		internal struct UIntDouble
		{
			// Token: 0x04000119 RID: 281
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000164")]
			public double doubleValue;

			// Token: 0x0400011A RID: 282
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000165")]
			public ulong longValue;
		}
	}
}
