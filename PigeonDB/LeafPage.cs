using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PigeonDB
{
    internal sealed class LeafPage
    {
        public const int RowsPerPage = Pager.PageSize / Row.Size;
        private readonly byte[] _bytes;
        private const int RowsOffset= 4;
        public bool IsFull { get => NumRows == RowsPerPage;}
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
            Row row=Row.Deserialize(_bytes.AsSpan(RowsOffset+index*Row.Size,Row.Size));
            _bytes.AsSpan(RowsOffset + index * Row.Size, Row.Size).Clear();
            row.Serialize(_bytes.AsSpan(RowsOffset + (index + 1) * Row.Size, Row.Size));
        }
        public void AddRow(Row row)
        {
            if (IsFull)
            {
                throw new InvalidOperationException("Page is full");
            }
            int postion = 0;
            for(int i = 0; i < NumRows; i++)
            {
                if (row.Id < Row.Deserialize(_bytes.AsSpan(RowsOffset + i * Row.Size, Row.Size)).Id)
                {
                    break;
                }
                else
                {
                    postion++;
                }
            }
            for(int i = NumRows - 1; i >= postion; i--)
            {
                MoveRowToNextSlot(i);
            }
            row.Serialize(_bytes.AsSpan(RowsOffset + postion * Row.Size, Row.Size));
            NumRows += 1;
        }
    }
}
