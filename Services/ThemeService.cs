using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public class ThemeService
    {
        private static readonly Lazy<ThemeService> _instance = new(() => new ThemeService());
        public static ThemeService Instance => _instance.Value;

        public List<ThemeItem> DarkThemes { get; } = new();
        public List<ThemeItem> LightThemes { get; } = new();
        public List<ThemeItem> AllThemes { get; } = new();

        public ThemeItem CurrentTheme { get; private set; }
        public double BackgroundOpacity { get; private set; } = 1.0;

        public event EventHandler<ThemeItem>? ThemeChanged;

        private ThemeService()
        {
            InitializeThemes();
            CurrentTheme = DarkThemes.First(); // Default to Obsidian Midnight
        }

        private static Color C(byte r, byte g, byte b) => Color.FromRgb(r, g, b);

        private void InitializeThemes()
        {
            // ========================= 30 DARK THEMES =========================
            DarkThemes.Add(CreateTheme("dark_obsidian", "Obsidian Midnight", "รัตติกาลนิลกาฬ", true,
                C(0, 210, 255), C(51, 220, 255), C(15, 17, 23), C(26, 29, 39), C(37, 41, 54), C(45, 50, 68),
                C(245, 247, 250), C(150, 160, 180), C(40, 45, 60), C(0, 210, 255), C(255, 215, 0)));

            DarkThemes.Add(CreateTheme("dark_cyberpunk", "Cyberpunk Neon", "นีออนไซเบอร์พังค์", true,
                C(255, 0, 127), C(255, 64, 160), C(17, 11, 30), C(29, 20, 50), C(42, 29, 72), C(65, 45, 110),
                C(250, 245, 255), C(170, 150, 200), C(45, 30, 80), C(255, 0, 127), C(0, 245, 212)));

            DarkThemes.Add(CreateTheme("dark_deep_ocean", "Deep Ocean Abyss", "ห้วงสมุทรลึก", true,
                C(0, 229, 255), C(64, 235, 255), C(7, 19, 31), C(15, 34, 54), C(24, 50, 78), C(35, 70, 105),
                C(240, 248, 255), C(140, 170, 200), C(25, 55, 85), C(0, 229, 255), C(0, 255, 170)));

            DarkThemes.Add(CreateTheme("dark_crimson", "Crimson Eclipse", "สุริยคราสสีชาด", true,
                C(255, 46, 99), C(255, 90, 130), C(26, 16, 22), C(40, 24, 34), C(56, 34, 48), C(80, 48, 68),
                C(255, 245, 248), C(190, 155, 170), C(60, 36, 52), C(255, 46, 99), C(255, 190, 60)));

            DarkThemes.Add(CreateTheme("dark_emerald", "Emerald Forest", "พงไพรมรกต", true,
                C(0, 230, 118), C(51, 235, 145), C(11, 23, 16), C(20, 40, 28), C(30, 58, 41), C(45, 82, 59),
                C(242, 253, 245), C(145, 185, 160), C(30, 60, 42), C(0, 230, 118), C(255, 220, 60)));

            DarkThemes.Add(CreateTheme("dark_amethyst", "Royal Amethyst", "อเมทิสต์ราชวงศ์", true,
                C(179, 136, 255), C(198, 163, 255), C(19, 14, 32), C(34, 24, 56), C(49, 35, 80), C(72, 52, 115),
                C(248, 245, 255), C(175, 160, 205), C(50, 36, 82), C(179, 136, 255), C(255, 120, 200)));

            DarkThemes.Add(CreateTheme("dark_aurora", "Aurora Borealis", "แสงเหนือออโรร่า", true,
                C(90, 254, 170), C(130, 254, 190), C(10, 22, 24), C(19, 39, 43), C(28, 56, 61), C(42, 80, 88),
                C(240, 255, 250), C(140, 185, 180), C(30, 60, 65), C(90, 254, 170), C(0, 210, 255)));

            DarkThemes.Add(CreateTheme("dark_amber", "Golden Amber", "อำพันทองคำ", true,
                C(255, 179, 0), C(255, 195, 51), C(24, 20, 14), C(41, 33, 22), C(59, 48, 32), C(85, 69, 46),
                C(255, 250, 240), C(195, 175, 150), C(60, 48, 32), C(255, 179, 0), C(255, 90, 50)));

            DarkThemes.Add(CreateTheme("dark_rose", "Vampire Rose", "กุหลาบแวมไพร์", true,
                C(233, 30, 99), C(240, 75, 130), C(26, 13, 20), C(43, 21, 34), C(62, 31, 49), C(90, 45, 71),
                C(255, 245, 249), C(195, 150, 170), C(65, 32, 52), C(233, 30, 99), C(255, 215, 64)));

            DarkThemes.Add(CreateTheme("dark_nebula", "Galactic Nebula", "เนบิวลาดาราจักร", true,
                C(213, 0, 249), C(221, 51, 250), C(16, 11, 29), C(29, 19, 51), C(43, 29, 74), C(66, 45, 112),
                C(252, 245, 255), C(180, 155, 210), C(45, 30, 78), C(213, 0, 249), C(0, 240, 255)));

            DarkThemes.Add(CreateTheme("dark_slate", "Slate Graphite", "กราไฟต์หินชนวน", true,
                C(100, 181, 246), C(130, 196, 248), C(24, 27, 32), C(36, 41, 48), C(51, 58, 68), C(73, 82, 95),
                C(245, 248, 250), C(155, 168, 180), C(52, 60, 70), C(100, 181, 246), C(255, 170, 0)));

            DarkThemes.Add(CreateTheme("dark_violet", "Electric Violet", "ไวโอเลตไฟฟ้า", true,
                C(124, 77, 255), C(150, 112, 255), C(14, 13, 34), C(25, 23, 59), C(38, 35, 87), C(59, 55, 130),
                C(248, 246, 255), C(165, 160, 205), C(42, 38, 95), C(124, 77, 255), C(0, 230, 255)));

            DarkThemes.Add(CreateTheme("dark_nordic", "Nordic Twilight", "สนธยานอร์ดิก", true,
                C(128, 222, 234), C(153, 229, 238), C(16, 22, 30), C(27, 36, 48), C(39, 52, 69), C(58, 77, 102),
                C(240, 248, 252), C(145, 172, 190), C(42, 56, 74), C(128, 222, 234), C(255, 200, 100)));

            DarkThemes.Add(CreateTheme("dark_lime", "Toxic Lime", "ท็อกซิกไลม์", true,
                C(174, 234, 0), C(190, 238, 51), C(17, 20, 14), C(29, 36, 24), C(42, 52, 35), C(64, 79, 53),
                C(250, 255, 245), C(170, 185, 160), C(45, 55, 38), C(174, 234, 0), C(0, 230, 255)));

            DarkThemes.Add(CreateTheme("dark_sunset", "Sunset Horizon", "ขอบฟ้าอัสดง", true,
                C(255, 110, 64), C(255, 139, 102), C(28, 18, 16), C(45, 30, 26), C(65, 43, 37), C(95, 64, 55),
                C(255, 248, 245), C(195, 165, 155), C(68, 45, 39), C(255, 110, 64), C(255, 220, 50)));

            DarkThemes.Add(CreateTheme("dark_vaporwave", "Vaporwave Glow", "ไออุ่นเวเพอร์เวฟ", true,
                C(0, 245, 212), C(64, 247, 221), C(26, 11, 46), C(43, 18, 76), C(62, 27, 108), C(92, 42, 158),
                C(252, 245, 255), C(185, 155, 215), C(65, 28, 115), C(0, 245, 212), C(255, 0, 128)));

            DarkThemes.Add(CreateTheme("dark_carbon", "Carbon Stealth", "คาร์บอนพรางกาย", true,
                C(144, 164, 174), C(166, 182, 190), C(18, 18, 18), C(30, 30, 30), C(44, 44, 44), C(68, 68, 68),
                C(245, 245, 245), C(160, 160, 160), C(48, 48, 48), C(144, 164, 174), C(255, 75, 75)));

            DarkThemes.Add(CreateTheme("dark_sapphire", "Mystic Sapphire", "ไพลินลึกลับ", true,
                C(41, 121, 255), C(84, 148, 255), C(10, 17, 40), C(19, 31, 67), C(28, 46, 97), C(43, 68, 142),
                C(242, 247, 255), C(145, 168, 210), C(32, 52, 108), C(41, 121, 255), C(0, 235, 215)));

            DarkThemes.Add(CreateTheme("dark_blood_moon", "Blood Moon", "จันทราโลหิต", true,
                C(255, 23, 68), C(255, 69, 105), C(22, 11, 14), C(38, 19, 24), C(56, 28, 35), C(85, 43, 53),
                C(255, 245, 246), C(195, 155, 162), C(60, 30, 38), C(255, 23, 68), C(255, 180, 50)));

            DarkThemes.Add(CreateTheme("dark_espresso", "Deep Espresso", "เอสเปรสโซเข้มข้น", true,
                C(215, 204, 200), C(223, 214, 211), C(26, 20, 18), C(42, 33, 30), C(60, 48, 43), C(88, 71, 64),
                C(255, 250, 248), C(190, 175, 170), C(65, 52, 47), C(215, 204, 200), C(255, 160, 60)));

            DarkThemes.Add(CreateTheme("dark_matrix", "Matrix Glitch", "เมทริกซ์กลิทช์", true,
                C(0, 255, 102), C(51, 255, 133), C(8, 13, 9), C(15, 26, 17), C(22, 39, 26), C(35, 62, 41),
                C(240, 255, 245), C(135, 190, 150), C(25, 45, 30), C(0, 255, 102), C(255, 240, 50)));

            DarkThemes.Add(CreateTheme("dark_blizzard", "Frosty Blizzard", "พายุหิมะเยือกแข็ง", true,
                C(0, 229, 255), C(64, 235, 255), C(11, 20, 29), C(19, 34, 48), C(28, 50, 70), C(43, 75, 105),
                C(242, 250, 255), C(145, 175, 200), C(32, 55, 78), C(0, 229, 255), C(255, 180, 80)));

            DarkThemes.Add(CreateTheme("dark_phantom", "Phantom Shadow", "เงามรณะแฟนทอม", true,
                C(186, 104, 200), C(200, 134, 211), C(18, 16, 23), C(31, 28, 39), C(46, 42, 58), C(69, 63, 86),
                C(248, 245, 250), C(170, 160, 185), C(50, 45, 64), C(186, 104, 200), C(100, 220, 255)));

            DarkThemes.Add(CreateTheme("dark_solar", "Solar Flare", "เปลวสุริยะ", true,
                C(255, 171, 0), C(255, 188, 51), C(27, 19, 9), C(46, 33, 16), C(66, 48, 24), C(98, 72, 36),
                C(255, 250, 242), C(195, 170, 140), C(70, 52, 26), C(255, 171, 0), C(255, 50, 50)));

            DarkThemes.Add(CreateTheme("dark_velvet", "Dark Velvet", "กำมะหยี่สีเข้ม", true,
                C(240, 98, 146), C(243, 129, 168), C(25, 14, 20), C(42, 23, 33), C(60, 34, 47), C(89, 51, 70),
                C(255, 245, 248), C(195, 155, 172), C(65, 37, 51), C(240, 98, 146), C(255, 215, 64)));

            DarkThemes.Add(CreateTheme("dark_coral", "Cyber Coral", "คอรัลไซเบอร์", true,
                C(255, 82, 82), C(255, 117, 117), C(20, 17, 22), C(35, 30, 38), C(51, 44, 55), C(77, 66, 82),
                C(252, 248, 250), C(180, 165, 175), C(56, 48, 60), C(255, 82, 82), C(0, 230, 210)));

            DarkThemes.Add(CreateTheme("dark_iron", "Iron Forge", "เตาหลอมเหล็ก", true,
                C(255, 112, 67), C(255, 141, 105), C(26, 23, 21), C(43, 38, 35), C(61, 54, 50), C(89, 79, 73),
                C(255, 250, 248), C(190, 178, 172), C(65, 58, 54), C(255, 112, 67), C(255, 210, 50)));

            DarkThemes.Add(CreateTheme("dark_celestial", "Celestial Indigo", "ครามสวรรค์", true,
                C(140, 158, 255), C(163, 177, 255), C(12, 16, 36), C(22, 29, 62), C(33, 43, 90), C(50, 65, 135),
                C(245, 247, 255), C(155, 165, 205), C(38, 50, 102), C(140, 158, 255), C(0, 230, 220)));

            DarkThemes.Add(CreateTheme("dark_dragon", "Dragon Ruby", "ทับทิมมังกร", true,
                C(255, 23, 68), C(255, 69, 105), C(26, 13, 16), C(44, 22, 27), C(63, 32, 39), C(93, 48, 58),
                C(255, 245, 247), C(195, 155, 165), C(68, 35, 42), C(255, 23, 68), C(255, 215, 64)));

            DarkThemes.Add(CreateTheme("dark_titanium", "Titanium Silver", "เงินไทเทเนียม", true,
                C(207, 216, 220), C(217, 224, 227), C(24, 25, 28), C(37, 39, 43), C(52, 55, 60), C(78, 82, 90),
                C(250, 250, 252), C(165, 170, 178), C(56, 60, 66), C(207, 216, 220), C(66, 165, 245)));


            // ========================= 30 LIGHT THEMES =========================
            LightThemes.Add(CreateTheme("light_pearl", "Pure Pearl", "ไข่มุกบริสุทธิ์", false,
                C(0, 120, 212), C(16, 110, 190), C(245, 247, 250), C(255, 255, 255), C(238, 242, 248), C(220, 226, 235),
                C(25, 30, 40), C(100, 115, 135), C(215, 222, 232), C(0, 120, 212), C(255, 140, 0)));

            LightThemes.Add(CreateTheme("light_sakura", "Sakura Blossom", "ซากุระบานสะพรั่ง", false,
                C(233, 30, 99), C(216, 27, 96), C(255, 245, 247), C(255, 255, 255), C(255, 235, 240), C(248, 212, 222),
                C(45, 20, 30), C(140, 95, 115), C(245, 205, 218), C(233, 30, 99), C(156, 39, 176)));

            LightThemes.Add(CreateTheme("light_alpine", "Alpine Snow", "หิมะเทือกเขาแอลป์", false,
                C(2, 136, 209), C(3, 155, 229), C(240, 245, 250), C(255, 255, 255), C(232, 241, 250), C(210, 225, 240),
                C(20, 35, 50), C(95, 120, 145), C(210, 225, 240), C(2, 136, 209), C(255, 152, 0)));

            LightThemes.Add(CreateTheme("light_minty", "Minty Fresh", "มิ้นต์สดชื่น", false,
                C(0, 150, 136), C(0, 137, 123), C(240, 250, 247), C(255, 255, 255), C(230, 246, 242), C(205, 236, 229),
                C(15, 40, 35), C(90, 135, 125), C(205, 235, 228), C(0, 150, 136), C(255, 179, 0)));

            LightThemes.Add(CreateTheme("light_cerulean", "Sky Cerulean", "ฟ้าเซรูเลียน", false,
                C(3, 169, 244), C(2, 136, 209), C(240, 248, 255), C(255, 255, 255), C(230, 244, 255), C(205, 230, 252),
                C(15, 35, 55), C(90, 125, 155), C(205, 230, 250), C(3, 169, 244), C(255, 87, 34)));

            LightThemes.Add(CreateTheme("light_peach", "Peach Cream", "ครีมลูกพีช", false,
                C(255, 112, 67), C(244, 81, 30), C(255, 248, 244), C(255, 255, 255), C(255, 240, 234), C(250, 220, 210),
                C(50, 25, 18), C(150, 105, 95), C(248, 218, 206), C(255, 112, 67), C(233, 30, 99)));

            LightThemes.Add(CreateTheme("light_lavender", "Lavender Mist", "หมอกลาเวนเดอร์", false,
                C(126, 87, 194), C(103, 58, 183), C(248, 245, 255), C(255, 255, 255), C(241, 236, 253), C(226, 217, 248),
                C(35, 20, 55), C(125, 105, 150), C(225, 215, 246), C(126, 87, 194), C(236, 64, 122)));

            LightThemes.Add(CreateTheme("light_lemon", "Lemon Chiffon", "เลมอนชิฟฟอน", false,
                C(251, 192, 45), C(245, 127, 23), C(255, 253, 240), C(255, 255, 255), C(255, 250, 225), C(248, 238, 195),
                C(50, 42, 10), C(150, 135, 80), C(245, 235, 190), C(251, 192, 45), C(255, 87, 34)));

            LightThemes.Add(CreateTheme("light_coastal", "Coastal Breeze", "สายลมชายฝั่ง", false,
                C(0, 151, 167), C(0, 131, 143), C(240, 249, 251), C(255, 255, 255), C(228, 245, 248), C(204, 234, 240),
                C(15, 45, 50), C(85, 130, 140), C(205, 232, 238), C(0, 151, 167), C(255, 112, 67)));

            LightThemes.Add(CreateTheme("light_rose_quartz", "Rose Quartz", "ควอตซ์สีกุหลาบ", false,
                C(236, 64, 122), C(216, 27, 96), C(255, 243, 246), C(255, 255, 255), C(255, 232, 238), C(250, 208, 220),
                C(50, 20, 32), C(150, 95, 118), C(248, 205, 218), C(236, 64, 122), C(171, 71, 188)));

            LightThemes.Add(CreateTheme("light_honey", "Honey Vanilla", "วานิลลาน้ำผึ้ง", false,
                C(255, 160, 0), C(245, 124, 0), C(255, 253, 245), C(255, 255, 255), C(255, 250, 232), C(248, 238, 208),
                C(50, 38, 15), C(150, 128, 90), C(246, 232, 200), C(255, 160, 0), C(230, 81, 0)));

            LightThemes.Add(CreateTheme("light_matcha", "Matcha Green", "ชาเขียวมัทฉะ", false,
                C(67, 160, 71), C(56, 142, 60), C(244, 250, 244), C(255, 255, 255), C(234, 247, 234), C(212, 238, 214),
                C(20, 45, 22), C(95, 140, 100), C(210, 236, 212), C(67, 160, 71), C(251, 192, 45)));

            LightThemes.Add(CreateTheme("light_morning_dew", "Morning Dew", "น้ำค้างยามเช้า", false,
                C(46, 125, 50), C(56, 142, 60), C(241, 248, 243), C(255, 255, 255), C(230, 244, 233), C(208, 234, 213),
                C(18, 42, 20), C(90, 135, 95), C(208, 232, 212), C(46, 125, 50), C(0, 150, 136)));

            LightThemes.Add(CreateTheme("light_coral_sunrise", "Coral Sunrise", "อรุโณทัยคอรัล", false,
                C(255, 87, 34), C(244, 67, 54), C(255, 246, 243), C(255, 255, 255), C(255, 236, 230), C(252, 215, 204),
                C(55, 22, 14), C(155, 100, 88), C(250, 212, 200), C(255, 87, 34), C(255, 179, 0)));

            LightThemes.Add(CreateTheme("light_linen", "Soft Linen", "ลินินเนื้อนุ่ม", false,
                C(121, 85, 72), C(109, 76, 65), C(250, 248, 245), C(255, 255, 255), C(244, 239, 234), C(232, 224, 215),
                C(45, 35, 30), C(135, 118, 110), C(230, 220, 210), C(121, 85, 72), C(255, 138, 101)));

            LightThemes.Add(CreateTheme("light_baby_blue", "Baby Blue", "เบบี้บลูละมุน", false,
                C(66, 165, 245), C(33, 150, 243), C(243, 248, 253), C(255, 255, 255), C(232, 243, 253), C(210, 230, 250),
                C(20, 38, 55), C(100, 130, 160), C(208, 228, 248), C(66, 165, 245), C(255, 112, 67)));

            LightThemes.Add(CreateTheme("light_lilac_dream", "Lilac Dream", "ความฝันไลแลค", false,
                C(171, 71, 188), C(156, 39, 176), C(250, 244, 251), C(255, 255, 255), C(245, 233, 247), C(234, 212, 238),
                C(45, 20, 50), C(140, 100, 148), C(232, 210, 236), C(171, 71, 188), C(236, 64, 122)));

            LightThemes.Add(CreateTheme("light_buttercup", "Buttercup Yellow", "บัตเตอร์คัพสีทอง", false,
                C(245, 127, 23), C(230, 110, 10), C(255, 253, 242), C(255, 255, 255), C(255, 250, 228), C(248, 238, 198),
                C(50, 38, 10), C(155, 130, 75), C(246, 234, 192), C(245, 127, 23), C(255, 87, 34)));

            LightThemes.Add(CreateTheme("light_opal", "Opal Iridescent", "โอปอลเหลือบแสง", false,
                C(38, 166, 154), C(0, 137, 123), C(242, 250, 249), C(255, 255, 255), C(232, 246, 244), C(208, 236, 232),
                C(18, 42, 40), C(95, 135, 130), C(206, 234, 230), C(38, 166, 154), C(171, 71, 188)));

            LightThemes.Add(CreateTheme("light_arctic_ice", "Arctic Ice", "ธารน้ำแข็งอาร์กติก", false,
                C(0, 188, 212), C(0, 151, 167), C(242, 252, 252), C(255, 255, 255), C(230, 249, 250), C(205, 239, 242),
                C(15, 42, 48), C(90, 135, 145), C(204, 238, 240), C(0, 188, 212), C(255, 152, 0)));

            LightThemes.Add(CreateTheme("light_desert_sand", "Desert Sand", "ทรายทะเลทรายสีทอง", false,
                C(216, 67, 21), C(191, 54, 12), C(253, 249, 245), C(255, 255, 255), C(250, 242, 234), C(242, 226, 212),
                C(52, 28, 16), C(155, 110, 92), C(240, 224, 208), C(216, 67, 21), C(255, 179, 0)));

            LightThemes.Add(CreateTheme("light_tangerine", "Pastel Tangerine", "ส้มแทนเจอรีนพาสเทล", false,
                C(251, 140, 0), C(245, 124, 0), C(255, 247, 237), C(255, 255, 255), C(255, 239, 222), C(250, 222, 192),
                C(52, 32, 12), C(155, 120, 85), C(248, 220, 190), C(251, 140, 0), C(233, 30, 99)));

            LightThemes.Add(CreateTheme("light_spring_meadow", "Spring Meadow", "ทุ่งหญ้าฤดูใบไม้ผลิ", false,
                C(85, 139, 47), C(104, 159, 56), C(244, 248, 238), C(255, 255, 255), C(236, 244, 226), C(218, 234, 200),
                C(30, 45, 18), C(110, 140, 90), C(216, 232, 198), C(85, 139, 47), C(255, 160, 0)));

            LightThemes.Add(CreateTheme("light_cloud_whisper", "Cloud Whisper", "เสียงกระซิบเมฆา", false,
                C(84, 110, 122), C(69, 90, 100), C(244, 246, 247), C(255, 255, 255), C(235, 239, 242), C(216, 224, 228),
                C(30, 40, 45), C(115, 130, 138), C(215, 222, 226), C(84, 110, 122), C(3, 169, 244)));

            LightThemes.Add(CreateTheme("light_cashmere", "Cashmere Ivory", "งาช้างแคชเมียร์", false,
                C(141, 110, 99), C(109, 76, 65), C(250, 247, 245), C(255, 255, 255), C(245, 239, 235), C(234, 224, 218),
                C(48, 38, 35), C(140, 120, 115), C(232, 222, 216), C(141, 110, 99), C(216, 67, 21)));

            LightThemes.Add(CreateTheme("light_lagoon", "Turquoise Lagoon", "ลากูนเทอร์ควอยซ์", false,
                C(0, 172, 193), C(0, 151, 167), C(239, 251, 252), C(255, 255, 255), C(226, 247, 249), C(198, 236, 240),
                C(14, 45, 52), C(85, 135, 145), C(198, 234, 238), C(0, 172, 193), C(255, 112, 67)));

            LightThemes.Add(CreateTheme("light_marshmallow", "Marshmallow Pink", "มาร์ชแมลโลว์ชมพู", false,
                C(240, 98, 146), C(233, 30, 99), C(254, 245, 248), C(255, 255, 255), C(253, 235, 241), C(249, 212, 225),
                C(52, 22, 35), C(155, 100, 122), C(248, 210, 222), C(240, 98, 146), C(156, 39, 176)));

            LightThemes.Add(CreateTheme("light_champagne", "Champagne Elegance", "แชมเปญเลอค่า", false,
                C(192, 202, 51), C(175, 180, 43), C(252, 253, 243), C(255, 255, 255), C(248, 250, 230), C(238, 242, 205),
                C(45, 48, 18), C(145, 148, 95), C(236, 240, 200), C(192, 202, 51), C(255, 152, 0)));

            LightThemes.Add(CreateTheme("light_glacial_aqua", "Glacial Aqua", "อควาธารน้ำแข็ง", false,
                C(38, 198, 218), C(0, 172, 193), C(242, 251, 253), C(255, 255, 255), C(230, 247, 251), C(204, 237, 244),
                C(15, 45, 52), C(90, 138, 148), C(202, 236, 242), C(38, 198, 218), C(255, 138, 101)));

            LightThemes.Add(CreateTheme("light_blossom", "Blossom Petal", "กลีบผกาบาน", false,
                C(216, 27, 96), C(194, 24, 91), C(255, 242, 246), C(255, 255, 255), C(255, 230, 238), C(248, 204, 219),
                C(50, 18, 32), C(150, 90, 115), C(246, 202, 216), C(216, 27, 96), C(142, 36, 170)));

            AllThemes.AddRange(DarkThemes);
            AllThemes.AddRange(LightThemes);
        }

        private static ThemeItem CreateTheme(string id, string nameEn, string nameTh, bool isDark,
            Color accent, Color accentHover, Color bg, Color surface, Color surfaceHover, Color border,
            Color textPrimary, Color textSecondary, Color track, Color progress, Color marker)
        {
            return new ThemeItem
            {
                Id = id,
                NameEn = nameEn,
                NameTh = nameTh,
                IsDark = isDark,
                PrimaryAccent = accent,
                PrimaryAccentHover = accentHover,
                Background = bg,
                Surface = surface,
                SurfaceHover = surfaceHover,
                Border = border,
                TextPrimary = textPrimary,
                TextSecondary = textSecondary,
                SliderTrack = track,
                SliderProgress = progress,
                BookmarkMarker = marker
            };
        }

        public void ApplyTheme(ThemeItem theme)
        {
            if (theme == null) return;
            CurrentTheme = theme;

            var app = Application.Current;
            if (app == null) return;

            var res = app.Resources;
            res["Color.Accent"] = theme.PrimaryAccent;
            res["Color.AccentHover"] = theme.PrimaryAccentHover;
            res["Color.Background"] = theme.Background;
            res["Color.Surface"] = theme.Surface;
            res["Color.SurfaceHover"] = theme.SurfaceHover;
            res["Color.Border"] = theme.Border;
            res["Color.TextPrimary"] = theme.TextPrimary;
            res["Color.TextSecondary"] = theme.TextSecondary;
            res["Color.SliderTrack"] = theme.SliderTrack;
            res["Color.SliderProgress"] = theme.SliderProgress;
            res["Color.BookmarkMarker"] = theme.BookmarkMarker;

            res["Brush.Accent"] = new SolidColorBrush(theme.PrimaryAccent);
            res["Brush.AccentHover"] = new SolidColorBrush(theme.PrimaryAccentHover);
            res["Brush.AccentSubtle"] = new SolidColorBrush(Color.FromArgb(40, theme.PrimaryAccent.R, theme.PrimaryAccent.G, theme.PrimaryAccent.B));
            UpdateBackgroundBrushes(res, theme, BackgroundOpacity);
            res["Brush.TextPrimary"] = new SolidColorBrush(theme.TextPrimary);
            res["Brush.TextSecondary"] = new SolidColorBrush(theme.TextSecondary);
            res["Brush.SliderTrack"] = new SolidColorBrush(theme.SliderTrack);
            res["Brush.SliderProgress"] = new SolidColorBrush(theme.SliderProgress);
            res["Brush.BookmarkMarker"] = new SolidColorBrush(theme.BookmarkMarker);
            res["Brush.OsdBackground"] = new SolidColorBrush(Color.FromArgb(220, theme.Surface.R, theme.Surface.G, theme.Surface.B));

            ThemeChanged?.Invoke(this, theme);
        }

        /// <summary>
        /// Changes only theme background/surface alpha. Foreground text, icons, media and
        /// controls keep their full opacity, which is the expected "see-through background"
        /// behavior (as opposed to Window.Opacity, which fades the entire window).
        /// </summary>
        public void SetBackgroundOpacity(double opacity)
        {
            BackgroundOpacity = Math.Clamp(opacity, 0.20, 1.00);
            var resources = Application.Current?.Resources;
            if (resources == null) return;
            UpdateBackgroundBrushes(resources, CurrentTheme, BackgroundOpacity);
        }

        private static void UpdateBackgroundBrushes(ResourceDictionary resources, ThemeItem theme, double opacity)
        {
            byte alpha = (byte)Math.Round(Math.Clamp(opacity, 0, 1) * 255);
            resources["Brush.Background"] = new SolidColorBrush(WithAlpha(theme.Background, alpha));
            resources["Brush.Surface"] = new SolidColorBrush(WithAlpha(theme.Surface, alpha));
            resources["Brush.SurfaceHover"] = new SolidColorBrush(WithAlpha(theme.SurfaceHover, alpha));
            resources["Brush.Border"] = new SolidColorBrush(WithAlpha(theme.Border, alpha));
        }

        private static Color WithAlpha(Color color, byte alpha) =>
            Color.FromArgb(alpha, color.R, color.G, color.B);
    }
}
