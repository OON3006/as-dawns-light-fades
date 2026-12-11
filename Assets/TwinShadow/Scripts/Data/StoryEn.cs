using System.Collections.Generic;
using System.Linq;

namespace AsDawnsLightFades
{
    /// <summary>
    /// ข้อความภาษาอังกฤษของเนื้อเรื่องทั้งหมด ส่วนที่ไม่ใช่ข้อความ (สี ห้อง จุดสืบ ไอคอน ค่าหัวใจ) ดึงมาจากฉบับภาษาไทยใน Story
    /// </summary>
    public static class StoryEn
    {
        class HT
        {
            public string name, nick, role, motive, tesInn, tesCul, hang, love, tell;
            public RomanceEvent e1, e2, e3;
            public string[] inn, cul, confess;
            public string[][] dec, ev;
        }

        static string[] C(string name, string text) => new[] { name, text };
        static Choice Ch(string text, string reply) => new Choice(text, 0, reply);

        public const string PlayerName = "Kan";
        public static readonly string[] Slots = { "Morning", "Lunch break", "After school" };

        public static readonly Dictionary<string, string> LocName = new Dictionary<string, string>
        {
            { "cls", "Class 5/2" }, { "sc", "Student council room" }, { "trk", "Track locker room" }, { "art", "Art room" },
            { "mus", "Music room" }, { "news", "News club room" }, { "lab", "Science lab" }, { "gdn", "Back garden" },
        };

