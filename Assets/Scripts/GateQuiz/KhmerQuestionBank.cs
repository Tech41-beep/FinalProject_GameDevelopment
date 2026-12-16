// Khmer general-knowledge question bank. Each entry: question, answer for gate 1, 2, 3, correct gate (0, 1 or 2).
public static class KhmerQuestionBank
{
    public class Entry
    {
        public string question;
        public string[] answers;
        public int correctIndex;

        public Entry(string question, string a, string b, string c, int correctIndex)
        {
            this.question = question;
            this.answers = new[] { a, b, c };
            this.correctIndex = correctIndex;
        }
    }

    public static readonly Entry[] All =
    {
        new Entry("ប្រាសាទអង្គរវត្តសាងសង់ក្នុងរជ្ជកាលព្រះមហាក្សត្រអង្គណា?",
            "ព្រះបាទជ័យវរ្ម័នទី៧", "ព្រះបាទសូរ្យវរ្ម័នទី២", "ព្រះបាទឥន្ទ្រវរ្ម័នទី១", 1),
        new Entry("ប្រាសាទបាយ័នសាងសង់ក្នុងរជ្ជកាលព្រះមហាក្សត្រអង្គណា?",
            "ព្រះបាទជ័យវរ្ម័នទី៧", "ព្រះបាទសូរ្យវរ្ម័នទី២", "ព្រះបាទយសោវរ្ម័នទី១", 0),
        new Entry("ភ្នំអ្វីខ្ពស់ជាងគេនៅកម្ពុជា?",
            "ភ្នំគូលែន", "ភ្នំឱរ៉ាល់", "ភ្នំដំរី", 1),
        new Entry("កម្ពុជាមានខេត្ត និងរាជធានីសរុបប៉ុន្មាន?",
            "២៥", "២០", "៣០", 0),
        new Entry("ទន្លេទាំងបួនជួបគ្នានៅត្រង់កន្លែងណា?",
            "កំពង់ចាម", "ចតុមុខ ភ្នំពេញ", "ក្រចេះ", 1),
        new Entry("ទិវាបុណ្យឯករាជ្យជាតិរបស់កម្ពុជាត្រូវនឹងថ្ងៃណា?",
            "៩ វិច្ឆិកា", "៧ មករា", "១៨ មីនា", 0),
        new Entry("ម្ហូបខ្មែរមួយណាដែលធ្វើពីត្រី ហើយចំហុយក្នុងស្លឹកចេក?",
            "សម្លម្ជូរគ្រឿង", "បាយឆា", "អាម៉ុក", 2),
        new Entry("ទង់ជាតិកម្ពុជាមានប៉ុន្មានពណ៌?",
            "២", "៣", "៤", 1),
        new Entry("កោះរ៉ុងស្ថិតនៅខេត្តអ្វី?",
            "ខេត្តកោះកុង", "ខេត្តកំពត", "ខេត្តព្រះសីហនុ", 2),
        new Entry("ផ្កាអ្វីជាផ្កាជាតិរបស់កម្ពុជា?",
            "ផ្កាឈូក", "ផ្កាកុលាប", "ផ្ការំដួល", 2),
        new Entry("បុណ្យអុំទូក អកអំបុក សំពះព្រះខែ ធ្វើនៅខែអ្វី?",
            "ខែកត្តិក", "ខែពិសាខ", "ខែចេត្រ", 0),
        new Entry("ដំណាំចម្បងរបស់កសិករខ្មែរគឺអ្វី?",
            "ពោត", "ស្រូវ", "កៅស៊ូ", 1),
        new Entry("ប្រាសាទអង្គរវត្តសាងសង់ឡើងដើម្បីថ្វាយព្រះអង្គណា?",
            "ព្រះឥសូរ", "ព្រះព្រហ្ម", "ព្រះវិស្ណុ", 2),
        new Entry("កម្ពុជាមានព្រំដែនជាប់ប្រទេសប៉ុន្មាន?",
            "៣", "៥", "២", 0),
        new Entry("បឹងទន្លេសាបជាបឹងទឹកសាបធំជាងគេនៅតំបន់អ្វី?",
            "អាស៊ីអាគ្នេយ៍", "អឺរ៉ុប", "អាហ្វ្រិក", 0),
    };

    // Copy of entry i as a GateQuestion.
    public static GateQuestion Make(int i)
    {
        var e = All[i];
        var q = new GateQuestion();
        q.text = e.question;
        q.answers = new[] { e.answers[0], e.answers[1], e.answers[2] };
        q.correctIndex = e.correctIndex;
        return q;
    }
}
