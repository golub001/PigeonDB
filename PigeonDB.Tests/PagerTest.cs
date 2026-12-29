namespace PigeonDB.Tests
{
    public class PagerTest
    {
        [Fact]
        public void Save()
        {
            string fileName = Guid.NewGuid().ToString();
            using ( var pager =new Pager(fileName))
            {
                Span<byte> page=pager.GetPage(0);
                page[0] = 25;
                pager.Save();
            }
           using(var pager = new Pager(fileName))
            {
                Span<byte> page = pager.GetPage(0);
                Assert.Equal(25, page[0]);
            }
            File.Delete(fileName + ".bin");
        }
        [Fact]
        public void EmptyFirstPage()
        {
            string fileName = Guid.NewGuid().ToString();
            using (var pager = new Pager(fileName))
            {
                Span<byte> page = pager.GetPage(0);
                Assert.Equal(Pager.PageSize, page.Length);
                Assert.Equal(0,page[0]);
            }
            File.Delete(fileName + ".bin");
        }
        [Fact]
        public void SafeReplace()
        {
            string fileName = Guid.NewGuid().ToString();
            using (var pager = new Pager(fileName))
            {
                Span<byte> page1 = pager.GetPage(0);
                page1[0] = 1;
                Span<byte> page2 = pager.GetPage(1);
                page2[0] = 2;
                pager.Save();
            }
            using (var pager = new Pager(fileName))
            {
                Span<byte> page2 = pager.GetPage(1);
                page2[0] = 3;
                pager.Save();
            }
            using (var pager = new Pager(fileName))
            {
                Span<byte> page1 = pager.GetPage(0);
                Assert.Equal(1, page1[0]);
                Span<byte> page2 = pager.GetPage(1);
                Assert.Equal(3, page2[0]);
            }
            File.Delete(fileName + ".bin");
        }
        [Fact]
        public void WrongIdOfPage()
        {
            string fileName = Guid.NewGuid().ToString();
            using (var pager = new Pager(fileName))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => { pager.GetPage(-1); });
                Assert.Throws<ArgumentOutOfRangeException>(() => { pager.GetPage(Pager.MaxPages); });
            }
            File.Delete(fileName + ".bin");
        }
    }
}