        static readonly Dictionary<string, HT> Text = new Dictionary<string, HT>
        {
            { "mint", new HT {
                name = "Mintra", nick = "Mint", role = "Student council president",
                motive = "Embezzled 40,000 baht of festival money to pay her family's debts, then framed Nathee as the thief when he was about to expose her.",
                e1 = new RomanceEvent(new[] { "~Mint is sorting a huge stack of documents alone.", "nYou're the new transfer student, right? Bring any problem to the council, anytime.", "sClass 5/2, huh... That class has been a bit quiet lately." },
                    Ch("Offer to carry the files", "hThanks. Hardly anyone volunteers like that."),
                    Ch("Say the room is very tidy", "nIt's a habit. If things aren't perfect, I can't sleep."),
                    Ch("Ask about Nathee directly", "cThat matter is closed. No one should dig it up again.")),
                e2 = new RomanceEvent(new[] { "~It's evening. Mint is still working alone.", "sSometimes I wonder what being president is even for... I couldn't protect anyone.", "ySorry. I shouldn't be telling you this." },
                    Ch("You did your best", "y...You sound just like him."),
                    Ch("Why do you think that?", "sSomeone once asked me for help, but I was too late."),
                    Ch("Then just resign", "aEasy for you to say.")),
                e3 = new RomanceEvent(new[] { "~Mint takes the festival committee photo out of her drawer. It's the same photo that was on Nathee's phone.", "nWhile we prepared the festival, Nathee stayed late every night to help count the money. He always left a milk tea on my desk.", "sHe told me, “A president doesn't have to carry everything alone.” ...No one at home has ever said that to me.", "sMy dad's business collapsed. I'm the eldest, so everyone assumes I can always handle it." },
                    Ch("You don't have to carry it alone now", "y...Thank you, Kan. I'll remember that."),
                    Ch("Nathee was like that?", "nYes. Kind to the point of being annoying. Kind to everyone, even people who didn't deserve it."),
                    Ch("What happened with the festival money back then?", "cYou sound like someone from the audit committee.")),
                tell = "cBut sometimes you have to choose who to protect... your own family, or someone else.",
                inn = new[] { "~Mint opens the bottom drawer and takes out a folder.", "sYou must have seen Nathee's name on the board.", "nI wrote it there because I meant to call a meeting to clear his name... but I was one day too late.", "sThe page torn from the budget file is just a page I miscalculated and redid. I'm not hiding anything.", "yYou... look a lot like him. Did you know that?" },
                cul = new[] { "~Mint smiles, but her eyes don't smile with her.", "nThe day it happened? I didn't set foot in the council room all day.", "cWhy is a new student so interested in this?", "hJust kidding. Want to grab lunch together?" },
                tesInn = "The page torn from the budget file was one she miscalculated. She wrote Nathee's name on the board to call a meeting to clear his name, but she was too late.",
                tesCul = "Mint insists that on the day the money vanished she never entered the student council room at all, and never touched anyone's locker.",
                hang = "hI've been taking more breaks lately... because you keep inviting me.",
                confess = new[] { "s...My family's house was about to be seized. I only borrowed it. I meant to pay it all back.", "cBut Nathee was going to tell the teachers, so I had to make sure no one would believe him.", "sI never thought it would go that far... I'm sorry. I'm truly sorry." },
                love = "Mint holds a new memorial for Nathee, and this time everyone learns the truth. She holds my hand through the whole ceremony. “This time, I won't be too late.”",
                dec = new[] {
                    C("Torn budget file", "Last year's festival budget file. One page has been torn out; the corner left behind bears Mint's signature."),
                    C("Nathee's name on the whiteboard", "Under the eraser smudges you can still read “Nathee” in the “To handle” column, in the same handwriting as Mint's.") },
                ev = new[] {
                    C("Two ledgers", "Two festival ledgers whose numbers don't match. One is 40,000 baht short. Both are in Mint's handwriting."),
                    C("Draft investigation notice", "A draft notice: “The student council is investigating the treasurer over missing money”, dated two days BEFORE the money went missing."),
                    C("Debt collection letter", "A debt notice sent to Mint's home for 38,500 baht, due the same week the money vanished."),
                    C("Tape in Nathee's locker", "Mint's voice on a recorder: “If you talk, I'll tell everyone you took it yourself. Who'd believe you?”"),
                    C("Key-cutting receipt", "A receipt for a copy of the key to locker 27. On the back: “The president will pick it up herself.”"),
                    C("Collection duty roster", "The duty roster for the day the money vanished. “Mintra” has been written over with “Nathee” in a different-colored pen."),
                    C("Notice print history", "The news club printer logged 300 copies of “Investigation Notice”, printed from the account president_sc."),
                    C("A letter never sent", "An envelope addressed to Nathee in Mint's handwriting: “I'm sorry, I had no choice.” It was never sent."),
                    C("Unsigned card", "A card at the memorial: “If only I'd been brave enough that day.” The same right-slanting handwriting as the student council documents.") },
            } },
            { "fern", new HT {
                name = "Baifern", nick = "Fern", role = "Track club runner",
                motive = "Took a banned substance before a competition, then spread a rumor that Nathee peeped into the girls' locker room after he saw her taking it.",
                e1 = new RomanceEvent(new[] { "~Fern is taping her ankle on a bench.", "hNew kid! Can you run? The track club's short of people.", "nIf you join, never touch anything in someone else's locker. Iron rule." },
                    Ch("Let me try running too", "hYou're on! Last one to the finish buys drinks!"),
                    Ch("What happened to your ankle?", "s...It's nothing. Don't tell the coach."),
                    Ch("Why is this room so gloomy?", "cYou ask a lot. Are you here to run or to snoop?")),
                e2 = new RomanceEvent(new[] { "~It's raining and practice is canceled. Fern stares at the soaked track.", "sOur team used to have an assistant manager. He timed everyone and never once complained.", "sNow... he's gone." },
                    Ch("Quietly hold an umbrella over her", "y...You're weirdly kind, you know."),
                    Ch("What was he like?", "nHe always laughed when I lost a race. So annoying."),
                    Ch("Then practice indoors", "aYou don't understand anything.")),
                e3 = new RomanceEvent(new[] { "~After school, Fern runs laps alone, her ankle still taped.", "nNathee used to time me every morning at six. He wrote my times on the back of his hand until the ink smeared everywhere.", "sThe day my knee gave out, he said, “If you can't run, walk to the finish line. It's not going anywhere.”", "sBut for me it can go somewhere. My mom sells curry over rice at the market. An athletic scholarship is my only way to keep studying." },
                    Ch("Take a break. I'll time you from now on.", "y...Say things like that and I might get attached."),
                    Ch("He must have wanted to see you win", "sYeah... I still run for him, even now."),
                    Ch("Is a scholarship worth more than your knee?", "aYou've never had to make that choice, have you?")),
                tell = "aIf anyone ever got in the way of that... I honestly don't know what I'd do.",
                inn = new[] { "sYou saw the pill bottle in my bag, didn't you?", "nThey're painkillers from my doctor. My knee's been wrecked for half a year. If the coach finds out, I can't compete.", "sAs for Nathee's name on the board, the coach ordered it crossed out. I begged him to undo it, but nobody listens to a kid like me.", "yYou're the first person I've told." },
                cul = new[] { "hMe? I only take vitamins. Your body is everything to an athlete.", "cNathee? I saw him sneaking into the girls' locker room at seven p.m. Everyone knows.", "nLet's drop it. Come on, let's run." },
                tesInn = "The pills in her bag are painkillers prescribed for her knee. Nathee's name was crossed out on the coach's orders, and Fern was the only one who asked to undo it.",
                tesCul = "Fern insists she only takes vitamins, and that she saw Nathee at the girls' locker room at 7 p.m., even though the locker room closes at 6 p.m.",
                hang = "hRunning together like this every day is nice. I like having someone to time me.",
                confess = new[] { "aThat meet was my only shot at an athletic scholarship!", "sNathee saw me taking it... If he told the coach, it'd all be over. So I had to speak first.", "sI've been running away this whole time. I guess I can't outrun this one." },
                love = "Fern runs again once her knee has healed. On race day she crosses the finish line and comes straight to me. “This time, someone's timing me.”",
                dec = new[] {
                    C("Unlabeled pill bottle", "A bottle of white pills with no label, hidden at the bottom of Fern's sports bag."),
                    C("Nathee's name crossed out", "In the list of team assistant managers, Nathee's name is struck through in red. Next to it: “No entry.”") },
                ev = new[] {
                    C("Banned supplement box", "A supplement brand on the banned-substance list. The order slip inside names “Baifern”."),
                    C("Swapped test result", "Under the board is an envelope of pre-race drug test results. The name label was peeled off and re-stuck. The original result reads “Banned substance detected”."),
                    C("Club group chat", "Fern's old phone: “Nathee peeped into the girls' locker room, I saw it with my own eyes.” Sent one day after Nathee saw her taking pills."),
                    C("Photo in Nathee's locker", "A photo Nathee took: Fern pouring powder from a silver box into a water bottle. On the back: “Should I tell the coach...”"),
                    C("Nathee's club ban notice", "A track club notice. The “Reported by” field says “Baifern (sole witness)”."),
                    C("Supplement shop receipt", "An online receipt for the same product as in the box, shipped to “Fern, Track Club”."),
                    C("Complaint record", "Student council record: the complaint about Nathee was filed by Fern. Note: “No camera or other witness to confirm.”"),
                    C("Orange wristband", "A track team wristband embroidered FERN, hidden under the flowers, like someone who came to apologize but didn't dare tell anyone."),
                    C("Unpublished interview", "A draft interview with Fern about Nathee. Her answer changes three times: the time, the place, and what she saw.") },
            } },
            { "dao", new HT {
                name = "Pimdao", nick = "Dao", role = "Art club",
                motive = "Stole Nathee's painting and entered it in a competition under her own name, then faked chats showing him stalking her when he tried to claim his work back.",
                e1 = new RomanceEvent(new[] { "~Dao is painting the sea alone. She jumps when she sees me.", "yS-sorry. Nobody usually comes in here...", "nYou... look kind of familiar." },
                    Ch("This sea painting is beautiful", "yTh-thank you. The sea was something an important person loved..."),
                    Ch("I just transferred here. We've never met", "nRight... I must be imagining it."),
                    Ch("Let me see your sketch folder", "aNo! That's private.")),
                e2 = new RomanceEvent(new[] { "~Dao invites me to the school art exhibition.", "sMy prize-winning painting... everyone praises it, but I can't even bear to look at it.", "yStrange, isn't it?" },
                    Ch("You can tell me why", "ySomeday. When I'm brave enough."),
                    Ch("Artists probably feel that sometimes", "nMaybe..."),
                    Ch("You won and you're still not happy?", "s...Sorry.")),
                e3 = new RomanceEvent(new[] { "~The unfinished night-sea painting stands on the easel. Dao stares at it for a long time.", "nNathee started this painting. He said he painted the sea because he went there with his brother as a kid, and his brother nearly drowned.", ">...I remember that day. Nathee held my hand so tight his nails dug in, and he didn't let go until the adults came.", "sHe said the sea was scary, but too beautiful to stop looking at... I think he was talking about his brother more than the sea.", "sMy family wants me to quit art and study business. Nathee was the only one who said my paintings had a voice." },
                    Ch("Want to finish it together?", "y...Yes. I've wanted it finished for a long time."),
                    Ch("Your paintings really do have a voice", "hThen please keep listening to them a little longer."),
                    Ch("Why didn't you put Nathee's name on it?", "cWhy are you so interested in signatures?")),
                tell = "cThe best paintings don't always need the painter's name, you know... It's enough that someone gets to see them.",
                inn = new[] { "s“Night Sea”... Nathee and I painted it together.", "nI listed him as co-creator on every entry form, but the rumors made everyone ignore his name.", "sThat blue paint is shared, anyone could take it. I want to know who sprayed his desk too.", "yYou're Nathee's brother, aren't you? You don't have to answer. I'll keep it secret." },
                cul = new[] { "nI painted that picture entirely by myself, from the first sketch to the end.", "cNathee's sketchbook? I've never seen it. Why do you ask?", "yS-sorry. I just don't like talking about people who are gone." },
                tesInn = "Dao and Nathee painted “Night Sea” together. She listed him as co-creator every time, and the blue paint is shared by everyone.",
                tesCul = "Dao insists she painted the prize-winning picture entirely by herself and has never seen Nathee's sketchbook.",
                hang = "hI painted a lot today. With someone sitting with me, my hands don't shake.",
                confess = new[] { "sI just wanted someone to see I was worth something. Just once...", "cWhen Nathee was going to tell the judges, I just made everyone believe he was a creep following me.", "sEvery time I look at that painting, all I see is his face..." },
                love = "Dao re-enters “Night Sea” under the names “Nathee and Pimdao”. The first picture she paints after that is of me, standing by the sea.",
                dec = new[] {
                    C("“Night Sea” sketch", "The sketch on the easel is signed “Dao”, but the linework looks strangely like the drawings in Nathee's sketchbook."),
                    C("Rag stained dark blue", "A brush rag stained the same shade of blue that was used to spray “THIEF” on Nathee's desk three months ago.") },
                ev = new[] {
                    C("Signature under the paint", "Under the paint of the prize-winning picture is a faint signature, “Nathee”, painted over."),
                    C("Nathee's hand-mixed paint", "A paint tube labeled “N.” in Dao's sink, the exact shade used in the prize-winning painting."),
                    C("Fake chats in the sketch folder", "Screenshots of “Nathee” stalking Dao. The sender-name font doesn't match the real app, and there's a layout sketch in Dao's handwriting."),
                    C("Nathee's sketchbook", "Nathee's sketchbook, dated on every page. The “Night Sea” draft was drawn three months before the entry deadline."),
                    C("Competition entry form", "A national competition entry for “Night Sea”. The co-creator field has been covered with correction fluid."),
                    C("Crumpled screenshots", "The same chat images that spread around the school. On the back are page numbers from the art club's folder."),
                    C("File sent to the news club", "Print history: the file “nathee_stalking_proof.jpg” was sent from the art club's email."),
                    C("Letter to the judges", "Nathee's draft letter to the judges: “The prize-winning work is mine.” It was returned for “lack of evidence”."),
                    C("Withdrawn petition", "The student council once received a painting-copyright petition from Nathee, but it was withdrawn the same day the chats leaked.") },
            } },
            { "lin", new HT {
                name = "Lalin", nick = "Lin", role = "School band lead singer",
                motive = "Ran the secret account @BackRowShadow, posting doctored photos and rumors about Nathee every day after he turned down her confession.",
                e1 = new RomanceEvent(new[] { "~A sad piano tune drifts out of the music room. Lin stops the moment she sees me.", "hEek, a fan listening in! I'm Lin, lead singer of the school band. Remember that.", "nYou're the new kid? Cute. Want to be our drummer?" },
                    Ch("That song was beautiful", "yI-I wrote it myself... I've never let anyone hear it."),
                    Ch("I can't play any instruments", "hThat's fine. Be my first audience instead."),
                    Ch("You seem popular", "cSo what? Popular people get gossiped about too.")),
                e2 = new RomanceEvent(new[] { "~After school, Lin scrolls her phone outside the music room, not smiling like usual.", "sEver feel like the more people know you, the less anyone knows the real you?", "nForget it. I don't know what I'm saying." },
                    Ch("I'd like to know the real Lin", "yCareful what you say. I might read into it."),
                    Ch("You don't have to force a smile", "sThanks."),
                    Ch("Then quit social media", "aYou sound like a grown-up.")),
                e3 = new RomanceEvent(new[] { "~Lin plays a nameless song on the piano, looping the same part over and over.", "nYou know, Nathee was Lin's first listener. He liked to sit in the very back row of the practice room, quiet as a shadow.", "sWhen everyone else praised Lin's voice and looks, he'd ask, “Were you happy singing today?”", "sThousands of people online love Lin every day, but not one of them has ever asked that." },
                    Ch("Were you happy singing today?", "y...Asking that will make Lin cry."),
                    Ch("What's this song called?", "sIt doesn't have a name yet... Lin wanted him to name it."),
                    Ch("Do you know the @BackRowShadow account?", "aWhy does everyone ask Lin about that!")),
                tell = "cLove that never comes back to you can turn into something else, you know... something louder.",
                inn = new[] { "sThat song on the piano... I wrote it for Nathee. I had a crush on him for two years.", "sThe photo I cut out is the only one I have with him.", "aWhen everyone in the group chat ganged up on him, I argued for him until they kicked me out. But it didn't help at all.", "yWhen you smile, you look so much like him." },
                cul = new[] { "hSocial media? I quit last year. The drama was exhausting.", "cSome secret account? Never heard of it.", "hOh, but I posted a story from band practice this morning. Wanna see?" },
                tesInn = "Lin wrote the piano song for Nathee because she had a crush on him. The cut-out photo is the only one she has with him, and she defended him until she was kicked out of the group chat.",
                tesCul = "Lin insists she quit social media last year and never had a secret account, yet she herself said she posted a story this morning.",
                hang = "hToday I sang just for you. Don't tell anyone.",
                confess = new[] { "aI gave him everything, and he turned me down like I was worth nothing!", "cI just wanted him to hurt a little too... just a little.", "sBut the account wouldn't stop. Everyone liked it, everyone shared it... I'm sorry." },
                love = "Lin sings the song she wrote for Nathee at the memorial. When it ends, she turns and smiles at me. “My next song will be for someone who's still here.”",
                dec = new[] {
                    C("Lyrics with Nathee's name", "A lyric sheet on the piano: “You who never looked my way... Nathee”, crossed out again and again."),
                    C("Nathee cut from a photo", "A photo of Nathee cut out of a group picture, kept carefully in a sheet-music folder.") },
                ev = new[] {
                    C("Secret account recovery code", "A sticky note on the piano: the recovery code for “@BackRowShadow”, written in pink glitter pen."),
                    C("Original photo before editing", "The real photo: Nathee talking to a teacher. The posted version was edited to make it look like he was stealing."),
                    C("Draft post files", "A “demo ideas” folder holding drafts of every @BackRowShadow post, last saved by user LinLin."),
                    C("Returned love letter", "A love letter from Lin with Nathee's note: “Thank you, but I can't give you the answer you want.” Dated one day before the secret account's first post."),
                    C("SIM card in the guitar case", "The SIM card used to register the secret account, hidden in the guitar case's pocket, with the pink star sticker Lin puts on everything."),
                    C("Printed posts", "Someone printed and pinned up the @BackRowShadow posts. Every one lines up with Lin's band practice breaks."),
                    C("Source email", "The news club got a “tip” about Nathee from an email signed off with the hook of the school band's song."),
                    C("Microphone keychain", "A pink microphone keychain dropped at the memorial. The janitor says a girl with twin tails comes to cry here every evening."),
                    C("Concert flyer", "On the back of a school band flyer is a list: “Tomorrow's post: photo of Nathee outside the nurse's office + caption”.") },
            } },
            { "prang", new HT {
                name = "Prangthip", nick = "Prang", role = "News club president",
                motive = "Published a fake story that Nathee bullied a first-year, to win an investigative journalism contest and save her club from being shut down.",
                e1 = new RomanceEvent(new[] { "~The news club room is buried in paper. Prang raises her camera and snaps me at once.", "hClick! Breaking news: a mid-term transfer student. Any story behind that?", "nKidding. I'm Prang, news club president. Nice to meet you." },
                    Ch("I'd like to join the news club", "hReally? We're down to two members and about to be shut down."),
                    Ch("Let me see the photo", "hPretty handsome. You're going in the “Faces to Watch” column."),
                    Ch("Delete my photo right now", "aOkay, okay. So possessive.")),
                e2 = new RomanceEvent(new[] { "~Prang silently stares at her investigation board.", "sA good journalist has to write the truth, even if it hurts someone... Don't you think?", "nNever mind. Just thinking out loud." },
                    Ch("The truth shouldn't be used to hurt people", "s...You sound like someone I knew."),
                    Ch("Depends what you're writing it for", "nFor the truth, or to win... right."),
                    Ch("News is just news", "cIf that's what you think, don't come to this club.")),
                e3 = new RomanceEvent(new[] { "~Prang opens a folder of photos that never ran. The first one is Nathee laughing in the middle of the festival.", "nI took the photo on the memorial poster. It's the only one where he's smiling with his whole face.", "sMy dad used to be a journalist. He wrote the truth and got fired for it. Ever since, he's told me, “The truth doesn't save anyone.”", "nBut Nathee argued with me: “If the truth can't save anyone, then someone has to save the truth.”" },
                    Ch("I think your dad is wrong", "y...You sound exactly like him. Careful, or I'll write about you."),
                    Ch("Can I see the other photos?", "hSure, but no laughing at the blurry ones."),
                    Ch("Who wrote the story about Nathee?", "cA journalist never reveals her sources. Remember that.")),
                tell = "cThe stories people read the most and the stories that are true... are usually not the same story.",
                inn = new[] { "nThat board... I've been investigating Nathee's case since the day he died.", "sThe photos in my camera prove someone was stalking and harassing him every day. I gave them to a teacher, and was told to drop it.", "nIf you're investigating the same thing... I'll help.", "yDon't look so shocked. Journalists can tell." },
                cul = new[] { "nThe Nathee story? It was verified with two sources, all by the book.", "cI've never written a lie. Are you accusing me?", "hJust kidding. You look so tense. Want to get bubble tea?" },
                tesInn = "Prang has been investigating Nathee's case all along. Her camera photos prove someone was stalking and harassing him. She gave them to a teacher but was told to drop it.",
                tesCul = "Prang insists the Nathee story was checked with two sources, even though the first-year says she never gave an interview at all.",
                hang = "hWant to go take photos with me this evening? I want a candid shot of you.",
                confess = new[] { "sThe club was about to be shut down. I needed one big story. Just one.", "cThe first-year fell right next to him. The shot was perfect... I only cropped out the parts that didn't matter.", "sI won the prize, but since that day I haven't been able to write a single thing." },
                love = "Prang writes a correction about Nathee, the most-shared story in the club's history. The last line reads: “Thanks to assistant reporter Kan, or rather, by his real name...”",
                dec = new[] {
                    C("String board about Nathee", "An investigation board full of photos of Nathee, tied with red string to other people. The heading reads “Who did it?”"),
                    C("Candid photos of Nathee", "Dozens of candid photos of Nathee in the camera, all from his last week.") },
                ev = new[] {
                    C("First draft of the article", "The first draft of “Senior Bullies First-Year” says “source not yet confirmed”, but the published version cut that sentence."),
                    C("Original photo in the camera", "The original file: Nathee helping up a first-year who fell on her own. The published photo was cropped to show only his hand gripping her arm."),
                    C("Journalism contest entry", "An investigative journalism contest entry with the Nathee article attached, signed by Prang, with a note: “If we don't win, the club is finished.”"),
                    C("First-year's statement", "Nathee wrote down the first-year's words: “Nathee helped me when I fell. I told Prang, but she said not to worry.”"),
                    C("Special edition print log", "The printer ran 800 copies of the special Nathee edition before the advisor approved it. Ordered by: prang.news"),
                    C("Newspaper with handwriting", "That issue of the school paper in the trash, with Nathee's handwriting over it: “Prang knows the truth but chose not to write it.”"),
                    C("Illustration request", "A work order to the art club: “Draw the shadow of a bully, make it as scary as possible”, signed by Prang."),
                    C("Lost press badge", "Prang's press badge in the abandoned mailbox, with a note “Sorry, Nathee” tucked in that was never sent."),
                    C("Letter from a parent", "The first-year's parent wrote to the student council: “My child was never bullied. Please correct the story.” The news club replied: “The story is confirmed.”") },
            } },
            { "aim", new HT {
                name = "Emika", nick = "Aim", role = "The principal's daughter",
                motive = "Stole exam papers from the principal's office to sell, then planted copies in Nathee's bag, getting him suspended and his scholarship revoked.",
                e1 = new RomanceEvent(new[] { "~The lab is dead silent. Aim is writing down results without looking up.", "cIf you're looking for a place to nap, go elsewhere.", "n...I'm Emika. Call me Aim. The principal's daughter, if you wanted to know." },
                    Ch("Want me to write the results down for you?", "nFine, if your handwriting is readable... Help me out."),
                    Ch("What's the experiment?", "hSalt crystallization. Look, pretty, right?"),
                    Ch("The principal's daughter must be smart", "aEveryone says that. No one asks if I want to be.")),
                e2 = new RomanceEvent(new[] { "~Aim sits by the lab window beside a huge stack of med-school prep books.", "sDad has planned my whole life. Doctor, honors, everything.", "nForget it. You don't need to care." },
                    Ch("What do YOU want to be?", "y...No one has ever asked me that."),
                    Ch("You can take a break sometimes", "nA break... I don't even know how anymore."),
                    Ch("Isn't that a good thing?", "cYou're just like everyone else.")),
                e3 = new RomanceEvent(new[] { "~Aim watches the crystals in a beaker, growing a little at a time.", "nNathee and I were on the same academic olympiad team. Team N&A. Terrible name, right? He came up with it.", "sEveryone thinks I get good grades because my father is the director. Only Nathee said, “Aim is good because she's Aim.”", "sMy father only cares about the school's reputation. When the thing with Nathee happened, he ordered everyone to stay quiet." },
                    Ch("You really are good because of you", "y...Hearing it from someone else again feels strangely warm."),
                    Ch("N&A is actually kind of cute", "hReally? Then I'll stop complaining about it."),
                    Ch("Your father covered up what happened to Nathee?", "cMy father's business is none of a new student's business.")),
                tell = "cSometimes being number one means trading something away... I learned that from my father.",
                inn = new[] { "sThat ring on the windowsill is really our N&A team pin. Nathee and I were on the same academic olympiad team.", "nI kept the scholarship report in the cabinet because I was trying to get Dad to reconsider. He never listens to me.", "sI'm the principal's daughter, and I couldn't even help one friend.", "yYou're... not really named Kan, are you? It's fine. I won't ask." },
                cul = new[] { "nThe night before the exam? I was home all night, studying as usual.", "cDad's key card? I've never touched it. Why do you ask?", "nNathee cheated on the exam. It's settled. My father made the right call." },
                tesInn = "Aim and Nathee were on the same academic olympiad team. The “ring” is their N&A team pin. She kept the scholarship report to ask her father to reconsider.",
                tesCul = "Aim insists she was home all night before the exam and has never touched her father's office key card.",
                hang = "hToday's crystals came out the prettiest yet... maybe because you were here.",
                confess = new[] { "cI had to be first, or Dad would look at me like I was air.", "sNathee caught me selling the answer sheets. I panicked and put the exam envelope in his bag.", "sDad believed me instantly, without asking him a single question... I never thought it would end like this." },
                love = "Aim tells her father she'll study chemistry instead of medicine, and sets up a scholarship in Nathee's name for younger students. She hands me the team pin. “My new team... if you don't mind.”",
                dec = new[] {
                    C("Nathee's scholarship report", "A copy of the report recommending Nathee's scholarship be revoked, signed by the principal, Aim's father, hidden in the lab cabinet."),
                    C("Ring engraved N&A", "A silver ring engraved N&A, left on the lab windowsill.") },
                ev = new[] {
                    C("Exam copies under the shelf", "A photocopied final-exam envelope hidden under the chemical shelf, stamped by the principal's office."),
                    C("Transfer records", "A list of people who bought “sheets” for 1,500 baht each, all paid into an account named “Emika”."),
                    C("Principal's office key card", "The principal's office key card in Aim's bag, used at 2 a.m. the night before the exam."),
                    C("Tape in Nathee's locker", "Aim's voice: “My dad trusts me more than you anyway. Stay quiet and you keep your scholarship.”"),
                    C("Missing lab notebook page", "The page torn from Aim's lab notebook matches the paper wrapped around the exam that was “found” in Nathee's bag."),
                    C("Scholarship revocation notice", "Nathee's revocation notice says “reported by a well-meaning student”. The attachment names the reporter as Aim."),
                    C("Bag search record", "Student council record: Nathee's bag was searched because “someone reported his name directly”, and the search was led by Aim."),
                    C("Bouquet of white roses", "The card in a large bouquet of white roses: “I just wanted Dad to be proud.” The florist delivered it from the principal's house."),
                    C("Answer sheet in the guitar case", "An answer sheet someone bought, hidden in the guitar case. The header reads “From Aim, tell no one”.") },
            } },
        };

