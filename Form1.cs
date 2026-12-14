namespace Test2_24015243
{
    public partial class Form1 : Form
    {
        private Student student;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            id_textbox.Text = "";
            name_txtbox.Text = "";
            results_label.Text = "";
            internal_radbutton.Checked = false;
            distance_radbutton.Checked = false;
        }

        private void show_button_Click(object sender, EventArgs e)
        {
            // Check stuff not empty
            if (string.IsNullOrWhiteSpace(id_textbox.Text))
            {
                MessageBox.Show("Student ID cannot be empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name_txtbox.Text))
            {
                MessageBox.Show("Student Name cannot be empty.");
                return;
            }

            if (!internal_radbutton.Checked && !distance_radbutton.Checked)
            {
                MessageBox.Show("Please select a student type.");
                return;
            }

            
            string id = id_textbox.Text;
            string name = name_txtbox.Text;

            StudentType type;

            if (internal_radbutton.Checked)
            {
                type = StudentType.Internal;
            }
            else if (distance_radbutton.Checked)
            {
                type = StudentType.Distance;
            }
            else
            {
                MessageBox.Show("Please select a student type.");
                return;
            }

            student = new Student(name, id, type);

            UpdateLabel();
        }

        private void UpdateLabel()
        {
            results_label.Text = 
            $"ID: {student.Id}\n" +
            $"Name: {student.Name}\n" +
            $"Type: {student.Type}\n" +
            $"Lab: {student._lab.getLabType()}\n" +
            $"Attendance: {student._attendance.getAttendance()}";
        }
    }
}
