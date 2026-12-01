using Unity.Entities;

namespace PouchLite.Components
{
    public struct PouchIndexList
    {
        public int i0, i1, i2, i3, i4, i5, i6, i7;

        public int Length => 8;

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
                }
            }
        }

        public void SetAll(int value)
        {
            i0 = i1 = i2 = i3 = i4 = i5 = i6 = i7 = value;
        }
    }

    public struct PouchLiteSlotsData : IComponentData
    {
        public PouchIndexList EquipSlotIndices;
        public PouchIndexList ContentInventoryIndices;
    }
}