        static readonly Dictionary<string, string[]> SpotText = new Dictionary<string, string[]>
        {
            { "c1", C("Nathee's desk", "An empty desk with a vase of white flowers.") },
            { "c2", C("Trash bin at the back", "Only scratch paper and snack wrappers.") },
            { "c3", C("Back notice board", "The exam timetable and the class photo. Nathee is smiling at the far right.") },
            { "c4", C("Locker 27", "Textbooks and an old sweater. It still smells like him.") },
            { "s1", C("Filing cabinet", "Meeting minutes, filed precisely by date.") },
            { "s2", C("President's desk", "Pens lined up in parallel. The papers are so neat it's unnerving.") },
            { "s3", C("Safe", "Only the student council's rubber stamps.") },
            { "s4", C("Whiteboard", "An unfinished festival schedule.") },
            { "t1", C("Fern's locker", "A spare pair of running shoes and a towel.") },
            { "t2", C("Sports bag on the bench", "A water bottle and neatly folded practice clothes.") },
            { "t3", C("Trash bin", "Empty water bottles and used ankle tape.") },
            { "t4", C("Records board", "The team's 100 m records. Fern's name is at the top.") },
            { "a1", C("Easel", "An unfinished painting of the sea.") },
            { "a2", C("Artwork shelf", "Older students' work, lined up under thick dust.") },
            { "a3", C("Dao's sketch folder", "Dozens of sketches of stars.") },
            { "a4", C("Brush sink", "Murky paint water with several brushes soaking.") },
            { "m1", C("Piano", "Sheet music for a sad song with no title.") },
            { "m2", C("Guitar case", "An old acoustic guitar with one broken string.") },
            { "m3", C("Recording computer", "Dozens of song demo files.") },
            { "m4", C("Music stand", "A new arrangement of the school song.") },
            { "n1", C("Investigation board", "Sports-day news and the festival schedule.") },
            { "n2", C("Manuscript drawer", "Last year's sports-day manuscripts.") },
            { "n3", C("Printer", "An empty paper tray, its light blinking, waiting for a job.") },
            { "n4", C("Camera on a tripod", "Photos of the school in the morning.") },
            { "l1", C("Chemical cabinet", "Bottles ordered by registry number, every one labeled.") },
            { "l2", C("Lab notebook", "Neat handwriting, complete results.") },
            { "l3", C("Forgotten bag", "Three med-school prep books.") },
            { "l4", C("Windowsill", "A tiny potted cactus and chalk dust.") },
            { "g1", C("Bench under the rain tree", "The bench where Nathee liked to sit and read.") },
            { "g2", C("Tree hollow", "The old hollow where Nathee and I hid things as kids.") },
            { "g3", C("Abandoned mailbox", "Only dry leaves and cobwebs.") },
            { "g4", C("Nathee's memorial", "Flowers and cards from friends. Some just say “I'm sorry.”") },
        };

