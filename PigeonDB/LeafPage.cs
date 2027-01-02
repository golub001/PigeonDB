using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PigeonDB
{
    internal sealed class LeafPage
    {
        public const int RowsPerPage = Pager.PageSize / Row.Size;
        private readonly byte[] _bytes;
        private const int RowsOffset = 4;
        public bool IsFull { get => NumRows == RowsPerPage; }
        public int NumRows
        {
            get => BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(0, 4));
            set => BinaryPrimitives.WriteInt32LittleEndian(_bytes.AsSpan(0, 4), value);
        }

        public LeafPage(byte[] bytes)
        {
            _bytes = bytes;

        }
        private void MoveRowToNextSlot(int index)
        {
            Row row = Row.Deserialize(GetSpanForIndex(index));
            GetSpanForIndex(index).Clear();
            row.Serialize(GetSpanForIndex(index+1));
        }
        public void AddRow(Row row)
        {
            if (IsFull)
            {
                throw new InvalidOperationException("Page is full");
            }
            int postion = 0;
            for (int i = 0; i < NumRows; i++)
            {
                if (row.Id < Row.Deserialize(GetSpanForIndex(i)).Id)
                {
                    break;
                }
                else
                {
                    postion++;
                }
            }
            for (int i = NumRows - 1; i >= postion; i--)
            {
                MoveRowToNextSlot(i);
            }
            row.Serialize(GetSpanForIndex(postion));
            NumRows += 1;
        }
        public Span<byte> ReturnHalfSpan()
        {
            return _bytes.AsSpan(RowsOffset + (NumRows / 2) * Row.Size, (NumRows - (NumRows / 2)) * Row.Size);
        }
        public void DeleteHalfRows()
        {
            _bytes.AsSpan(RowsOffset + (NumRows / 2) * Row.Size, (NumRows - (NumRows / 2)) * Row.Size).Clear();
            NumRows = (NumRows / 2);
        }
        public static LeafPage CreateNewPage(Span<byte> data)
        {
            var leaf = new LeafPage(new byte[Pager.PageSize]) { NumRows = data.Length / Row.Size };
            data.CopyTo(leaf._bytes.AsSpan(RowsOffset, leaf.NumRows * Row.Size));
            return leaf;
        }
        public IEnumerable<Row> Select(){
            for(int i = 0; i < NumRows; i++)
            {
                yield return Row.Deserialize(GetSpanForIndex(i));
            }    
        }
        public Row? FindRowByIndex(int index)
        {
            if (index < NumRows)
            {
                return Row.Deserialize(GetSpanForIndex(index));
            }
            return null;
        }
        public Row? FindRowById(int id)
        {
            int left = 0, right = NumRows - 1;
            while (left <= right)
            {
                int mid=left+(right-left)/2;
                Row? row = FindRowByIndex(mid);
                if (row == null) return null;
                if(row.Id == id) return row;
                if (row.Id > id)
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            return null;
        }
        public int? FindRowNumber(int id)
        {
            foreach ((int index, Row row) in Select().Index())
            {
                if (row.Id == id)
                {
                    return index;
                }
            }
            return null;
        }
        public void DeleteIndex(int index)
        {
            GetSpanForIndex(index).Clear();
            for(int i = index; i < NumRows-1; i++)
            {
                GetSpanForIndex(i+1).CopyTo(GetSpanForIndex(i));
                GetSpanForIndex(i+1).Clear();

            }
            NumRows--;
        }
        public bool DeleteId(int id)
        {
            int? index= FindRowNumber(id);
            if (index == null) return false;
            DeleteIndex(index.Value);
            return true;
        }
        private Span<byte> GetSpanForIndex(int index)
        {
            if (index > NumRows)
            {
                throw new ArgumentOutOfRangeException("index");
            }
            return _bytes.AsSpan(RowsOffset + index * Row.Size, Row.Size);
        }
    }
}
