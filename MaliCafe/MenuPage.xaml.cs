using MaliCafe.Models;
using System.Collections.ObjectModel;

namespace MaliCafe;

public partial class MenuPage : ContentPage
{

    private readonly List<Drink> menus;
    public MenuPage()
    {
        InitializeComponent();


        menus = GetDrinks();
        MenuList.ItemsSource = menus;


    }

    private List<Drink> GetDrinks()
    {
        return  new List<Drink>
        {
            new() { Name = "เอสเพรสโซ่", Price = 50, Image = "espresso.png" },
            new() { Name = "อเมริกาโน่", Price = 55, Image = "americano.png" },
            new() { Name = "อเมริกาโน่น้ำผึ้ง", Price = 65, Image = "americano_honey.png" },
            new() { Name = "อเมริกาโน่น้ำส้ม", Price = 75, Image = "americano_orange.png" },
            new() { Name = "อเมริกาโน่มะพร้าว", Price = 75, Image = "americano_coconut.png" },
            new() { Name = "ลาเต้", Price = 65, Image = "latte.png" },
            new() { Name = "ลาเต้เย็น", Price = 70, Image = "iced_latte.png" },
            new() { Name = "คาปูชิโน่", Price = 65, Image = "cappuccino.png" },
            new() { Name = "มอคค่า S", Price = 70, Image = "mocha_s.png" },
            new() { Name = "มอคค่า M", Price = 80, Image = "mocha_m.png" },
            new() { Name = "มอคค่า L", Price = 90, Image = "mocha_l.png" },
            new() { Name = "มอคค่า XL", Price = 100, Image = "mocha_xl.png" },
            new() { Name = "คาราเมลมัคคิอาโต้", Price = 80, Image = "caramel_macchiato.png" },
            new() { Name = "วานิลลาลาเต้", Price = 75, Image = "vanilla_latte.png" },
            new() { Name = "เฮเซลนัทลาเต้", Price = 75, Image = "hazelnut_latte.png" },
            new() { Name = "ไวท์ช็อกโกแลตมอคค่า", Price = 85, Image = "white_chocolate_mocha.png" },
            new() { Name = "แฟลตไวท์", Price = 70, Image = "flat_white.png" },
            new() { Name = "ลองแบล็ค", Price = 60, Image = "long_black.png" },
            new() { Name = "โคลด์บริว", Price = 85, Image = "cold_brew.png" },
            new() { Name = "โคลด์บริวน้ำผึ้ง", Price = 95, Image = "cold_brew_honey.png" },

            // Tea
            new() { Name = "ชาไทย", Price = 50, Image = "thai_tea.png" },
            new() { Name = "ชาเขียวนม", Price = 55, Image = "green_milk_tea.png" },
            new() { Name = "ชาเขียวมัทฉะ", Price = 75, Image = "matcha_green_tea.png" },
            new() { Name = "มัทฉะลาเต้", Price = 85, Image = "matcha_latte.png" },
            new() { Name = "มัทฉะน้ำผึ้ง", Price = 80, Image = "matcha_honey.png" },
            new() { Name = "ชาเอิร์ลเกรย์", Price = 60, Image = "earl_grey.png" },
            new() { Name = "ชาพีช", Price = 55, Image = "peach_tea.png" },
            new() { Name = "ชามะนาว", Price = 50, Image = "lemon_tea.png" },
            new() { Name = "ชาแอปเปิ้ล", Price = 55, Image = "apple_tea.png" },
            new() { Name = "ชากุหลาบ", Price = 65, Image = "rose_tea.png" },
            new() { Name = "ชานมไต้หวัน", Price = 55, Image = "taiwan_milk_tea.png" },
            new() { Name = "ชานมบราวน์ชูการ์", Price = 65, Image = "brown_sugar_milk_tea.png" },
            new() { Name = "ชาอู่หลง", Price = 60, Image = "oolong_tea.png" },
            new() { Name = "ชาคาโมมายล์", Price = 65, Image = "chamomile_tea.png" },
            new() { Name = "ชาลิ้นจี่", Price = 60, Image = "lychee_tea.png" },

            // Milk & Chocolate
            new() { Name = "โกโก้", Price = 55, Image = "cocoa.png" },
            new() { Name = "โกโก้เข้มข้น", Price = 65, Image = "rich_cocoa.png" },
            new() { Name = "ช็อกโกแลตเย็น", Price = 60, Image = "iced_chocolate.png" },
            new() { Name = "นมสด", Price = 45, Image = "fresh_milk.png" },
            new() { Name = "นมสดคาราเมล", Price = 55, Image = "caramel_milk.png" },
            new() { Name = "นมสดน้ำผึ้ง", Price = 55, Image = "honey_milk.png" },
            new() { Name = "นมชมพู", Price = 50, Image = "pink_milk.png" },
            new() { Name = "นมสดบราวน์ชูการ์", Price = 60, Image = "brown_sugar_milk.png" },
            new() { Name = "นมสดวานิลลา", Price = 55, Image = "vanilla_milk.png" },
            new() { Name = "โอวัลติน", Price = 50, Image = "ovaltine.png" },
            new() { Name = "ไมโล", Price = 50, Image = "milo.png" },
            new() { Name = "นมมิ้นต์", Price = 55, Image = "mint_milk.png" },
            new() { Name = "ดาร์กช็อกโกแลต", Price = 75, Image = "dark_chocolate.png" },
            new() { Name = "ช็อกโกแลตมิ้นต์", Price = 70, Image = "mint_chocolate.png" },
            new() { Name = "นมกล้วย", Price = 55, Image = "banana_milk.png" },

            // Soda & Italian Soda
            new() { Name = "แดงโซดา", Price = 45, Image = "red_soda.png" },
            new() { Name = "เขียวโซดา", Price = 45, Image = "green_soda.png" },
            new() { Name = "บลูฮาวายโซดา", Price = 50, Image = "blue_hawaii_soda.png" },
            new() { Name = "สตรอว์เบอร์รีโซดา", Price = 50, Image = "strawberry_soda.png" },
            new() { Name = "ลิ้นจี่โซดา", Price = 50, Image = "lychee_soda.png" },
            new() { Name = "กีวีโซดา", Price = 50, Image = "kiwi_soda.png" },
            new() { Name = "แอปเปิ้ลโซดา", Price = 50, Image = "apple_soda.png" },
            new() { Name = "พีชโซดา", Price = 50, Image = "peach_soda.png" },
            new() { Name = "เลมอนโซดา", Price = 55, Image = "lemon_soda.png" },
            new() { Name = "น้ำผึ้งมะนาวโซดา", Price = 60, Image = "honey_lemon_soda.png" },
            new() { Name = "ยูซุโซดา", Price = 70, Image = "yuzu_soda.png" },
            new() { Name = "องุ่นโซดา", Price = 50, Image = "grape_soda.png" },
            new() { Name = "เสาวรสโซดา", Price = 55, Image = "passion_fruit_soda.png" },
            new() { Name = "บลูเบอร์รีโซดา", Price = 55, Image = "blueberry_soda.png" },
            new() { Name = "ส้มโซดา", Price = 50, Image = "orange_soda.png" },

            // Smoothie & Frappe
            new() { Name = "สตรอว์เบอร์รีปั่น", Price = 65, Image = "strawberry_smoothie.png" },
            new() { Name = "มะม่วงปั่น", Price = 65, Image = "mango_smoothie.png" },
            new() { Name = "กล้วยปั่น", Price = 55, Image = "banana_smoothie.png" },
            new() { Name = "แตงโมปั่น", Price = 55, Image = "watermelon_smoothie.png" },
            new() { Name = "กีวีปั่น", Price = 65, Image = "kiwi_smoothie.png" },
            new() { Name = "บลูเบอร์รีปั่น", Price = 70, Image = "blueberry_smoothie.png" },
            new() { Name = "มิกซ์เบอร์รีปั่น", Price = 75, Image = "mixed_berry_smoothie.png" },
            new() { Name = "อะโวคาโดปั่น", Price = 80, Image = "avocado_smoothie.png" },
            new() { Name = "มะพร้าวปั่น", Price = 65, Image = "coconut_smoothie.png" },
            new() { Name = "เสาวรสปั่น", Price = 65, Image = "passion_fruit_smoothie.png" },
            new() { Name = "โกโก้ปั่น", Price = 65, Image = "cocoa_frappe.png" },
            new() { Name = "ชาไทยปั่น", Price = 60, Image = "thai_tea_frappe.png" },
            new() { Name = "ชาเขียวปั่น", Price = 65, Image = "green_tea_frappe.png" },
            new() { Name = "กาแฟปั่น", Price = 70, Image = "coffee_frappe.png" },
            new() { Name = "คาราเมลกาแฟปั่น", Price = 80, Image = "caramel_coffee_frappe.png" },

            // Bakery & Dessert
            new() { Name = "ครัวซองต์เนยสด", Price = 65, Image = "butter_croissant.png" },
            new() { Name = "ครัวซองต์ช็อกโกแลต", Price = 85, Image = "chocolate_croissant.png" },
            new() { Name = "ครัวซองต์อัลมอนด์", Price = 95, Image = "almond_croissant.png" },
            new() { Name = "เค้กช็อกโกแลต", Price = 90, Image = "chocolate_cake.png" },
            new() { Name = "เค้กสตรอว์เบอร์รี", Price = 95, Image = "strawberry_cake.png" },
            new() { Name = "ชีสเค้ก", Price = 100, Image = "cheesecake.png" },
            new() { Name = "บลูเบอร์รีชีสเค้ก", Price = 110, Image = "blueberry_cheesecake.png" },
            new() { Name = "บราวนี่", Price = 55, Image = "brownie.png" },
            new() { Name = "คุกกี้ช็อกโกแลตชิป", Price = 45, Image = "chocolate_chip_cookie.png" },
            new() { Name = "วาฟเฟิล", Price = 75, Image = "waffle.png" },
            new() { Name = "แพนเค้ก", Price = 85, Image = "pancake.png" },
            new() { Name = "โทสต์น้ำผึ้ง", Price = 95, Image = "honey_toast.png" },
            new() { Name = "ช็อกโกแลตลาวา", Price = 105, Image = "chocolate_lava.png" },
            new() { Name = "เค้กเรดเวลเวท", Price = 100, Image = "red_velvet_cake.png" },
            new() { Name = "ทิรามิสุ", Price = 110, Image = "tiramisu.png" }
        };
    }

    private void SearchBar_SearchButtonPressed(object sender, EventArgs e)
    {
        Console.WriteLine($"{SearchDrinksInput.Text}");
        if (string.IsNullOrWhiteSpace(SearchDrinksInput.Text))
        {
            MenuList.ItemsSource = menus;
        }
        else
        {
            MenuList.ItemsSource = menus.Where(x => x.Name != null && x.Name.Contains(SearchDrinksInput.Text)).ToList();
        }
    }
}