        static readonly Dictionary<string, string[]> CommonText = new Dictionary<string, string[]>
        {
            { "c1", C("Nathee's diary, page 1", "“One of the people in the festival committee photo... is someone I was wrong to trust.” Nathee's handwriting trembles slightly.") },
            { "g1", C("Nathee's diary, page 2", "“No one listens to me. I put the evidence in locker 27. The key is where my brother and I used to hide things when we were little.”") },
            { "g2", C("Locker 27 key", "A whale keychain Nathee and I bought as a pair when we were kids. It opens locker 27 in Class 5/2.") },
        };

        public static readonly string[] Prologue =
        {
            "~When we were kids, Nathee and I had a secret rule: if one of us got lost, hold on to the whale keychain, and the other would search until he found you.",
            "~We were born just twelve minutes apart, but I always acted like the big brother, standing in front of him whenever there was trouble.",
            "~This year we went to different schools for the first time. Nathee asked for it himself. He said he wanted to try standing on his own.",
            "~Three months ago, Nathee left without saying goodbye.",
            "~The school called it a “personal problem”. But I know that before that, he was framed and condemned until no one was left on his side.",
            "~On his phone was one last message that was never sent.",
            "~“Nawa, I tried, but no one believed me... One of the people in this photo ruined everything.”",
            "~Attached was the festival committee group photo. Nathee stood with six girls.",
            ">This time he wasn't holding the keychain. And I didn't make it in time.",
            ">I dyed my hair, put on glasses, and transferred to Arun Wittaya School under a new name: “Kan”.",
            ">I have six days before the memorial to find out which of them it was... even if I have to lie to everyone, and get close to every one of them.",
        };

