// Khmer true / false statements. Each entry: statement, and whether it is true.
public static class KhmerTrueFalseBank
{
    public const string TrueLabel = "ត្រូវ";
    public const string FalseLabel = "ខុស";

    public class Entry
    {
        public string statement;
        public bool isTrue;

        public Entry(string statement, bool isTrue)
        {
            this.statement = statement;
            this.isTrue = isTrue;
        }
    }

    public static readonly Entry[] All =
    {
        new Entry("ប្រាសាទអង្គរវត្តសាងសង់ក្នុងរជ្ជកាលព្រះបាទសូរ្យវរ្ម័នទី២។", true),
        new Entry("ភ្នំពេញជារាជធានីនៃប្រទេសកម្ពុជា។", true),
        new Entry("រូបិយប័ណ្ណរបស់កម្ពុជាគឺដុង។", false),
        new Entry("ទង់ជាតិកម្ពុជាមានបីពណ៌។", true),
        new Entry("ផ្កាឈូកជាផ្កាជាតិរបស់កម្ពុជា។", false),
        new Entry("កម្ពុជាទទួលបានឯករាជ្យពីបារាំងនៅឆ្នាំ១៩៥៣។", true),
        new Entry("ភ្នំឱរ៉ាល់ជាភ្នំខ្ពស់ជាងគេនៅកម្ពុជា។", true),
        new Entry("កម្ពុជាមានខេត្ត និងរាជធានីសរុប ២០។", false),
        new Entry("អាម៉ុកជាម្ហូបខ្មែរធ្វើពីត្រី ហើយចំហុយក្នុងស្លឹកចេក។", true),
        new Entry("កោះរ៉ុងស្ថិតនៅខេត្តកំពត។", false),
        new Entry("ទិវាបុណ្យឯករាជ្យជាតិកម្ពុជាគឺថ្ងៃទី៩ វិច្ឆិកា។", true),
        new Entry("អក្សរខ្មែរមានព្យញ្ជនៈ ៣៣ តួ។", true),
        new Entry("ប្រាសាទបាយ័នសាងសង់ក្នុងរជ្ជកាលព្រះបាទសូរ្យវរ្ម័នទី២។", false),
        new Entry("ដំណាំចម្បងរបស់កសិករខ្មែរគឺពោត។", false),
        new Entry("បឹងទន្លេសាបជាបឹងទឹកសាបធំជាងគេនៅអាស៊ីអាគ្នេយ៍។", true),
        new Entry("កម្ពុជាមានព្រំដែនជាប់ប្រទេសចំនួន ៥។", false),
        new Entry("ប្រាសាទអង្គរត្រូវបានចុះបញ្ជីជាបេតិកភណ្ឌពិភពលោកនៅឆ្នាំ១៩៩២។", true),
    };
}
