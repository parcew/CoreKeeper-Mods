using Unity.Entities;

namespace PouchExpansion.Components
{
    public struct PouchIndexList
    {
        public int i0, i1, i2, i3, i4, i5, i6, i7;
        public int i8, i9, i10, i11, i12, i13, i14;

        public int Length => 15;

        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return i0;
                    case 1: return i1;
                    case 2: return i2;
                    case 3: return i3;
                    case 4: return i4;
                    case 5: return i5;
                    case 6: return i6;
                    case 7: return i7;
                    case 8: return i8;
                    case 9: return i9;
                    case 10: return i10;
                    case 11: return i11;
                    case 12: return i12;
                    case 13: return i13;
                    case 14: return i14;
                    default: return -1;
                }
            }
            set
            {
                switch (index)
                {
                    case 0: i0 = value; break;
                    case 1: i1 = value; break;
                    case 2: i2 = value; break;
                    case 3: i3 = value; break;
                    case 4: i4 = value; break;
                    case 5: i5 = value; break;
                    case 6: i6 = value; break;
                    case 7: i7 = value; break;
                    case 8: i8 = value; break;
                    case 9: i9 = value; break;
                    case 10: i10 = value; break;
                    case 11: i11 = value; break;
                    case 12: i12 = value; break;
                    case 13: i13 = value; break;
                    case 14: i14 = value; break;
                }
            }
        }

        public void SetAll(int value)
        {
            i0 = i1 = i2 = i3 = i4 = i5 = i6 = i7 = value;
            i8 = i9 = i10 = i11 = i12 = i13 = i14 = value;
        }
    }

    public struct PouchExpansionSlotsData : IComponentData
    {
        public PouchIndexList EquipSlotIndices;
        public PouchIndexList ContentInventoryIndices;
    }
}