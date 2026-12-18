using Model;

namespace View
{
    public partial class MainForm : Form
    {
        private readonly List<Employee> _employees = new();

        public MainForm()
        {
            InitializeComponent();
        }
    }
}
