# As Dawn's Light Fades — Class Diagram และหลัก OOP

เกมสร้างด้วย Unity 6 (C#) โค้ดทั้งหมดอยู่ใน namespace `AsDawnsLightFades` ที่ `Assets/TwinShadow/Scripts/`

## ไฟล์ภาพ

| ภาพ | เนื้อหา |
|---|---|
| [diagrams/01-overview.png](diagrams/01-overview.png) | ภาพรวม: GameManager และส่วนประกอบทั้งหมด |
| [diagrams/02-model.png](diagrams/02-model.png) | ข้อมูลของเกม: ตัวละคร สถานะเกม หลักฐาน การบันทึก |
| [diagrams/03-activities.png](diagrams/03-activities.png) | กิจกรรม: สืบสวน จีบ พิธีรำลึก |
| [diagrams/04-ui.png](diagrams/04-ui.png) | หน้าจอ: หน้าต่างซ้อนทับทั้ง 6 แบบ และชิ้นส่วน UI |
| [diagrams/00-full.png](diagrams/00-full.png) | ทุกคลาสในภาพเดียว |

ไฟล์ `.mmd` คือโค้ด Mermaid ของแต่ละภาพ แก้แล้ววางที่ https://mermaid.live เพื่อสร้างภาพใหม่ได้ ไฟล์ `.svg` ขยายได้ไม่แตกเมื่อเปิดในเบราว์เซอร์

สัญลักษณ์: `+` public, `-` private, `#` protected, ตัวเอียงหรือ `*` = abstract, ขีดเส้นใต้ = static
เส้น: สามเหลี่ยมโปร่ง = สืบทอด (inheritance), เส้นประ+สามเหลี่ยม = implements interface, เพชรทึบ = composition, เพชรโปร่ง = aggregation, ลูกศร = association, เส้นประ+ลูกศร = dependency

## โครงสร้างโฟลเดอร์

| โฟลเดอร์ | คลาส |
|---|---|
| `Core/` | `GameManager`, `GameMode`, `SaveSystem`, `ISaveStore`, `PlayerPrefsStore`, `Settings`, `Loc` |
| `Model/` | `Character`, `Heroine`, `Player`, `GameState`, `CaseFile`, `Evidence`, `RomanceEvent`, `Choice`, `Clue`, `Spot` |
| `Activities/` | `Activity`, `InvestigationActivity`, `RomanceActivity`, `CeremonyActivity` |
| `UI/` | `UiFactory`, `StageView`, `Hotspot`, `HudView`, `DialogueBox`, `TitleScreen` |
| `UI/Panels/` | `OverlayPanel`, `NotebookPanel`, `SettingsPanel`, `TutorialPanel`, `AccusationPanel`, `EndingPanel`, `ArtEditorPanel` |
| `Audio/` | `SoundManager` |
| `Data/` | `Story`, `StoryEn` (บทพูดและข้อมูลตัวละคร), `Art` (ภาพทั้งหมด) |

## หลัก OOP 4 ข้อในโค้ดนี้

### 1. Encapsulation (การห่อหุ้ม)
- `GameState` เก็บข้อมูลทั้งหมดเป็น `private` (วัน ช่วงเวลา หัวใจ หลักฐาน) แก้ได้ผ่านเมธอดเท่านั้น เช่น `AddHearts()` คุมไม่ให้หัวใจเกิน 5 ดวง, `Collect()` กันเก็บหลักฐานซ้ำ, `NextSlot()` / `NextDay()` คุมการเดินของเวลา
- `Player.Revealed` อ่านได้จากภายนอก แต่เปลี่ยนได้ผ่าน `RevealTrueName()` และ `Disguise()` เท่านั้น
- `CaseFile` ซ่อน Dictionary ของหลักฐานไว้ข้างใน ให้ค้นผ่าน `AtSpot()`, `Get()`, `StatementOf()`

### 2. Inheritance (การสืบทอด)
- `Character` → `Heroine`, `Player`: ใช้ `id`, `name`, `nick`, `color` และ `Col` ร่วมกัน
- `Activity` → `InvestigationActivity`, `RomanceActivity`, `CeremonyActivity`
- `OverlayPanel` → `NotebookPanel`, `SettingsPanel`, `TutorialPanel`, `AccusationPanel`, `EndingPanel`, `ArtEditorPanel`: ได้การเปิด ปิด วาดใหม่ และปรับตามขนาดจอจากคลาสแม่
- `MonoBehaviour` (ของ Unity) → `GameManager`, `SoundManager`

### 3. Polymorphism (การพ้องรูป)
- `Character.DisplayName` เป็น abstract: `Heroine` คืนชื่อเล่น ส่วน `Player` คืน "กันต์" ก่อนเปิดเผยตัว และ "นาวา" หลังพิธีรำลึก
  `DialogueBox.Say()` เรียก `speaker.DisplayName` โดยไม่ต้องรู้ว่าผู้พูดเป็นคลาสไหน
- `OverlayPanel.Draw()` เป็น abstract: แต่ละหน้าวาดเนื้อหาของตัวเอง ส่วน `GameManager` วนเรียก `OnResize()` และ `OnLanguageChanged()` กับทุกหน้าในลิสต์เดียว
- `OverlayPanel.Close()` เป็น virtual: `TutorialPanel` override ให้จำว่าดูบทสอนจบแล้ว, `ArtEditorPanel` override ให้บันทึกภาพก่อนปิด, `AccusationPanel` และ `EndingPanel` override ให้ปิดเองไม่ได้
- `Activity.Begin()` เป็น abstract: ปุ่มในหน้าหลักสร้างกิจกรรมแล้วเรียก `Begin()` เหมือนกันทุกแบบ

### 4. Abstraction (นามธรรม)
- คลาส abstract: `Character`, `Activity`, `OverlayPanel` (สร้างวัตถุตรง ๆ ไม่ได้ ต้องใช้คลาสลูก)
- interface `ISaveStore`: `SaveSystem` ไม่รู้ว่าข้อมูลเก็บที่ไหน รู้แค่ว่าอ่าน เขียน ลบได้ ตอนนี้ใช้ `PlayerPrefsStore` และเปลี่ยนเป็นที่เก็บอื่นได้โดยไม่ต้องแก้ `SaveSystem`

## ความสัมพันธ์หลัก
- **Composition**: `GameManager` สร้างและเป็นเจ้าของ `GameState`, `CaseFile`, `Player`, `SaveSystem`, `UiFactory`, `StageView`, `HudView`, `DialogueBox`, `TitleScreen` และหน้าต่างซ้อนทับทั้ง 6 หน้า, `Heroine` ประกอบด้วย `RomanceEvent` 3 ฉากและ `Clue`, `StageView` ประกอบด้วย `Hotspot`
- **Aggregation**: `SaveSystem` ใช้ `ISaveStore` ที่ส่งเข้ามาจากภายนอก, `CaseFile` รวม `Evidence` ของรอบนั้น
- **Association**: `Activity` และ `OverlayPanel` อ้างถึง `GameManager`, `AccusationPanel` เรียก `CeremonyActivity.Resolve()`
- **Dependency**: `GameManager` สร้าง `Activity` ใหม่ทุกครั้งที่ผู้เล่นเลือก, `SaveSystem` แปลง `GameState` เป็น JSON

## ลำดับการเล่น (ตามโค้ด)
`GameManager.Start()` → `TitleScreen.Show()` → `NewGame()` (บทนำ) → `Hub()` เลือกกิจกรรม → `InvestigationActivity` / `RomanceActivity` → `EndSlot()` (ครบ 3 ช่วง = ขึ้นวันใหม่) → วันที่ 7 `CeremonyActivity.Play()` → `AccusationPanel` → `CeremonyActivity.Resolve()` → `EndingPanel.Show()`