        public static readonly string[][] Evening =
        {
            new[] {
                "~My first night in the dorm. I can't sleep.",
                "~I open the notes from Nathee's phone that I recovered from the cloud. The files are damaged; I can only read a few pages a night.",
                "~“First day on the festival committee. Everyone is so talented. I'm the only one with nothing special, but I want to help make this festival great.”",
                ">You already had the most special thing, Nathee... You were kind to everyone.",
            },
            new[] {
                "~In my shoe locker is an unsigned note: “New kid, stop poking into things that are over.” Someone is watching me now.",
                "~The next page of Nathee's notes.",
                "~“Today I saw something I shouldn't have. If I speak up, someone gets hurt. If I don't, someone else gets hurt in a different way. What would Nawa do?”",
                ">...If you had called and asked me that day, would I even have known what to say?",
            },
            new[] {
                "~Mom calls. I lie that I'm staying at a friend's.",
                "~“Have you eaten, sweetheart?” She still cooks for three every day, then sits looking at the plate no one eats from.",
                "~Page three: “I told the teacher, but she said there's no proof. The next day the rumors started. Everyone looks at me like I'm the one who did something wrong.”",
                ">I'm starting to understand. The silence that hurt Nathee didn't come from just one person.",
            },
            new[] {
                "~My homeroom teacher stares at me a little too long. “You remind me of someone...” I need to hurry.",
                "~Page four is the shortest: “No one sat with me at lunch today. It's fine. I'm used to it.”",
                "~Below it is another line, crossed out until it's almost unreadable: “I'm not used to it at all.”",
                ">I think of everyone I've talked to at this school. How many of them saw him sitting alone and just walked past?",
            },
            new[] {
                "~A class group-chat photo with my face in it was deleted, as if someone is starting to wonder who I am.",
                "~The last page I could recover: “I don't want Nawa to see me like this. He always thinks he has to protect me. This time I want to fix it myself.”",
                ">You didn't have to fix it alone... You never had to do anything alone.",
                ">I think of the six of them, and the smiles I've seen these five days. Some are real. Some might be masks. And my own smile... how real is it?",
            },
            new[] {
                "~Tomorrow is Nathee's three-month memorial. Everyone will be there, including her.",
                "~I put my whale keychain, the other half of the pair, beside my pillow.",
                ">I found you, Nathee. Tomorrow I'll speak for you, louder than all the rumors.",
            },
        };

