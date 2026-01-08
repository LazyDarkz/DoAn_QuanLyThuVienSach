using DoAn_QuanLyThuVienSach.Models;
using System.Collections.Generic;

namespace DoAn_QuanLyThuVienSach.ViewModel
{
 public class BookReaderViewModel
 {
 public Book Book { get; set; } = new Book();

 // PDF path (if available)
 public string? PdfPath { get; set; }

 // Image pages (e.g. /uploads/books/pages/{bookId}/page1.jpg)
 public List<string> PageImages { get; set; } = new List<string>();

 // Trạng thái yêu thích của người dùng hiện tại
 public bool IsFavorited { get; set; }
 }
}
