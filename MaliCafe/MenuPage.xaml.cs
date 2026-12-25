using MaliCafe.Models;

namespace MaliCafe;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
		InitializeComponent();

        MenuList.ItemsSource = new List<Drink>
		{
         new() { Name = "เอสเพรสโซ่", Price = 50 },
    new() { Name = "อเมริกาโน่", Price = 55 },
    new() { Name = "อเมริกาโน่น้ำผึ้ง", Price = 65 },
    new() { Name = "อเมริกาโน่น้ำส้ม", Price = 75 },
    new() { Name = "อเมริกาโน่มะพร้าว", Price = 75 },
    new() { Name = "ลาเต้", Price = 65 },
    new() { Name = "ลาเต้เย็น", Price = 70 },
    new() { Name = "คาปูชิโน่", Price = 65 },
    new() { Name = "มอคค่า S", Price = 70 },
    new() { Name = "มอคค่า M", Price = 80 },
    new() { Name = "มอคค่า L", Price = 90 },
    new() { Name = "มอคค่า XL", Price = 100 },
    new() { Name = "คาราเมลมัคคิอาโต้", Price = 80 },
    new() { Name = "วานิลลาลาเต้", Price = 75 },
    new() { Name = "เฮเซลนัทลาเต้", Price = 75 },
    new() { Name = "ไวท์ช็อกโกแลตมอคค่า", Price = 85 },
    new() { Name = "แฟลตไวท์", Price = 70 },
    new() { Name = "ลองแบล็ค", Price = 60 },
    new() { Name = "โคลด์บริว", Price = 85 },
    new() { Name = "โคลด์บริวน้ำผึ้ง", Price = 95 },

    // Tea
    new() { Name = "ชาไทย", Price = 50 },
    new() { Name = "ชาเขียวนม", Price = 55 },
    new() { Name = "ชาเขียวมัทฉะ", Price = 75 },
    new() { Name = "มัทฉะลาเต้", Price = 85 },
    new() { Name = "มัทฉะน้ำผึ้ง", Price = 80 },
    new() { Name = "ชาเอิร์ลเกรย์", Price = 60 },
    new() { Name = "ชาพีช", Price = 55 },
    new() { Name = "ชามะนาว", Price = 50 },
    new() { Name = "ชาแอปเปิ้ล", Price = 55 },
    new() { Name = "ชากุหลาบ", Price = 65 },
    new() { Name = "ชานมไต้หวัน", Price = 55 },
    new() { Name = "ชานมบราวน์ชูการ์", Price = 65 },
    new() { Name = "ชาอู่หลง", Price = 60 },
    new() { Name = "ชาคาโมมายล์", Price = 65 },
    new() { Name = "ชาลิ้นจี่", Price = 60 },

    // Milk & Chocolate
    new() { Name = "โกโก้", Price = 55 },
    new() { Name = "โกโก้เข้มข้น", Price = 65 },
    new() { Name = "ช็อกโกแลตเย็น", Price = 60 },
    new() { Name = "นมสด", Price = 45 },
    new() { Name = "นมสดคาราเมล", Price = 55 },
    new() { Name = "นมสดน้ำผึ้ง", Price = 55 },
    new() { Name = "นมชมพู", Price = 50 },
    new() { Name = "นมสดบราวน์ชูการ์", Price = 60 },
    new() { Name = "นมสดวานิลลา", Price = 55 },
    new() { Name = "โอวัลติน", Price = 50 },
    new() { Name = "ไมโล", Price = 50 },
    new() { Name = "นมมิ้นต์", Price = 55 },
    new() { Name = "ดาร์กช็อกโกแลต", Price = 75 },
    new() { Name = "ช็อกโกแลตมิ้นต์", Price = 70 },
    new() { Name = "นมกล้วย", Price = 55 },

    // Soda & Italian Soda
    new() { Name = "แดงโซดา", Price = 45 },
    new() { Name = "เขียวโซดา", Price = 45 },
    new() { Name = "บลูฮาวายโซดา", Price = 50 },
    new() { Name = "สตรอว์เบอร์รีโซดา", Price = 50 },
    new() { Name = "ลิ้นจี่โซดา", Price = 50 },
    new() { Name = "กีวีโซดา", Price = 50 },
    new() { Name = "แอปเปิ้ลโซดา", Price = 50 },
    new() { Name = "พีชโซดา", Price = 50 },
    new() { Name = "เลมอนโซดา", Price = 55 },
    new() { Name = "น้ำผึ้งมะนาวโซดา", Price = 60 },
    new() { Name = "ยูซุโซดา", Price = 70 },
    new() { Name = "องุ่นโซดา", Price = 50 },
    new() { Name = "เสาวรสโซดา", Price = 55 },
    new() { Name = "บลูเบอร์รีโซดา", Price = 55 },
    new() { Name = "ส้มโซดา", Price = 50 },

    // Smoothie & Frappe
    new() { Name = "สตรอว์เบอร์รีปั่น", Price = 65 },
    new() { Name = "มะม่วงปั่น", Price = 65 },
    new() { Name = "กล้วยปั่น", Price = 55 },
    new() { Name = "แตงโมปั่น", Price = 55 },
    new() { Name = "กีวีปั่น", Price = 65 },
    new() { Name = "บลูเบอร์รีปั่น", Price = 70 },
    new() { Name = "มิกซ์เบอร์รีปั่น", Price = 75 },
    new() { Name = "อะโวคาโดปั่น", Price = 80 },
    new() { Name = "มะพร้าวปั่น", Price = 65 },
    new() { Name = "เสาวรสปั่น", Price = 65 },
    new() { Name = "โกโก้ปั่น", Price = 65 },
    new() { Name = "ชาไทยปั่น", Price = 60 },
    new() { Name = "ชาเขียวปั่น", Price = 65 },
    new() { Name = "กาแฟปั่น", Price = 70 },
    new() { Name = "คาราเมลกาแฟปั่น", Price = 80 },

    // Bakery & Dessert
    new() { Name = "ครัวซองต์เนยสด", Price = 65 },
    new() { Name = "ครัวซองต์ช็อกโกแลต", Price = 85 },
    new() { Name = "ครัวซองต์อัลมอนด์", Price = 95 },
    new() { Name = "เค้กช็อกโกแลต", Price = 90 },
    new() { Name = "เค้กสตรอว์เบอร์รี", Price = 95 },
    new() { Name = "ชีสเค้ก", Price = 100 },
    new() { Name = "บลูเบอร์รีชีสเค้ก", Price = 110 },
    new() { Name = "บราวนี่", Price = 55 },
    new() { Name = "คุกกี้ช็อกโกแลตชิป", Price = 45 },
    new() { Name = "วาฟเฟิล", Price = 75 },
    new() { Name = "แพนเค้ก", Price = 85 },
    new() { Name = "โทสต์น้ำผึ้ง", Price = 95 },
    new() { Name = "ช็อกโกแลตลาวา", Price = 105 },
    new() { Name = "เค้กเรดเวลเวท", Price = 100 },
    new() { Name = "ทิรามิสุ", Price = 110 }
        };
    }
}