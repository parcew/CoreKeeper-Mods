using System;
using MasterFilter.Components;

namespace MasterFilter.Persistence
{
    public static class MultiFilterCodec
    {
        private const byte MagicByte = 0x4D;

        private const int CurrentHeaderSize = 2;
        private const byte CurrentFormatVersion = 2;
        private const int CurrentFilterCount = 6;

        private const int LegacyV1HeaderSize = 1;
        private const int LegacyV1FilterCount = 5;

        private const int BytesPerFilter = sizeof(int) * 3;

        private const int CurrentTotalSize = CurrentHeaderSize + CurrentFilterCount * BytesPerFilter;
        private const int LegacyV1TotalSize = LegacyV1HeaderSize + LegacyV1FilterCount * BytesPerFilter;

        public static byte[] Encode(MultiFilterCD data)
        {
            var bytes = new byte[CurrentTotalSize];
            bytes[0] = MagicByte;
            bytes[1] = CurrentFormatVersion;
            int offset = CurrentHeaderSize;

            WriteFilter(bytes, ref offset, data.filterType0, data.filterObject0, data.filterVariation0);
            WriteFilter(bytes, ref offset, data.filterType1, data.filterObject1, data.filterVariation1);
            WriteFilter(bytes, ref offset, data.filterType2, data.filterObject2, data.filterVariation2);
            WriteFilter(bytes, ref offset, data.filterType3, data.filterObject3, data.filterVariation3);
            WriteFilter(bytes, ref offset, data.filterType4, data.filterObject4, data.filterVariation4);
            WriteFilter(bytes, ref offset, data.filterType5, data.filterObject5, data.filterVariation5);

            return bytes;
        }

        public static bool TryDecode(byte[] bytes, out MultiFilterCD data)
        {
            return TryDecode(bytes, out data, out _);
        }

        public static bool TryDecode(byte[] bytes, out MultiFilterCD data, out bool hasPersistedFilter0)
        {
            data = default;
            hasPersistedFilter0 = false;
            if (bytes == null || bytes.Length == 0) return false;
            if (bytes[0] != MagicByte) return false;

            if (bytes.Length == CurrentTotalSize && bytes[1] == CurrentFormatVersion)
            {
                hasPersistedFilter0 = true;
                return TryDecodeCurrent(bytes, out data);
            }

            if (bytes.Length == LegacyV1TotalSize)
                return TryDecodeLegacyV1(bytes, out data);

            return false;
        }

        private static bool TryDecodeCurrent(byte[] bytes, out MultiFilterCD data)
        {
            data = default;
            int offset = CurrentHeaderSize;
            ReadFilter(bytes, ref offset, out data.filterType0, out data.filterObject0, out data.filterVariation0);
            ReadFilter(bytes, ref offset, out data.filterType1, out data.filterObject1, out data.filterVariation1);
            ReadFilter(bytes, ref offset, out data.filterType2, out data.filterObject2, out data.filterVariation2);
            ReadFilter(bytes, ref offset, out data.filterType3, out data.filterObject3, out data.filterVariation3);
            ReadFilter(bytes, ref offset, out data.filterType4, out data.filterObject4, out data.filterVariation4);
            ReadFilter(bytes, ref offset, out data.filterType5, out data.filterObject5, out data.filterVariation5);
            return true;
        }

        private static bool TryDecodeLegacyV1(byte[] bytes, out MultiFilterCD data)
        {
            data = default;
            int offset = LegacyV1HeaderSize;
            ReadFilter(bytes, ref offset, out data.filterType1, out data.filterObject1, out data.filterVariation1);
            ReadFilter(bytes, ref offset, out data.filterType2, out data.filterObject2, out data.filterVariation2);
            ReadFilter(bytes, ref offset, out data.filterType3, out data.filterObject3, out data.filterVariation3);
            ReadFilter(bytes, ref offset, out data.filterType4, out data.filterObject4, out data.filterVariation4);
            ReadFilter(bytes, ref offset, out data.filterType5, out data.filterObject5, out data.filterVariation5);
            return true;
        }

        private static void WriteFilter(byte[] bytes, ref int offset, FilterType type, ObjectID objectId, int variation)
        {
            BitConverter.GetBytes((int)type).CopyTo(bytes, offset);
            offset += sizeof(int);
            BitConverter.GetBytes((int)objectId).CopyTo(bytes, offset);
            offset += sizeof(int);
            BitConverter.GetBytes(variation).CopyTo(bytes, offset);
            offset += sizeof(int);
        }

        private static void ReadFilter(byte[] bytes, ref int offset, out FilterType type, out ObjectID objectId, out int variation)
        {
            type = (FilterType)BitConverter.ToInt32(bytes, offset);
            offset += sizeof(int);
            objectId = (ObjectID)BitConverter.ToInt32(bytes, offset);
            offset += sizeof(int);
            variation = BitConverter.ToInt32(bytes, offset);
            offset += sizeof(int);
        }
    }
}