        public static readonly string[] Ceremony =
        {
            "~The morning of the memorial. The hall is so quiet you can hear people breathing.",
            "~Nathee's photo smiles from the stage, surrounded by white flowers. It's the one where he smiles with his whole face.",
            "~The director gives a short opening speech. The words “personal problem” are said once again.",
            "~Some students look at the floor. Some whisper. Many of them once shared the rumors about Nathee.",
            "~All six of them are here: Mint, Fern, Dao, Lin, Prang and Aim.",
            ">I take off my glasses and walk up onto the stage.",
            ">My name is Nawa. I'm Nathee's twin brother.",
            ">Nathee didn't leave because of a personal problem. He was silenced, by one person, and by all of us who chose not to listen.",
            ">Today, I'm here to tell the truth.",
        };

        public static readonly string[] Letter =
        {
            "~After the ceremony, I open locker 27 once more. In the pocket of Nathee's old sweater is a folded sheet of paper.",
            "~“Nawa, if you're reading this, it means I couldn't fix this on my own, and I have to ask you for help again. Sorry.”",
            "~“But if you come, please don't hate anyone so much that you forget how to smile. I just want no one at this school to ever have to stay silent like me again.”",
            ">...I promise.",
        };

        public const string Hotline = "This game is fiction. If you or someone close to you is struggling, talk to someone you trust or contact a local mental health helpline. In Thailand you can call 1323, 24 hours a day.";

