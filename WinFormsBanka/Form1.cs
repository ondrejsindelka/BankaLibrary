using ClassLibraryBanka;

namespace WinFormsBanka
{
    public partial class Form1 : Form
    {
        private List<Ucet> seznamUctu = new List<Ucet>();
        string vybranyUcet = "Bezny";
        public Form1()
        {
            InitializeComponent();
        }
    }
}
