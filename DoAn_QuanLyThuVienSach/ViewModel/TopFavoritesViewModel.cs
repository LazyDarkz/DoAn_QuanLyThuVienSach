using System.Collections.Generic;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
 public class TopFavoriteItem
 {
 public int BookId { get; set; }
 public string Title { get; set; }
 public string CoverImage { get; set; }
 public int FavoriteCount { get; set; }
 }

 public class TopFavoritesViewModel
 {
 public List<TopFavoriteItem> TopMonth { get; set; } = new List<TopFavoriteItem>();
 public List<TopFavoriteItem> TopWeek { get; set; } = new List<TopFavoriteItem>();
 public List<TopFavoriteItem> TopDay { get; set; } = new List<TopFavoriteItem>();
 }
}