        /// <summary>ข้อความที่วาดทับฉาก</summary>
        public static readonly Dictionary<string, string> Tags = new Dictionary<string, string>
        {
            { "สอบกลางภาค 14 ส.ค.", "Midterm: Aug 14" }, { "โรงเรียนอรุณวิทยา", "Arun Wittaya School" }, { "ประธาน", "President" },
        };

        // ---------------------------------------------------------------- ประกอบกับข้อมูลภาษาไทย
        static Heroine[] h;
        static Dictionary<string, Spot> spots;
        static Dictionary<string, Evidence> common;

        public static Heroine[] H => h ?? (h = Story.HTh.Select(Build).ToArray());

        public static Dictionary<string, Spot> Spots
        {
            get
            {
                if (spots != null) return spots;
                spots = new Dictionary<string, Spot>();
                foreach (var kv in Story.SpotsTh)
                {
                    var t = SpotText[kv.Key];
                    spots[kv.Key] = new Spot(kv.Value.loc, t[0], t[1]);
                }
                return spots;
            }
        }

        public static Dictionary<string, Evidence> Common
        {
            get
            {
                if (common != null) return common;
                common = new Dictionary<string, Evidence>();
                foreach (var kv in Story.CommonTh)
                {
                    var c = kv.Value; var t = CommonText[kv.Key];
                    common[kv.Key] = new Evidence { id = c.id, kind = c.kind, icon = c.icon, hand = c.hand, name = t[0], text = t[1] };
                }
                return common;
            }
        }

