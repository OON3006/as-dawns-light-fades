# วิธีแก้ภาพในเกม As Dawn's Light Fades

ภาพทุกชิ้นในเกมเป็นไฟล์อยู่ในโฟลเดอร์

```
Assets/TwinShadow/Resources/Art/
├── Characters/<ชื่อตัวละคร>/   ภาพตัวละคร 6 คน × 6 สีหน้า (400×560)
├── Scenes/Rooms/              ฉากห้อง 8 ห้อง: *_room (ตอนคุย) และ *_investigate (ตอนสืบ) (1600×900)
├── Scenes/School/             หน้าโรงเรียน เช้า / บ่าย / เย็น (1600×900)
├── Scenes/                    หอประชุม (hall_memorial) และหน้าแรกกลางคืน (title_night)
├── Icons/                     ไอคอนหลักฐาน (40×40)
└── UI/                        หัวใจ กุญแจ เครื่องหมายถูก
```

ดูรายชื่อไฟล์ทั้งหมดพร้อมคำอธิบายได้ใน `ART_LIST.md`

ชื่อตัวละคร: mint = มิ้นท์, fern = เฟิร์น, dao = ดาว, lin = ลิน, prang = ปราง, aim = เอม
สีหน้า: normal ปกติ, happy ยิ้ม, sad เศร้า, shy เขิน, angry โกรธ, cold นิ่งเย็นชา (ใช้ตอนเปิดเผยคนร้าย)

## แก้ไฟล์ SVG (แนะนำ)

1. เปิดไฟล์ `.svg` ด้วย Inkscape (ฟรี), Illustrator, Figma หรือ Affinity Designer
2. แก้ภาพแล้วบันทึกเป็น SVG ชื่อเดิม ที่เดิม
3. กลับมาที่ Unity ระบบจะนำเข้าไฟล์ใหม่เอง กด Play เพื่อดูผล
4. ตรวจไฟล์ได้ที่เมนู **As Dawn's Light Fades > Art > Check Art Files** (ดูผลในหน้าต่าง Console)
5. สร้างเวอร์ชันเว็บใหม่ที่เมนู **As Dawn's Light Fades > Build WebGL**

ข้อควรรู้:

- **คงขนาดภาพไว้** (viewBox เดิม เช่น 1600×900) เพราะตำแหน่งตัวอักษรบนฉากและจุดกดสืบสวนอิงพิกัดนี้
- Unity อ่าน SVG ได้ไม่ครบทุกอย่าง: **ตัวอักษร (`<text>`) ต้องแปลงเป็นเส้น (Object to Path)** ก่อนบันทึก ส่วนเอฟเฟกต์เบลอ เงา (filter) และรูปภาพที่ฝังในไฟล์จะไม่แสดง
- ภาพที่มีรายละเอียดมากเกินไปอาจเกินขีดจำกัด 65,535 จุดของ Unity ถ้า Check Art Files แจ้งเตือน ให้ลดรายละเอียด หรือเพิ่มค่า Step Distance ในหน้าต่าง Inspector ของไฟล์นั้น
- ภาพตัวละครถูกครอปเป็นรูปหน้าในสมุดสืบสวนและฉากจบ จากกรอบ x 100–300, y 110–310 ให้ใบหน้าอยู่ในกรอบนี้

## ใช้ภาพ PNG หรือ JPG แทน

1. ลบไฟล์ `.svg` ของภาพนั้น
2. วางไฟล์ `.png` หรือ `.jpg` **ชื่อเดียวกัน** ลงในโฟลเดอร์เดียวกัน (เช่น `Characters/mint/mint_happy.png`)
3. ใช้สัดส่วนเดิม เช่น ฉาก 1600×900 หรือ 3200×1800, ตัวละคร 400×560 หรือ 800×1120 (พื้นหลังโปร่งใส)

ภาพใหญ่จะทำให้ไฟล์เกมบนเว็บใหญ่ขึ้น ภาพขนาดเกิน 2048 พิกเซลจะถูกย่อลงอัตโนมัติ