        static Heroine Build(Heroine th)
        {
            var t = Text[th.id];
            return new Heroine
            {
                id = th.id, room = th.room, lockSpot = th.lockSpot, color = th.color, hair = th.hair, eye = th.eye, style = th.style, acc = th.acc,
                name = t.name, nick = t.nick, role = t.role, motive = t.motive,
                e1 = MixEv(th.e1, t.e1), e2 = MixEv(th.e2, t.e2), e3 = MixEv(th.e3, t.e3), tell = t.tell,
                inn = t.inn, cul = t.cul, confess = t.confess,
                tesInn = t.tesInn, tesCul = t.tesCul, hang = t.hang, love = t.love,
                dec = MixClues(th.dec, t.dec), ev = MixClues(th.ev, t.ev),
            };
        }

        /// <summary>ใช้ค่าความสนิทของแต่ละตัวเลือกจากฉบับภาษาไทย เพื่อให้สองภาษาเล่นเหมือนกันทุกอย่าง</summary>
        static RomanceEvent MixEv(RomanceEvent th, RomanceEvent en) =>
            new RomanceEvent(en.lines, th.ch.Select((c, i) => new Choice(en.ch[i].text, c.gain, en.ch[i].reply)).ToArray());

        static Clue[] MixClues(Clue[] th, string[][] en) =>
            th.Select((c, i) => new Clue(c.spot, en[i][0], c.icon, en[i][1])).ToArray();
    }
}