## คืนค่าภาพต้นฉบับ

- ลบไฟล์ที่ต้องการคืนค่า แล้วเลือก **As Dawn's Light Fades > Art > Export Missing Art Files** (หรือ build ใหม่) จะได้ไฟล์ต้นฉบับกลับมา
- **As Dawn's Light Fades > Art > Reset All Art To Original** เขียนทับทุกไฟล์ด้วยต้นฉบับ (ภาพที่แก้ไว้จะหาย)
- ถ้าไม่มีไฟล์เลย เกมจะวาดภาพต้นฉบับจากโค้ด (`Scripts/Art.cs`) ให้เอง

## สิ่งที่อยู่ในโค้ด ไม่ใช่ในไฟล์ภาพ

- **ตัวอักษรบนฉาก** เช่น ชื่อโรงเรียน, LIVE, เลขล็อกเกอร์ 27: แก้ที่ `Art.SceneTags` ใน `Scripts/Art.cs` (ภาษาอังกฤษใน `StoryEn.Tags`)
- **จุดกดสืบสวน**: ตำแหน่งเครื่องหมายอยู่ที่ `Art.Mark` และพื้นที่กดคำนวณจากภาพต้นฉบับ (`Art.SpotArt`) ถ้าย้ายสิ่งของในภาพ `*_investigate` ให้แก้สองจุดนี้ตามด้วย
- **เสียงพากย์**: ระดับเสียงและจังหวะของแต่ละคนอยู่ใน `Scripts/Voice.cs` (เมธอด `Awake`)

---

## How to edit the art (English)

All art lives in `Assets/TwinShadow/Resources/Art/` as SVG files (see `ART_LIST.md`). Edit them in any SVG editor and keep the same viewBox size. To use a PNG/JPG instead, delete the `.svg` and drop in a bitmap with the same name. Convert text to paths; SVG filters and embedded images are not supported. Delete a file to get the original back (menu **As Dawn's Light Fades > Art > Export Missing Art Files**), and check your files with **As Dawn's Light Fades > Art > Check Art Files**. Made with Unity 6000.4.0f1.

## เปลี่ยนภาพในเกมเลย (ง่ายที่สุด ไม่ต้องเปิด Unity)

1. หน้าแรกของเกม กด **เปลี่ยนภาพในเกม** (หรือ ตั้งค่า → เปลี่ยนภาพในเกม)
2. เลือกแท็บ ตัวละคร / ฉาก / ไอคอน แล้วกด **เปลี่ยนภาพ** ใต้ภาพที่ต้องการ แล้วเลือกรูปจากเครื่อง (PNG หรือ JPG)
3. เกมย่อและครอปให้พอดีเอง: ฉากจะเต็มกรอบ 16:9, ตัวละครจะพอดีกรอบและชิดด้านล่าง, ไอคอนอยู่ตรงกลาง
4. ตัวละครแต่ละคนมีปุ่ม **เปลี่ยนทั้ง 6 อารมณ์** ใช้รูปเดียวกับทุกอารมณ์ได้ในครั้งเดียว
5. กด **คืนค่า** เพื่อกลับไปใช้ภาพเดิม หรือ **คืนค่าภาพทั้งหมด** ด้านล่างสุด

ภาพที่เปลี่ยนแบบนี้บันทึกไว้ในเบราว์เซอร์ที่ใช้เล่นเท่านั้น ถ้าต้องการให้ทุกคนที่เล่นเห็นภาพใหม่ ให้ใช้วิธีวางไฟล์ใน Resources/Art ตามด้านบนแล้ว build ใหม่

## Change images inside the game (easiest, no Unity needed)

Title screen → **Change game images** (or Settings → Change game images). Pick a tab, tap **Change** under an image and choose a PNG/JPG from your device. The game fits it automatically (scenes fill 16:9, characters fit bottom-aligned, icons centered). **Change all 6 moods** applies one picture to every expression of a girl. **Reset** brings back the original. These swaps are stored in that browser only; to ship new art to every player, put files in Resources/Art and rebuild.